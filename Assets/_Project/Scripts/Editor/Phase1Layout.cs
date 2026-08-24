using System.Collections.Generic;
using UnityEngine;

namespace Euljiro.MemoryLine
{
    public enum ZoneSide
    {
        South, // -Z
        North, // +Z
        West,  // -X
        East   // +X
    }

    /// <summary>벽에 뚫는 통로. 축 방향 절대 좌표(가로벽=X, 세로벽=Z) 구간이다.</summary>
    public struct ZoneOpening
    {
        public ZoneSide Side;
        public float From;
        public float To;

        public ZoneOpening(ZoneSide side, float from, float to)
        {
            Side = side;
            From = from;
            To = to;
        }
    }

    public sealed class Phase1Zone
    {
        public string Name;
        public string DisplayName;
        public string PoiId;
        public string PoiName;
        public Rect Area;          // x/y = XZ 최소 좌표, width/height = X/Z 크기
        public float WallHeight;
        public Color Color;
        public Vector2 PoiOffset;  // 구역 중심 기준 XZ 오프셋
        public ZoneOpening[] Openings;

        public Vector2 Center => Area.center;
        public Vector3 PoiPosition => new Vector3(Center.x + PoiOffset.x, 1f, Center.y + PoiOffset.y);
    }

    /// <summary>
    /// 기획서 12.3 동선을 그대로 옮긴 꺾인 골목 배치.
    /// 역 출구 → 인쇄 골목 → 공구 골목 → 기억 골목 → 네온 골목 → 마지막 인쇄소.
    /// </summary>
    public static class Phase1Layout
    {
        public static Phase1Zone[] BuildZones()
        {
            return new[]
            {
                new Phase1Zone
                {
                    Name = "StationZone",
                    DisplayName = "역 출구",
                    PoiId = "station",
                    PoiName = "POI_Station",
                    Area = Rect.MinMaxRect(-6f, -6f, 6f, 6f),
                    WallHeight = 6f,
                    Color = Phase1Constants.ColorStation,
                    PoiOffset = new Vector2(0f, 3f),
                    Openings = new[] { new ZoneOpening(ZoneSide.North, -2.5f, 2.5f) }
                },
                new Phase1Zone
                {
                    Name = "PrintingAlley",
                    DisplayName = "인쇄 골목",
                    PoiId = "printing",
                    PoiName = "POI_Printing",
                    Area = Rect.MinMaxRect(-2.5f, 6f, 2.5f, 26f),
                    WallHeight = 8f,
                    Color = Phase1Constants.ColorPrinting,
                    PoiOffset = Vector2.zero,
                    Openings = new[]
                    {
                        new ZoneOpening(ZoneSide.South, -2.5f, 2.5f),
                        new ZoneOpening(ZoneSide.North, -2.5f, 2.5f)
                    }
                },
                new Phase1Zone
                {
                    Name = "ToolAlley",
                    DisplayName = "공구 골목",
                    PoiId = "tool",
                    PoiName = "POI_Tool",
                    Area = Rect.MinMaxRect(-2.5f, 26f, 26f, 31f),
                    WallHeight = 5f,
                    Color = Phase1Constants.ColorTool,
                    PoiOffset = Vector2.zero,
                    Openings = new[]
                    {
                        new ZoneOpening(ZoneSide.South, -2.5f, 2.5f),
                        new ZoneOpening(ZoneSide.North, 21f, 26f)
                    }
                },
                new Phase1Zone
                {
                    Name = "MemoryAlley",
                    DisplayName = "기억 골목",
                    PoiId = "memory",
                    PoiName = "POI_Memory",
                    Area = Rect.MinMaxRect(21f, 31f, 26f, 50f),
                    WallHeight = 6f,
                    Color = Phase1Constants.ColorMemory,
                    PoiOffset = Vector2.zero,
                    Openings = new[]
                    {
                        new ZoneOpening(ZoneSide.South, 21f, 26f),
                        new ZoneOpening(ZoneSide.North, 21f, 26f)
                    }
                },
                new Phase1Zone
                {
                    Name = "NeonAlley",
                    DisplayName = "네온 골목",
                    PoiId = "neon",
                    PoiName = "POI_Neon",
                    Area = Rect.MinMaxRect(-6f, 50f, 26f, 55f),
                    WallHeight = 7f,
                    Color = Phase1Constants.ColorNeon,
                    PoiOffset = Vector2.zero,
                    Openings = new[]
                    {
                        new ZoneOpening(ZoneSide.South, 21f, 26f),
                        new ZoneOpening(ZoneSide.North, -6f, 6f)
                    }
                },
                new Phase1Zone
                {
                    Name = "FinalPrintShop",
                    DisplayName = "마지막 인쇄소",
                    PoiId = "final_shop",
                    PoiName = "POI_FinalShop",
                    Area = Rect.MinMaxRect(-6f, 55f, 6f, 67f),
                    WallHeight = 8f,
                    Color = Phase1Constants.ColorFinalShop,
                    PoiOffset = Vector2.zero,
                    Openings = new[] { new ZoneOpening(ZoneSide.South, -6f, 6f) }
                }
            };
        }

