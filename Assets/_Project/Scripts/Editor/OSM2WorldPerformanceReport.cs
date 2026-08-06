using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    public static class OSM2WorldPerformanceReport
    {
        [MenuItem("Tools/Euljiro/OSM2World/Print Map Performance Report")]
        public static void PrintReport()
        {
            var all = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int goCount = all.Length;
            int activeCount = all.Count(g => g.activeInHierarchy);

            var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var materials = new HashSet<Material>();
            var textures = new HashSet<Texture>();
            int vertexCount = 0;
            int triangleCount = 0;

            var meshEntries = new List<(string name, int tris, int verts)>();
            var matHeavy = new List<(string name, int mats)>();

            foreach (var r in renderers)
            {
                if (r.sharedMaterials != null)
                {
                    matHeavy.Add((r.name, r.sharedMaterials.Length));
                    foreach (var m in r.sharedMaterials)
                    {
                        if (m == null) continue;
                        materials.Add(m);
                        CollectTextures(m, textures);
                    }
                }
            }

            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                Mesh mesh = mf.sharedMesh;
                if (mesh == null) continue;
                int tris = 0;
                for (int i = 0; i < mesh.subMeshCount; i++)
                    tris += (int)mesh.GetIndexCount(i) / 3;
                vertexCount += mesh.vertexCount;
                triangleCount += tris;
                meshEntries.Add((mf.name, tris, mesh.vertexCount));
            }

            var colliders = Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            int boxCount = Object.FindObjectsByType<BoxCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
            int meshColCount = Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;

            Debug.Log("[OSM Perf] GameObjects: " + goCount);
            Debug.Log("[OSM Perf] Active GameObjects: " + activeCount);
            Debug.Log("[OSM Perf] Renderers: " + renderers.Length);
            Debug.Log("[OSM Perf] Materials: " + materials.Count);
            Debug.Log("[OSM Perf] Vertices: " + vertexCount);
            Debug.Log("[OSM Perf] Triangles: " + triangleCount);
            Debug.Log("[OSM Perf] Colliders: " + colliders.Length);
            Debug.Log("[OSM Perf] BoxColliders: " + boxCount);
            Debug.Log("[OSM Perf] MeshColliders: " + meshColCount);
            Debug.Log("[OSM Perf] Textures: " + textures.Count);

            Debug.Log("[OSM Perf] --- Top 10 largest meshes ---");
            foreach (var e in meshEntries.OrderByDescending(x => x.tris).Take(10))
                Debug.Log($"[OSM Perf] Mesh {e.name}: tris={e.tris}, verts={e.verts}");

            Debug.Log("[OSM Perf] --- Top 10 material-heavy renderers ---");
            foreach (var e in matHeavy.OrderByDescending(x => x.mats).Take(10))
                Debug.Log($"[OSM Perf] Renderer {e.name}: materials={e.mats}");

            if (meshColCount > 0)
                Debug.LogWarning("[OSM Perf] Warning: MeshCollider가 생성되어 있습니다. 모바일에서 비용이 큽니다.");
            if (renderers.Length > OSM2WorldConstants.WarnRendererCount)
                Debug.LogWarning($"[OSM Perf] Warning: Renderer 수가 많음 ({renderers.Length})");
            if (materials.Count > OSM2WorldConstants.WarnMaterialCount)
                Debug.LogWarning($"[OSM Perf] Warning: Material 수가 많음 ({materials.Count})");

            foreach (var e in meshEntries)
            {
                if (e.tris > OSM2WorldConstants.WarnSingleMeshTriangles)
                    Debug.LogWarning($"[OSM Perf] Warning: 단일 Mesh Triangle 과다 {e.name}={e.tris}");
            }

            foreach (var tex in textures)
            {
                if (tex == null) continue;
                if (tex.width >= OSM2WorldConstants.WarnTextureMaxSide ||
                    tex.height >= OSM2WorldConstants.WarnTextureMaxSide)
                {
                    Debug.LogWarning($"[OSM Perf] Warning: 고해상도 텍스처 {tex.name} {tex.width}x{tex.height}");
                }
            }

            var meta = Object.FindFirstObjectByType<OSMMapMetadata>();
            if (meta != null)
            {
                float extent = Mathf.Max(meta.BoundsSize.x, meta.BoundsSize.z);
                if (extent >= OSM2WorldConstants.WarnMapExtentMeters)
                    Debug.LogWarning($"[OSM Perf] Warning: 맵 크기가 수 km급일 수 있음 extent={extent:F1}m");
            }
        }

        static void CollectTextures(Material mat, HashSet<Texture> textures)
        {
            if (mat == null) return;
            Shader shader = mat.shader;
            if (shader == null) return;
            int count = shader.GetPropertyCount();
            for (int i = 0; i < count; i++)
            {
                if (shader.GetPropertyType(i) != UnityEngine.Rendering.ShaderPropertyType.Texture)
                    continue;
                string prop = shader.GetPropertyName(i);
                Texture t = mat.GetTexture(prop);
                if (t != null) textures.Add(t);
            }
        }
    }
}
