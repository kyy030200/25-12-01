using UnityEngine;
using UnityEditor;

public class BatchPivotSetter : EditorWindow
{
    private Vector2 pivot = new Vector2(0.5f, 0f);   // 발 중앙
    private SpriteAlignment alignment = SpriteAlignment.Custom;

    [MenuItem("Tools/Sprite/Batch Set Pivot")]
    static void Open()
    {
        GetWindow<BatchPivotSetter>("Batch Pivot Tool");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("전체 Pivot 일괄 변경", EditorStyles.boldLabel);
        pivot = EditorGUILayout.Vector2Field("Custom Pivot (0~1)", pivot);

        if (GUILayout.Button("Apply To Selected Textures"))
        {
            ApplyToSelected();
        }
    }

    private void ApplyToSelected()
    {
        Object[] textures = Selection.GetFiltered(typeof(Texture2D), SelectionMode.DeepAssets);

        if (textures.Length == 0)
        {
            Debug.LogWarning("선택된 Texture2D 없음.");
            return;
        }

        foreach (Object obj in textures)
        {
            string path = AssetDatabase.GetAssetPath(obj);
            TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;

            // Spritesheet 가져오기
            SpriteMetaData[] metas = ti.spritesheet;

            // Single sprite인 경우 spritesheet 배열이 빈 경우가 있음 → 강제로 하나 생성
            if (metas == null || metas.Length == 0)
            {
                metas = new SpriteMetaData[1];

                metas[0] = new SpriteMetaData()
                {
                    name = ti.assetPath,
                    rect = new Rect(0, 0, ti.maxTextureSize, ti.maxTextureSize),
                    alignment = (int)SpriteAlignment.Custom,
                    pivot = pivot
                };
            }
            else
            {
                // Multiple sprite → 전체 pivot 수정
                for (int i = 0; i < metas.Length; i++)
                {
                    metas[i].alignment = (int)SpriteAlignment.Custom;
                    metas[i].pivot = pivot;
                }
            }

            ti.spritesheet = metas;
            ti.SaveAndReimport();
        }

        Debug.Log($"완료! {textures.Length}개의 텍스처 Pivot = {pivot} 로 일괄 변경됨");
    }
}
