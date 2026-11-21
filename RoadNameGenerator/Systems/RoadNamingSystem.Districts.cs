using System;
using System.Collections.Generic;
using Colossal.Collections;
using Colossal.Mathematics;
using Game.Areas;
using Game.Common;
using Game.Net;
using Game.Tools;
using RoadNameGenerator.Naming;
using Unity.Entities;
using Unity.Mathematics;

namespace RoadNameGenerator.Systems
{
    public partial class RoadNamingSystem
    {
        private Game.Areas.SearchSystem m_DistrictAreaSearch;
        private EntityQuery m_DistrictProfiles;
        private HashSet<Entity> m_RequestedDistricts;
        private bool m_AllDistrictsRequested;

        internal void RequestDistrictRoadScan(Entity district)
        {
            if (district == Entity.Null)
            {
                m_AllDistrictsRequested = true;
                m_RequestedDistricts = null;
            }
            else if (!m_AllDistrictsRequested)
            {
                m_RequestedDistricts ??= new HashSet<Entity>();
                m_RequestedDistricts.Add(district);
            }
        }

        private void CreateDistrictLookup()
        {
            m_DistrictAreaSearch = World.GetOrCreateSystemManaged<Game.Areas.SearchSystem>();
            m_DistrictProfiles = GetEntityQuery(
                ComponentType.ReadOnly<District>(),
                ComponentType.ReadOnly<DistrictNamingStyle>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());
        }

        internal Entity ResolveDistrict(Entity district)
        {
            return IsUsableEntity(district) && EntityManager.HasComponent<District>(district)
                ? district : Entity.Null;
        }

        internal int GetDistrictStyle(Entity district)
        {
            if (ResolveDistrict(district) == Entity.Null ||
                !EntityManager.HasComponent<DistrictNamingStyle>(district))
                return -1;

            int style = EntityManager.GetComponentData<DistrictNamingStyle>(district).Style;
            return IsCountryStyle(style) ? style : -1;
        }

        internal bool SetDistrictStyle(Entity district, int style)
        {
            if (ResolveDistrict(district) == Entity.Null ||
                (style != -1 && !IsCountryStyle(style)) ||
                GetDistrictStyle(district) == style)
                return false;

            if (style == -1)
                EntityManager.RemoveComponent<DistrictNamingStyle>(district);
            else
            {
                var profile = new DistrictNamingStyle { Style = style };
                if (EntityManager.HasComponent<DistrictNamingStyle>(district))
                    EntityManager.SetComponentData(district, profile);
                else
                    EntityManager.AddComponentData(district, profile);
            }

            return true;
        }

        private static bool IsCountryStyle(int style) => Enum.IsDefined(typeof(NamingStyle), style) &&
            (NamingStyle)style != NamingStyle.SwissFrench &&
            (NamingStyle)style != NamingStyle.SwissItalian &&
            (NamingStyle)style != NamingStyle.SwissRomansh;

        internal string GetDistrictName(Entity district) => ResolveDistrict(district) == Entity.Null
            ? string.Empty : m_NameSystem.GetRenderedLabelName(district);

        internal (NamingStyle Style, CustomNameMode CustomMode) GetRoadNameSource(Entity road)
        {
            if (IsUsableEntity(road) && !m_DistrictProfiles.IsEmptyIgnoreFilter)
            {
                return GetDistrictNameSource(FindRoadDistrict(road));
            }

            return GetDistrictNameSource(Entity.Null);
        }

        private (NamingStyle Style, CustomNameMode CustomMode) GetDistrictNameSource(Entity district)
        {
            int style = GetDistrictStyle(district);
            if (style >= 0)
                return ((NamingStyle)style, CustomNameMode.Disabled);

            return (Mod.Settings?.SelectedNamingStyle ?? NamingStyle.American,
                Mod.Settings?.CustomNames ?? CustomNameMode.Disabled);
        }

