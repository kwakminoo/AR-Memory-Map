using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    public static class OSM2WorldMapAnalyzer
    {
        public static OSMModelAnalysis Analyze(string objAssetPath)
        {
            var result = new OSMModelAnalysis { AssetPath = objAssetPath };
            result.ObjExists = File.Exists(OSM2WorldMapUtility.ToAbsolute(objAssetPath));
            result.MtlPath = OSM2WorldMapUtility.GuessMtlPath(objAssetPath);
            result.MtlExists = !string.IsNullOrEmpty(result.MtlPath);

            if (!result.ObjExists)
            {
                result.Warnings.Add("OBJ 파일이 존재하지 않습니다.");
                Log(result);
                return result;
            }

            ScanMtlReferences(objAssetPath, result);

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(objAssetPath);
            if (prefab == null)
            {
                result.Warnings.Add("Unity가 OBJ를 Model로 임포트하지 못했습니다. 에셋 임포트를 확인하세요.");
                Log(result);
                return result;
            }

            GameObject temp = Object.Instantiate(prefab);
            temp.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                OSM2WorldMapUtility.GatherMeshStats(
                    temp,
                    out result.RendererCount,
                    out result.MeshFilterCount,
                    out result.SubMeshCount,
                    out result.VertexCount,
                    out result.TriangleCount,
                    out result.MaterialCount,
                    out result.LargestRendererName,
                    out result.LargestRendererSize);

                result.Bounds = OSM2WorldMapUtility.CalculateRendererBounds(temp);
                result.IsSingleGiantMesh = result.RendererCount <= 1 &&
                                           result.Bounds.size.x > 50f &&
                                           result.Bounds.size.z > 50f;

                foreach (var r in temp.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.sharedMaterials == null || r.sharedMaterials.Length == 0)
                    {
                        result.MissingMaterials.Add(r.name + " (no materials)");
                        continue;
                    }

                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null)
                            result.MissingMaterials.Add(r.name + " (null material slot)");
                    }
                }

                CollectWarnings(result);
            }
            finally
            {
                Object.DestroyImmediate(temp);
            }

            Log(result);
            return result;
        }

        static void ScanMtlReferences(string objAssetPath, OSMModelAnalysis result)
        {
            string absObj = OSM2WorldMapUtility.ToAbsolute(objAssetPath);
            string absMtl = Path.ChangeExtension(absObj, ".mtl");
            if (!File.Exists(absMtl))
            {
                result.Warnings.Add("MTL 파일이 없습니다: " + Path.GetFileName(absMtl));
                return;
            }

            string mtlDir = Path.GetDirectoryName(absMtl);
            string[] lines = File.ReadAllLines(absMtl);
            var texRegex = new Regex(@"^\s*map_\w+\s+(.+)$", RegexOptions.IgnoreCase);
            foreach (string line in lines)
            {
                Match m = texRegex.Match(line);
                if (!m.Success) continue;
                string texName = m.Groups[1].Value.Trim().Trim('"');
                if (string.IsNullOrEmpty(texName)) continue;

                string candidate1 = Path.Combine(mtlDir, texName);
                string candidate2 = Path.Combine(mtlDir, "Textures", Path.GetFileName(texName));
                if (!File.Exists(candidate1) && !File.Exists(candidate2))
                    result.MissingTextures.Add(texName);
            }
        }

        static void CollectWarnings(OSMModelAnalysis result)
        {
            if (result.TriangleCount > OSM2WorldConstants.WarnTriangleTotal)
                result.Warnings.Add($"총 Triangle 수가 큼 ({result.TriangleCount}). 모바일 성능에 불리할 수 있습니다.");

            if (result.IsSingleGiantMesh)
                result.Warnings.Add("Renderer가 하나뿐인데 맵이 큽니다. 건물별 Collider Proxy 자동 생성이 제한됩니다.");

            Vector3 size = result.Bounds.size;
            if (size.y > size.x * 1.5f && size.y > size.z * 1.5f)
                result.Warnings.Add("Y축 길이가 X/Z보다 비정상적으로 큽니다. Rotation 보정이 필요할 수 있습니다.");

            if (result.MaterialCount == 0)
                result.Warnings.Add("Material이 없습니다. Fallback Material 적용을 검토하세요.");

            float extent = Mathf.Max(size.x, size.z);
            if (extent < 5f)
                result.Warnings.Add("맵 Bounds가 지나치게 작습니다. Import Scale을 확인하세요.");
            if (extent > OSM2WorldConstants.WarnMapExtentMeters)
                result.Warnings.Add("맵 Bounds가 지나치게 큽니다 (수 km급). 모바일 성능/정밀도에 주의하세요.");

            float maxCoord = Mathf.Max(
                Mathf.Abs(result.Bounds.center.x),
                Mathf.Abs(result.Bounds.center.z),
                Mathf.Abs(result.Bounds.max.x),
                Mathf.Abs(result.Bounds.max.z));
            if (maxCoord > OSM2WorldConstants.WarnHugeCoordinate)
                result.Warnings.Add(
                    "원본 좌표가 매우 큽니다. Transform만으로 원점 이동은 가능하지만, " +
                    "정밀도 문제가 있으면 Blender 등에서 전처리를 권장합니다.");

            if (result.MissingTextures.Count > 0)
                result.Warnings.Add($"누락 텍스처 {result.MissingTextures.Count}개");

            if (result.MissingMaterials.Count > 0)
                result.Warnings.Add($"Missing Material 슬롯 {result.MissingMaterials.Count}개");
        }

        static void Log(OSMModelAnalysis result)
        {
            Debug.Log($"[OSM Analysis] Model: {Path.GetFileNameWithoutExtension(result.AssetPath)}");
            Debug.Log($"[OSM Analysis] Path: {result.AssetPath}");
            Debug.Log($"[OSM Analysis] OBJ: {result.ObjExists}, MTL: {result.MtlExists}");
            Debug.Log(
                $"[OSM Analysis] Bounds: X={result.Bounds.size.x:F2}, Y={result.Bounds.size.y:F2}, Z={result.Bounds.size.z:F2}");
            Debug.Log($"[OSM Analysis] Renderers: {result.RendererCount}");
            Debug.Log($"[OSM Analysis] MeshFilters: {result.MeshFilterCount}, SubMeshes: {result.SubMeshCount}");
            Debug.Log($"[OSM Analysis] Vertices: {result.VertexCount}");
            Debug.Log($"[OSM Analysis] Triangles: {result.TriangleCount}");
            Debug.Log($"[OSM Analysis] Materials: {result.MaterialCount}");
            Debug.Log(
                $"[OSM Analysis] Largest Renderer: {result.LargestRendererName} size={result.LargestRendererSize}");
            Debug.Log($"[OSM Analysis] Single Giant Mesh: {result.IsSingleGiantMesh}");
            foreach (string w in result.Warnings)
                Debug.LogWarning($"[OSM Analysis] Warning: {w}");
            foreach (string t in result.MissingTextures)
                Debug.LogWarning($"[OSM Analysis] Missing Texture: {t}");
        }
    }
}