        /// <summary>모든 구역을 감싸는 XZ 경계.</summary>
        public static Rect TotalArea(Phase1Zone[] zones)
        {
            float minX = float.MaxValue, minZ = float.MaxValue;
            float maxX = float.MinValue, maxZ = float.MinValue;
            foreach (var z in zones)
            {
                minX = Mathf.Min(minX, z.Area.xMin);
                minZ = Mathf.Min(minZ, z.Area.yMin);
                maxX = Mathf.Max(maxX, z.Area.xMax);
                maxZ = Mathf.Max(maxZ, z.Area.yMax);
            }
            return Rect.MinMaxRect(minX, minZ, maxX, maxZ);
        }

        /// <summary>한 변의 전체 구간에서 통로를 뺀 벽 조각 목록을 만든다.</summary>
        public static List<Vector2> WallSegments(Phase1Zone zone, ZoneSide side)
        {
            bool horizontal = side == ZoneSide.North || side == ZoneSide.South;
            float min = horizontal ? zone.Area.xMin : zone.Area.yMin;
            float max = horizontal ? zone.Area.xMax : zone.Area.yMax;

            var openings = new List<Vector2>();
            if (zone.Openings != null)
            {
                foreach (var o in zone.Openings)
                {
                    if (o.Side != side) continue;
                    openings.Add(new Vector2(Mathf.Min(o.From, o.To), Mathf.Max(o.From, o.To)));
                }
            }
            openings.Sort((a, b) => a.x.CompareTo(b.x));

            var segments = new List<Vector2>();
            float cursor = min;
            foreach (var o in openings)
            {
                float from = Mathf.Max(o.x, min);
                float to = Mathf.Min(o.y, max);
                if (to <= cursor) continue;
                if (from > cursor)
                    segments.Add(new Vector2(cursor, from));
                cursor = to;
            }
            if (cursor < max)
                segments.Add(new Vector2(cursor, max));

            // 구역 모서리와 맞닿는 끝만 벽 두께의 절반만큼 늘려 코너 틈을 막는다.
            // 통로 쪽 끝은 건드리지 않아 기획서 통로 폭이 그대로 유지된다.
            float half = Phase1Constants.WallThickness * 0.5f;
            for (int i = 0; i < segments.Count; i++)
            {
                Vector2 s = segments[i];
                if (Mathf.Approximately(s.x, min)) s.x -= half;
                if (Mathf.Approximately(s.y, max)) s.y += half;
                segments[i] = s;
            }

            return segments;
        }

        /// <summary>벽 조각의 월드 중심과 크기를 구한다.</summary>
        public static void WallTransform(
            Phase1Zone zone,
            ZoneSide side,
            Vector2 segment,
            out Vector3 center,
            out Vector3 size)
        {
            float t = Phase1Constants.WallThickness;
            float h = zone.WallHeight;
            float length = segment.y - segment.x;
            float mid = (segment.x + segment.y) * 0.5f;

            switch (side)
            {
                case ZoneSide.South:
                    center = new Vector3(mid, h * 0.5f, zone.Area.yMin - t * 0.5f);
                    size = new Vector3(length, h, t);
                    break;
                case ZoneSide.North:
                    center = new Vector3(mid, h * 0.5f, zone.Area.yMax + t * 0.5f);
                    size = new Vector3(length, h, t);
                    break;
                case ZoneSide.West:
                    center = new Vector3(zone.Area.xMin - t * 0.5f, h * 0.5f, mid);
                    size = new Vector3(t, h, length);
                    break;
                default:
                    center = new Vector3(zone.Area.xMax + t * 0.5f, h * 0.5f, mid);
                    size = new Vector3(t, h, length);
                    break;
            }
        }
    }
}