        private Entity FindRoadDistrict(Entity road)
        {
            var tree = m_DistrictAreaSearch.GetSearchTree(true, out var dependencies);
            dependencies.Complete();

            var districtAtPoint = new DistrictAtPoint
            {
                Districts = GetComponentLookup<District>(true),
                DeletedAreas = GetComponentLookup<Deleted>(true),
                TemporaryAreas = GetComponentLookup<Temp>(true),
                Nodes = GetBufferLookup<Game.Areas.Node>(true),
                Triangles = GetBufferLookup<Game.Areas.Triangle>(true)
            };
            var lengths = new Dictionary<Entity, float>();
            var edges = new HashSet<Entity>();
            var elements = EntityManager.GetBuffer<AggregateElement>(road, true);

            foreach (AggregateElement element in elements)
            {
                Entity edge = element.m_Edge;
                if (!IsUsableEntity(edge) || !edges.Add(edge) ||
                    !EntityManager.HasComponent<Road>(edge) || !EntityManager.HasComponent<Curve>(edge))
                    continue;

                var curve = EntityManager.GetComponentData<Curve>(edge).m_Bezier;
                float controlLength = math.distance(curve.a.xz, curve.b.xz) +
                    math.distance(curve.b.xz, curve.c.xz) + math.distance(curve.c.xz, curve.d.xz);
                if (!math.isfinite(controlLength) || controlLength <= 0f)
                    continue;

                int samples = (int)math.clamp(math.ceil(controlLength / 8f), 4f, 256f);
                float2 previous = curve.a.xz;
                for (int step = 1; step <= samples; step++)
                {
                    float t = (float)step / samples;
                    float u = 1f - t;
                    float2 point = u * u * u * curve.a.xz + 3f * u * u * t * curve.b.xz +
                        3f * u * t * t * curve.c.xz + t * t * t * curve.d.xz;
                    districtAtPoint.Position = (previous + point) * 0.5f;
                    districtAtPoint.Result = Entity.Null;
                    tree.Iterate(ref districtAtPoint);

                    Entity district = districtAtPoint.Result;
                    lengths.TryGetValue(district, out float length);
                    lengths[district] = length + math.distance(previous, point);
                    previous = point;
                }
            }

            Entity longest = Entity.Null;
            float longestLength = 0f;
            float nextLength = 0f;
            foreach (var district in lengths)
            {
                if (district.Value > longestLength)
                {
                    nextLength = longestLength;
                    longestLength = district.Value;
                    longest = district.Key;
                }
                else if (district.Value > nextLength)
                    nextLength = district.Value;
            }

            return longestLength - nextLength > 0.1f ? longest : Entity.Null;
        }

        private struct DistrictAtPoint : INativeQuadTreeIterator<AreaSearchItem, QuadTreeBoundsXZ>
        {
            public float2 Position;
            public ComponentLookup<District> Districts;
            public ComponentLookup<Deleted> DeletedAreas;
            public ComponentLookup<Temp> TemporaryAreas;
            public BufferLookup<Game.Areas.Node> Nodes;
            public BufferLookup<Game.Areas.Triangle> Triangles;
            public Entity Result;

            public bool Intersect(QuadTreeBoundsXZ bounds) =>
                MathUtils.Intersect(bounds.m_Bounds.xz, Position);

            public void Iterate(QuadTreeBoundsXZ bounds, AreaSearchItem item)
            {
                Entity area = item.m_Area;
                if (!Intersect(bounds) || !Districts.HasComponent(area) ||
                    DeletedAreas.HasComponent(area) || TemporaryAreas.HasComponent(area) ||
                    !Nodes.HasBuffer(area) || !Triangles.HasBuffer(area) ||
                    (Result != Entity.Null && area.Index >= Result.Index))
                    return;

                var triangles = Triangles[area];
                if (item.m_Triangle >= 0 && item.m_Triangle < triangles.Length &&
                    MathUtils.Intersect(AreaUtils.GetTriangle2(Nodes[area], triangles[item.m_Triangle]),
                        Position, out _))
                    Result = area;
            }
        }
    }
}
