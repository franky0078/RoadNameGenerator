using System;
using System.Collections.Generic;
using Game.Common;
using Game.Net;
using Game.UI;
using RoadNameGenerator.Naming;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;

namespace RoadNameGenerator.Systems
{
    public partial class RoadNamingSystem
    {
        private struct RoadNameUndoEntry
        {
            public Entity Road;
            public string Before;
            public string After;
            public bool HadCustom;
            public bool HadAutomatic;
            public AutomaticallyAssignedRoadName Automatic;
            public bool TrackedRamp;
            public bool PendingRamp;
        }

        private readonly List<List<RoadNameUndoEntry>> m_UndoHistory = new(5);
        private List<RoadNameUndoEntry> m_UndoWork;
        private int m_UndoIndex;
        private int m_LastUndoFrame = -1;
        public bool CanUndoRoadNames => m_InitialRoadsLoaded && m_ExistingRoadScan == null &&
            m_UndoWork == null && m_UndoHistory.Count != 0;

        private RoadNameUndoEntry CaptureUndo(Entity road, string before, string after)
        {
            bool automatic = IsAutomaticallyAssignedName(road, before);
            return new RoadNameUndoEntry
            {
                Road = road,
                Before = before,
                After = after,
                HadCustom = EntityManager.HasComponent<CustomName>(road),
                HadAutomatic = automatic,
                Automatic = automatic ? EntityManager.GetComponentData<AutomaticallyAssignedRoadName>(road) : default,
                TrackedRamp = m_TrackedRampNames.Contains(road),
                PendingRamp = m_PendingRampNames.Contains(road)
            };
        }

        private void CommitUndo(List<RoadNameUndoEntry> entries)
        {
            if (entries.Count == 0) return;
            // Keep the latest five explicit renaming operations for this city session.
            if (m_UndoHistory.Count >= 5) m_UndoHistory.RemoveAt(0);
            m_UndoHistory.Add(entries);
        }

        private void ResetUndoHistory()
        {
            m_UndoHistory.Clear();
            m_UndoWork = null;
            m_UndoIndex = -1;
            m_LastUndoFrame = -1;
        }

        private bool UpdateRoadNameUndo()
        {
            bool requested = Mod.ConsumeRoadNameUndo();
            if (m_UndoWork == null)
            {
                if (!requested || !CanUndoRoadNames) return false;
                int last = m_UndoHistory.Count - 1;
                m_UndoWork = m_UndoHistory[last];
                m_UndoHistory.RemoveAt(last);
                m_UndoIndex = m_UndoWork.Count - 1;
            }

            int frame = UnityEngine.Time.frameCount;
            if (m_LastUndoFrame == frame) return true;
            m_LastUndoFrame = frame;
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            double budget = ExistingRoadBatchMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000;
            for (int step = 0; step < ExistingRoadsPerBatch && m_UndoIndex >= 0; step++)
            {
                RoadNameUndoEntry entry = m_UndoWork[m_UndoIndex--];
                Entity road = entry.Road;
                // Never overwrite a later manual edit or a replaced/deleted entity.
                if (ResolveRoad(road) == road &&
                    string.Equals(GetRoadName(road), entry.After, StringComparison.Ordinal))
                {
                    m_NameSystem.SetCustomName(road, entry.HadCustom ? entry.Before : string.Empty);
                    ForgetAutomaticallyAssignedName(road);
                    if (entry.HadAutomatic)
                        EntityManager.AddComponentData(road, entry.Automatic);
                    if (entry.TrackedRamp) m_TrackedRampNames.Add(road);
                    else m_TrackedRampNames.Remove(road);
                    if (entry.PendingRamp) m_PendingRampNames.Add(road);
                    else m_PendingRampNames.Remove(road);
                    RegisterExistingName(entry.Before);
                }

                if (System.Diagnostics.Stopwatch.GetTimestamp() - started >= budget) break;
            }

            if (m_UndoIndex < 0)
            {
                m_UndoWork = null;
                m_UsedRoadNames.Clear();
                m_BaseGenerators.Clear();
                m_NextFullRoadAudit = 0;
                Mod.LogDetailed("Road name undo completed.");
            }
            return true;
        }

        private bool HasSequentialDistrict()
        {
            if (m_DistrictProfiles.IsEmptyIgnoreFilter) return false;
            using NativeArray<Entity> districts = m_DistrictProfiles.ToEntityArray(Allocator.Temp);
            foreach (Entity district in districts)
                if (GetDistrictStyle(district) == (int)NamingStyle.Sequential) return true;
            return false;
        }

        private void SortRoadsForNumbering(Entity[] roads)
        {
            var keys = new Dictionary<Entity, (float Z, float X)>(roads.Length);
            foreach (Entity road in roads)
            {
                if (TryGetRoadEdge(road, out Entity edge) && EntityManager.HasComponent<Curve>(edge))
                {
                    var curve = EntityManager.GetComponentData<Curve>(edge).m_Bezier;
                    float3 middle = (curve.a + curve.d) * 0.5f;
                    keys[road] = (middle.z, middle.x);
                }
                else keys[road] = (float.MaxValue, float.MaxValue);
            }
            Array.Sort(roads, (a, b) =>
            {
                var first = keys[a];
                var second = keys[b];
                int z = first.Z.CompareTo(second.Z);
                if (z != 0) return z;
                int x = first.X.CompareTo(second.X);
                return x != 0 ? x : a.Index.CompareTo(b.Index);
            });
        }
    }
}
