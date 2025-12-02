using UnityEngine;
using UnityEditor;
using System.IO;

public class SpriteBorderFixPadPivotTool : EditorWindow
{
    // 발바닥 기준 Pivot (가로 중앙, 맨 아래)
    private Vector2 pivot = new Vector2(0.5f, 0f);

    [MenuItem("Tools/Sprite/Crop Border + Pad + Pivot")]
    public static void Open()
    {
        GetWindow<SpriteBorderFixPadPivotTool>("Sprite Border Fix");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("선택한 Sprite 텍스처들에 대해", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("1) 투명 보더(알파 0) 자동 크롭");
        EditorGUILayout.LabelField("2) 가장 큰 크기에 맞춰 패딩");
        EditorGUILayout.LabelField("3) Pivot 통일 (기본: (0.5, 0))");
        EditorGUILayout.Space();

        pivot = EditorGUILayout.Vector2Field("Pivot (0~1, 발바닥 중앙 추천)", pivot);

        if (GUILayout.Button("선택한 Texture2D 처리하기"))
        {
            ProcessSelectedTextures();
        }
    }

    private void ProcessSelectedTextures()
    {
        Object[] textures = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);
        if (textures.Length == 0)
        {
            Debug.LogWarning("선택된 Texture2D 가 없습니다.");
            return;
        }

        // 1) 먼저 모든 텍스처를 한 번씩 읽어서, 크롭 후의 최대 W/H를 구한다
        int maxW = 0;
        int maxH = 0;

        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) continue;

            bool prevReadable = importer.isReadable;
            importer.isReadable = true;
            importer.SaveAndReimport();

            Texture2D src = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (src == null) continue;

            // 알파 있는 영역만 찾기 (보더 크롭용)
            int minX, maxX, minY, maxY;
            if (!FindAlphaBounds(src, out minX, out maxX, out minY, out maxY))
            {
                // 전부 투명하면 스킵
                importer.isReadable = prevReadable;
                importer.SaveAndReimport();
                continue;
            }

            int w = maxX - minX + 1;
            int h = maxY - minY + 1;

            maxW = Mathf.Max(maxW, w);
            maxH = Mathf.Max(maxH, h);

            importer.isReadable = prevReadable;
            importer.SaveAndReimport();
        }

        if (maxW == 0 || maxH == 0)
        {
            Debug.LogWarning("유효한(알파 있는) 픽셀이 없습니다.");
            return;
        }

        if (!EditorUtility.DisplayDialog(
                "Border 크롭 + 패딩 + Pivot",
                $"선택한 {textures.Length}개의 스프라이트에 대해\n\n" +
                "1) 투명 보더(알파 0) 영역 자동 제거 후\n" +
                $"2) {maxW} x {maxH} 크기로 패딩 정렬,\n" +
                $"3) Pivot = ({pivot.x}, {pivot.y}) 로 통일합니다.\n\n" +
                "원본 PNG 파일이 덮어쓰기됩니다. 계속할까요?",
                "진행", "취소"))
        {
            return;
        }

        // 2) 실제로 각 텍스처를 크롭 + 패딩 + Pivot 적용
        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            CropPadAndSetPivot(path, maxW, maxH);
        }

        AssetDatabase.Refresh();
        Debug.Log($"완료: {textures.Length}개 스프라이트에 보더 크롭 + {maxW}x{maxH} 패딩 + Pivot={pivot} 적용");
    }

    /// <summary>
    /// src에서 알파>0 인 영역의 최소/최대 xy를 찾는다.
    /// </summary>
    private static bool FindAlphaBounds(Texture2D src, out int minX, out int maxX, out int minY, out int maxY)
    {
        int w = src.width;
        int h = src.height;

        Color32[] pixels = src.GetPixels32();

        minX = w;
        maxX = -1;
        minY = h;
        maxY = -1;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int idx = y * w + x;
                if (pixels[idx].a > 0)
                {
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
            }
        }

        if (maxX < minX || maxY < minY)
        {
            // 전부 투명
            return false;
        }

        return true;
    }

    private void CropPadAndSetPivot(string path, int targetW, int targetH)
    {
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;

        bool prevReadable = importer.isReadable;
        importer.isReadable = true;
        importer.SaveAndReimport();

        Texture2D src = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (src == null)
        {
            Debug.LogWarning($"[CropPad] Texture 로드 실패: {path}");
            return;
        }

        int w = src.width;
        int h = src.height;
        Color32[] srcPixels = src.GetPixels32();

        // 1) 알파가 있는 영역만 찾는다 (보더 제거)
        int minX, maxX, minY, maxY;
        if (!FindAlphaBounds(src, out minX, out maxX, out minY, out maxY))
        {
            importer.isReadable = prevReadable;
            importer.SaveAndReimport();
            Debug.LogWarning($"[CropPad] 알파 있는 영역이 없어 스킵: {path}");
            return;
        }

        int cropW = maxX - minX + 1;
        int cropH = maxY - minY + 1;

        // 2) 타겟 크기의 새 텍스처 (투명) 생성
        Texture2D dst = new Texture2D(targetW, targetH, TextureFormat.RGBA32, false);
        Color32[] dstPixels = new Color32[targetW * targetH];
        for (int i = 0; i < dstPixels.Length; i++) dstPixels[i] = new Color32(0, 0, 0, 0);

        // 3) 크롭된 영역을 가운데 + 바닥 정렬로 붙인다
        int offsetX = (targetW - cropW) / 2;
        int offsetY = 0; // 발바닥이 아래에 닿도록

        for (int y = 0; y < cropH; y++)
        {
            for (int x = 0; x < cropW; x++)
            {
                int srcX = minX + x;
                int srcY = minY + y;

                int srcIdx = srcY * w + srcX;

                int dstX = offsetX + x;
                int dstY = offsetY + y;

                if (dstX < 0 || dstX >= targetW || dstY < 0 || dstY >= targetH) continue;

                int dstIdx = dstY * targetW + dstX;
                dstPixels[dstIdx] = srcPixels[srcIdx];
            }
        }

        dst.SetPixels32(dstPixels);
        dst.Apply();

        // 4) PNG로 덮어쓰기
        byte[] pngData = dst.EncodeToPNG();
        File.WriteAllBytes(path, pngData);
        Object.DestroyImmediate(dst);

        // 5) Importer 설정 복원 + Pivot 적용
        importer.isReadable = prevReadable;

        SpriteMetaData meta = new SpriteMetaData();
        meta.name = Path.GetFileNameWithoutExtension(path);
        meta.rect = new Rect(0, 0, targetW, targetH);
        meta.alignment = (int)SpriteAlignment.Custom;
        meta.pivot = pivot;

        importer.spritesheet = new SpriteMetaData[] { meta };
        importer.SaveAndReimport();

        Debug.Log($"[CropPad] {path} → crop {cropW}x{cropH} → pad {targetW}x{targetH}, Pivot={pivot}");
    }
}
