using UnityEngine;

namespace Euljiro.MemoryLine
{
    /// <summary>
    /// OSM2World 임포트 결과 요약. OSMMapRoot에 부착한다.
    /// </summary>
    public sealed class OSMMapMetadata : MonoBehaviour
    {
        [SerializeField] string sourceModelName;
        [SerializeField] string sourceAssetPath;
        [SerializeField] int rendererCount;
        [SerializeField] int vertexCount;
        [SerializeField] int triangleCount;
        [SerializeField] Vector3 boundsCenter;
        [SerializeField] Vector3 boundsSize;
        [SerializeField] float importScale = 1f;
        [SerializeField] Vector3 importRotation;
        [SerializeField] string attributionText = "© OpenStreetMap contributors";
        [SerializeField] string buildTimestamp;

        public string SourceModelName => sourceModelName;
        public string SourceAssetPath => sourceAssetPath;
        public int RendererCount => rendererCount;
        public int VertexCount => vertexCount;
        public int TriangleCount => triangleCount;
        public Vector3 BoundsCenter => boundsCenter;
        public Vector3 BoundsSize => boundsSize;
        public float ImportScale => importScale;
        public Vector3 ImportRotation => importRotation;
        public string AttributionText => attributionText;
        public string BuildTimestamp => buildTimestamp;

        public void Apply(
            string modelName,
            string assetPath,
            int renderers,
            int vertices,
            int triangles,
            Bounds bounds,
            float scale,
            Vector3 rotation,
            string attribution,
            string timestamp)
        {
            sourceModelName = modelName;
            sourceAssetPath = assetPath;
            rendererCount = renderers;
            vertexCount = vertices;
            triangleCount = triangles;
            boundsCenter = bounds.center;
            boundsSize = bounds.size;
            importScale = scale;
            importRotation = rotation;
            attributionText = attribution;
            buildTimestamp = timestamp;
        }
    }
}
