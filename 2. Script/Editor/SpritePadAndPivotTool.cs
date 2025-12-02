using UnityEngine;
using UnityEditor;
using System.IO;

public class SpritePadAndPivotTool : EditorWindow
{
    // 발바닥 기준 Pivot (가로 중앙, 맨 아래)
    private Vector2 pivot = new Vector2(0.5f, 0f);

    [MenuItem("Tools/Sprite/Pad & Set Pivot (Overwrite PNG)")]
    public static void Open()
    {
        GetWindow<SpritePadAndPivotTool>("Sprite Pad & Pivot");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("선택한 Sprite 텍스처들을", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("- 가장 큰 크기에 맞춰 모두 패딩");
        EditorGUILayout.LabelField("- Pivot 통일 (기본: (0.5, 0))");
        EditorGUILayout.Space();

        pivot = EditorGUILayout.Vector2Field("Pivot (0~1, 기본 발바닥 중앙)", pivot);

        if (GUILayout.Button("선택한 Texture2D 들 처리하기"))
        {
            ProcessSelectedTextures();
        }
    }

    private void ProcessSelectedTextures()
    {
        // 1. Texture2D만 필터링
        Object[] textures = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);
        if (textures.Length == 0)
        {
            Debug.LogWarning("선택된 Texture2D 가 없습니다.");
            return;
        }

        // 2. 전체 중 가장 큰 가로/세로 찾기 (예상: 512x512)
        int maxW = 0;
        int maxH = 0;

        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (tex == null) continue;

            maxW = Mathf.Max(maxW, tex.width);
            maxH = Mathf.Max(maxH, tex.height);
        }

        if (maxW == 0 || maxH == 0)
        {
            Debug.LogWarning("텍스처 크기 정보를 가져오지 못했습니다.");
            return;
        }

        if (!EditorUtility.DisplayDialog(
                "패딩 + Pivot 적용",
                $"선택한 {textures.Length}개의 스프라이트를\n" +
                $"{maxW} x {maxH} 크기로 패딩하고\n" +
                $"Pivot = ({pivot.x}, {pivot.y}) 로 통일합니다.\n\n" +
                "원본 PNG 파일이 덮어쓰기됩니다. 진행할까요?",
                "진행", "취소"))
        {
            return;
        }

        // 3. 각 텍스처에 대해 패딩 + 덮어쓰기 + Pivot 설정
        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            PadAndSetPivot(path, maxW, maxH);
        }

        AssetDatabase.Refresh();
        Debug.Log($"완료: {textures.Length}개의 스프라이트를 {maxW}x{maxH}, Pivot={pivot} 로 통일했습니다.");
    }

    private void PadAndSetPivot(string path, int targetW, int targetH)
    {
        // 1) Importer 가져오기
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        // 읽기 가능 설정
        bool prevReadable = importer.isReadable;
        importer.isReadable = true;
        importer.SaveAndReimport();

        // 2) 원본 텍스처 로드
        Texture2D src = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (src == null)
        {
            Debug.LogWarning($"[Pad] Texture 로드 실패: {path}");
            return;
        }

        // 3) 대상 크기의 새 텍스처 생성 (투명 배경)
        Texture2D dst = new Texture2D(targetW, targetH, TextureFormat.RGBA32, false);
        Color32[] clear = new Color32[targetW * targetH];
        for (int i = 0; i < clear.Length; i++) clear[i] = new Color32(0, 0, 0, 0);
        dst.SetPixels32(clear);

        // 4) 가운데 정렬 + 아래쪽(발바닥) 정렬
        int offsetX = (targetW - src.width) / 2;
        int offsetY = 0;  // 바닥 정렬: 아래에 붙임

        Color32[] srcPixels = src.GetPixels32();
        int sw = src.width;
        int sh = src.height;

        for (int y = 0; y < sh; y++)
        {
            for (int x = 0; x < sw; x++)
            {
                int srcIndex = y * sw + x;
                int dstX = offsetX + x;
                int dstY = offsetY + y;
                if (dstX < 0 || dstX >= targetW || dstY < 0 || dstY >= targetH) continue;

                int dstIndex = dstY * targetW + dstX;
                clear[dstIndex] = srcPixels[srcIndex];
            }
        }

        dst.SetPixels32(clear);
        dst.Apply();

        // 5) PNG 로 덮어쓰기
        byte[] pngData = dst.EncodeToPNG();
        File.WriteAllBytes(path, pngData);

        // 메모리 정리
        Object.DestroyImmediate(dst);

        // 6) Importer 설정 (Pivot 통일)
        importer.isReadable = prevReadable; // 원래 값 복원

        // Single sprite 기준으로 SpriteMetaData 구성
        SpriteMetaData meta = new SpriteMetaData();
        meta.name = Path.GetFileNameWithoutExtension(path);
        meta.rect = new Rect(0, 0, targetW, targetH);
        meta.alignment = (int)SpriteAlignment.Custom;
        meta.pivot = pivot;

        importer.spritesheet = new SpriteMetaData[] { meta };
        importer.SaveAndReimport();

        Debug.Log($"[Pad] {path} -> {targetW}x{targetH}, Pivot={pivot}");
    }
}
