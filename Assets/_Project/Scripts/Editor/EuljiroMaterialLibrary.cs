using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// Phase 1/2 placeholder 머티리얼을 만들고 재사용한다.
    /// 같은 이름이면 색만 갱신하므로 씬을 다시 만들어도 에셋이 늘어나지 않는다.
    /// </summary>
    public static class EuljiroMaterialLibrary
    {
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        public static void Apply(GameObject go, string materialName, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;
            renderer.sharedMaterial = GetOrCreate(materialName, color);
        }

        public static Material GetOrCreate(string materialName, Color color)
        {
            if (Cache.TryGetValue(materialName, out Material cached) && cached != null)
                return cached;

            OSM2WorldMapUtility.EnsureFolder(EuljiroNpcConstants.MaterialFolder);
            string path = $"{EuljiroNpcConstants.MaterialFolder}/{materialName}.mat";

            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null)
            {
                SetColor(existing, color);
                EditorUtility.SetDirty(existing);
                Cache[materialName] = existing;
                return existing;
            }

            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");

            var mat = new Material(shader) { name = materialName };
            SetColor(mat, color);
            AssetDatabase.CreateAsset(mat, path);
            AssetDatabase.SaveAssets();
            Cache[materialName] = mat;
            return mat;
        }

        static void SetColor(Material mat, Color color)
        {
            // URP Lit 은 _BaseColor 가 본체고 _Color 는 레거시 별칭이다. 하나만 쓴다.
            // 참고: _Color 는 URP 머티리얼 검증 단계가 _BaseColor 에서 다시 계산하며,
            // 이때 0.18 -> 0.17999998 처럼 미세하게 달라진 값이 .mat 에 기록된다.
            // 저장소에는 그 계산된 값이 들어가 있어야 이후 재임포트에서 diff 가 생기지 않는다.
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.1f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.1f);
        }
    }
}
