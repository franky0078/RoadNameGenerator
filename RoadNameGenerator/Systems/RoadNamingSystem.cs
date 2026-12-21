// Road Name Generator
// Copyright (C) 2026 franky0078
//
// This program is free software: you can redistribute it and/or modify
// it under the terms of the GNU General Public License version 3
// or, at your option, any later version.

using Colossal.Serialization.Entities;
using Game;
using Game.Common;
using Game.Net;
using Game.Prefabs;
using Game.SceneFlow;
using Game.Tools;
using Game.UI;
using RoadNameGenerator.Naming;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Collections;
using Unity.Entities;

namespace RoadNameGenerator.Systems
{
    public partial class RoadNamingSystem : GameSystemBase
    {
        private EntityQuery m_AggregateQuery;
        private NameSystem m_NameSystem;
        private readonly Dictionary<NamingStyle, IRoadNameGenerator> m_BaseGenerators = new();
        private int m_LastAggregateOrderVersion;
        private uint m_LastDiscoveryVersion;
        private float m_NextFullRoadAudit;
        private const float RoadAuditInterval = 10f;

        private PrefabSystem m_PrefabSystem;
        private readonly HashSet<Entity> m_KnownRoads = new();
        private int m_UpdateCounter;
        private bool m_InitialRoadsLoaded;
        private const int CHECK_INTERVAL = 30;
        private const int ExistingRoadsPerBatch = 64;
        private const double ExistingRoadBatchMilliseconds = 3;
        private ExistingRoadScan m_ExistingRoadScan;
        private int m_LastExistingRoadScanFrame = -1;

        private readonly Dictionary<string, RoadCategory> m_RoadBuilderCategoryCache =
            new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<string, RoadCategory> s_CustomRoadCategories =
            new(StringComparer.OrdinalIgnoreCase)
        {
            {
                "Suburban Road",
                RoadCategory.Residential
            }
        };

        private readonly HashSet<string> m_UnknownRoadPrefabs =
            new(StringComparer.OrdinalIgnoreCase);

        private object GetRoadBuilderConfiguration(Entity aggregateEntity)
        {
            Type roadBuilderSystemType =
                FindLoadedType(
                    "RoadBuilder.Systems.RoadBuilderSystem"
                );

            if (roadBuilderSystemType == null)
            {
                return null;
            }

            object roadBuilderSystem =
                GetExistingManagedSystem(
                    roadBuilderSystemType
                );

            if (roadBuilderSystem == null)
            {
                return null;
            }

            Entity roadEdge =
                GetFirstRoadEdge(aggregateEntity);

            if (roadEdge == Entity.Null)
            {
                return null;
            }

            MethodInfo getConfigurationMethod =
                roadBuilderSystemType.GetMethod(
                    "GetOrGenerateConfiguration",
                    BindingFlags.Public |
                    BindingFlags.Instance,
                    null,
                    new[]
                    {
                typeof(Entity)
                    },
                    null
                );

            if (getConfigurationMethod == null)
            {
                return null;
            }

            return getConfigurationMethod.Invoke(
                roadBuilderSystem,
                new object[]
                {
            roadEdge
                }
            );
        }

        private bool TryDetectRoadBuilderCategory(
            Entity aggregateEntity,
            string prefabName,
            out RoadCategory detectedCategory)
        {
            detectedCategory =
                RoadCategory.Standard;

            if (m_RoadBuilderCategoryCache.TryGetValue(
                    prefabName,
                    out RoadCategory cachedCategory))
            {
                detectedCategory =
                    cachedCategory;

                return true;
            }

            try
            {
                object configuration =
                    GetRoadBuilderConfiguration(
                        aggregateEntity
                    );

                if (configuration == null)
                {
                    return false;
                }

                string configurationName =
                    GetPropertyValueAsText(
                        configuration,
                        "Name"
                    );

                string roadBuilderCategory =
                    GetPropertyValueAsText(
                        configuration,
                        "Category"
                    );

                string speedLimitText =
                    GetPropertyValueAsText(
                        configuration,
                        "SpeedLimit"
                    );

                double.TryParse(
                    speedLimitText,
                    out double speedLimit
                );

                double speedKmh =
                    speedLimit / 2.0;

                object lanesObject =
                    configuration
                        .GetType()
                        .GetProperty(
                            "Lanes",
                            BindingFlags.Public |
                            BindingFlags.Instance
                        )
                        ?.GetValue(configuration);

                int carLaneCount = 0;
                int medianCount = 0;
                int sidewalkCount = 0;
                int shoulderCount = 0;

                bool hasInvertedCarLane = false;
                bool hasNonInvertedCarLane = false;

                if (lanesObject is IEnumerable lanes)
                {
                    foreach (object lane in lanes)
                    {
                        if (lane == null)
                        {
                            continue;
                        }

                        string groupPrefabName =
                            GetPropertyValueAsText(
                                lane,
                                "GroupPrefabName"
                            );

                        string invertText =
                            GetPropertyValueAsText(
                                lane,
                                "Invert"
                            );

                        bool isInverted =
                            bool.TryParse(
                                invertText,
                                out bool invertValue
                            ) &&
                            invertValue;

                        if (groupPrefabName.Contains(
                                "CarGroupPrefab",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            carLaneCount++;

                            if (isInverted)
                            {
                                hasInvertedCarLane = true;
                            }
                            else
                            {
                                hasNonInvertedCarLane = true;
                            }
                        }

                        if (groupPrefabName.Contains(
                                "MedianGroupPrefab",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            medianCount++;
                        }

                        if (groupPrefabName.Contains(
                                "SidewalkGroupPrefab",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            sidewalkCount++;
                        }

                        if (groupPrefabName.Contains(
                                "ShoulderGroupPrefab",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            shoulderCount++;
                        }
                    }
                }

                bool isOneWay =
                    carLaneCount > 0 &&
                    hasInvertedCarLane !=
                    hasNonInvertedCarLane;

                string normalizedName =
                    configurationName
                        .Trim()
                        .ToLowerInvariant();

                string normalizedCategory =
                    roadBuilderCategory
                        .Trim()
                        .ToLowerInvariant();

                if (ContainsAny(
                        normalizedCategory,
                        "gravel",
                        "dirt",
                        "unpaved") ||
                    ContainsAny(
                        normalizedName,
                        "gravel",
                        "dirt",
                        "unpaved",
                        "schotter",
                        "feldweg"))
                {
                    detectedCategory =
                        RoadCategory.Dirt;
                }
                else if (ContainsAny(
                             normalizedCategory,
                             "tiled",
                             "pathway",
                             "pedestrian"))
                {
                    detectedCategory =
                        RoadCategory.Alley;
                }
                else if (ContainsAny(
                             normalizedCategory,
                             "publictransport",
                             "public transport",
                             "transit"))
                {
                    detectedCategory =
                        RoadCategory.Standard;
                }
                else if (ContainsAny(
                             normalizedCategory,
                             "highway",
                             "motorway") ||
                         ContainsAny(
                             normalizedName,
                             "highway",
                             "motorway",
                             "freeway",
                             "expressway",
                             "autobahn"))
                {
                    detectedCategory =
                        RoadCategory.Highway;
                }
                else if (ContainsAny(
                             normalizedName,
                             "gasse",
                             "alley",
                             "mews",
                             "passage"))
                {
                    detectedCategory =
                        RoadCategory.Alley;
                }
                else if (ContainsAny(
                             normalizedName,
                             "residential",
                             "suburban",
                             "wohnstraße",
                             "wohnstrasse",
                             "neighbourhood",
                             "neighborhood"))
                {
                    detectedCategory =
                        RoadCategory.Residential;
                }
                else if (isOneWay &&
                         carLaneCount <= 2 &&
                         shoulderCount > 0 &&
                         sidewalkCount == 0)
                {
                    detectedCategory =
                        RoadCategory.Alley;
                }
                else if (carLaneCount >= 4)
                {
                    detectedCategory =
                        RoadCategory.Avenue;
                }
                else if (medianCount > 0 &&
                         carLaneCount >= 3)
                {
                    detectedCategory =
                        RoadCategory.Avenue;
                }
                else if (carLaneCount <= 3 &&
                         sidewalkCount > 0 &&
                         medianCount == 0 &&
                         speedKmh <= 50)
                {
                    detectedCategory =
                        RoadCategory.Residential;
                }
                else
                {
                    detectedCategory =
                        RoadCategory.Standard;
                }

                m_RoadBuilderCategoryCache[prefabName] =
                    detectedCategory;

                Mod.LogDetailed(
                    $"Road Builder road detected automatically: " +
                    $"Prefab: \"{prefabName}\", " +
                    $"Name: \"{configurationName}\", " +
                    $"RB category: \"{roadBuilderCategory}\", " +
                    $"Speed limit: {speedKmh:0.#} km/h " +
                    $"(RB internal: {speedLimit}), " +
                    $"Car lanes: {carLaneCount}, " +
                    $"Medians: {medianCount}, " +
                    $"Sidewalks: {sidewalkCount}, " +
                    $"Shoulders: {shoulderCount}, " +
                    $"One-way road: {isOneWay}, " +
                    $"Detected category: {detectedCategory}."
                );

                return true;
            }
            catch (TargetInvocationException exception)
            {
                Exception actualException =
                    exception.InnerException ??
                    exception;

                Mod.Log.Warn(
                    $"Road Builder road could not be " +
                    $"analyzed: {actualException}"
                );

                return false;
            }
            catch (Exception exception)
            {
                Mod.Log.Warn(
                    $"Road Builder road could not be " +
                    $"analyzed: {exception}"
                );

                return false;
            }
        }


        private static bool ContainsAny(string source, params string[] searchTerms)
        {
            if (string.IsNullOrWhiteSpace(source))
            {
                return false;
            }

            foreach (string searchTerm in searchTerms)
            {
                if (source.Contains(
                        searchTerm,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }


        private static Type FindLoadedType(string fullTypeName)
        {
            Assembly[] loadedAssemblies =
                AppDomain.CurrentDomain.GetAssemblies();

            foreach (Assembly assembly in loadedAssemblies)
            {
                Type foundType =
                    assembly.GetType(
                        fullTypeName,
                        false
                    );

                if (foundType != null)
                {
                    return foundType;
                }
            }

            return null;
        }

        private object GetExistingManagedSystem(Type systemType)
        {
            object existingSystem =
                InvokeWorldSystemMethod(
                    "GetExistingSystemManaged",
                    systemType
                );

            if (existingSystem != null)
            {
                return existingSystem;
            }

            return InvokeWorldSystemMethod(
                "GetOrCreateSystemManaged",
                systemType
            );
        }

        private object InvokeWorldSystemMethod(string methodName, Type systemType)
        {
            MethodInfo[] methods =
                typeof(World).GetMethods(
                    BindingFlags.Public |
                    BindingFlags.Instance
                );

            foreach (MethodInfo method in methods)
            {
                if (method.Name != methodName ||
                    !method.IsGenericMethodDefinition ||
                    method.GetParameters().Length != 0)
                {
                    continue;
                }

                try
                {
                    MethodInfo concreteMethod =
                        method.MakeGenericMethod(
                            systemType
                        );

                    return concreteMethod.Invoke(
                        World,
                        null
                    );
                }
                catch
                {

                }
            }

            return null;
        }

        private Entity GetFirstRoadEdge(Entity aggregateEntity)
        {
            DynamicBuffer<AggregateElement> elements =
                EntityManager.GetBuffer<AggregateElement>(
                    aggregateEntity
                );

            foreach (AggregateElement element in elements)
            {
                Entity roadEdge =
                    element.m_Edge;

                if (roadEdge != Entity.Null &&
                    EntityManager.HasComponent<Road>(
                        roadEdge
                    ))
                {
                    return roadEdge;
                }
            }

            return Entity.Null;
        }

        private static string GetPropertyValueAsText(object source, string propertyName)
        {
            if (source == null)
            {
                return string.Empty;
            }

            PropertyInfo property =
                source
                    .GetType()
                    .GetProperty(
                        propertyName,
                        BindingFlags.Public |
                        BindingFlags.Instance
                    );

            object value =
                property?.GetValue(source);

            return value?.ToString() ??
                   string.Empty;
        }




        protected override void OnCreate()
        {
            base.OnCreate();

            m_AggregateQuery = GetEntityQuery(
                ComponentType.ReadOnly<Aggregate>(),
                ComponentType.ReadOnly<AggregateElement>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>()
            );

            m_NameSystem =
                World.GetOrCreateSystemManaged<NameSystem>();
            m_PrefabSystem =
                World.GetOrCreateSystemManaged<PrefabSystem>();

            CreateDistrictLookup();
            Mod.LogDetailed("RoadNamingSystem was created.");
        }

        protected override void OnGamePreload(Purpose purpose, GameMode mode)
        {
            base.OnGamePreload(purpose, mode);

            // Register the loaded road network first, so it is not renamed as new roads.
            m_InitialRoadsLoaded = false;
            m_UpdateCounter = 0;
            m_ExistingRoadScan = null;
            m_KnownRoads.Clear();
            m_UsedRoadNames.Clear();
            m_BaseGenerators.Clear();
            ResetUndoHistory();
            m_LastAggregateOrderVersion = 0;
            m_LastDiscoveryVersion = 0;
            m_RequestedDistricts = null;
            m_AllDistrictsRequested = false;
            m_NextFullRoadAudit = 0;
            Mod.ConsumeRoadNameUndo();
            Mod.ConsumeExistingRoadScanRequest();
            m_PendingRampNames.Clear();
            m_TrackedRampNames.Clear();
            m_LastRampLinkLog.Clear();
            m_AmbiguousRampsLogged.Clear();
        }

        protected override void OnUpdate()
        {
            // UIUpdate also runs in the main menu and editor.
            if (GameManager.instance == null ||
                GameManager.instance.gameMode != GameMode.Game)
                return;

            try
            {
                if (UpdateRoadNameUndo())
                    return;

                if (UpdateExistingRoadScan())
                    return;

                if (++m_UpdateCounter < CHECK_INTERVAL)
                    return;

                m_UpdateCounter = 0;
                CheckForNewRoads();
                ScheduleTrackedRampRefresh();
                ProcessPendingRampNames();
            }
            catch (Exception exception)
            {
                if (m_ExistingRoadScan != null) CommitUndo(m_ExistingRoadScan.Undo);
                m_ExistingRoadScan = null;
                m_NextFullRoadAudit = 0;
                Mod.Log.Error($"Error in RoadNamingSystem: {exception}");
            }
        }

        private IRoadNameGenerator GetNameGenerator(
            (NamingStyle Style, CustomNameMode CustomMode, NamingTheme Theme) source,
            Dictionary<(NamingStyle Style, CustomNameMode CustomMode, NamingTheme Theme), IRoadNameGenerator> generators)
        {
            if (generators.TryGetValue(source, out IRoadNameGenerator cached))
                return cached;

            if (!m_BaseGenerators.TryGetValue(source.Style, out IRoadNameGenerator generator))
            {
                generator = CreatePreviewGenerator(source.Style, m_UsedRoadNames);
                m_BaseGenerators.Add(source.Style, generator);
            }

            if (source.Theme != NamingTheme.Standard && source.Style != NamingStyle.Sequential)
                generator = new ThemedRoadNameGenerator(generator, source.Style, source.Theme, m_UsedRoadNames);

            var configured = new CustomRoadNameGenerator(generator,
                source.CustomMode, CustomRoadNameList.Names, m_UsedRoadNames);
            generators.Add(source, configured);
            return configured;
        }

        private void RegisterExistingName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && m_UsedRoadNames.Add(name.Trim()) &&
                m_BaseGenerators.TryGetValue(NamingStyle.Sequential, out IRoadNameGenerator sequential))
                sequential.RegisterExistingName(name);
        }

        private void ReconcileRoadName(Entity road)
        {
            string name = m_NameSystem.GetRenderedLabelName(road);
            if (EntityManager.HasComponent<AutomaticallyAssignedRoadName>(road))
                IsAutomaticallyAssignedName(road, name);
            RegisterExistingName(name);
        }

        private readonly HashSet<Entity> m_CurrentRoads = new();
        private readonly List<Entity> m_UnknownRoads = new();

        private void CheckForNewRoads()
        {
            int orderVersion = unchecked((int)m_AggregateQuery.GetCombinedComponentOrderVersion());
            float now = UnityEngine.Time.unscaledTime;
            bool audit = now >= m_NextFullRoadAudit;
            if (m_InitialRoadsLoaded && orderVersion == m_LastAggregateOrderVersion && !audit)
                return;

            try
            {
                if (!m_InitialRoadsLoaded)
                {
                    using var initialRoads = m_AggregateQuery.ToEntityArray(Allocator.Temp);
                    LoadExistingRoads(initialRoads);
                    return;
                }

                m_CurrentRoads.Clear();
                m_UnknownRoads.Clear();
                var currentRoads = m_CurrentRoads;
                var unknownRoads = m_UnknownRoads;

                if (audit)
                {
                    using var roads = m_AggregateQuery.ToEntityArray(Allocator.Temp);
                    foreach (Entity road in roads)
                    {
                        if (!IsRoadAggregate(road)) continue;
                        currentRoads.Add(road);
                        if (!m_KnownRoads.Contains(road)) unknownRoads.Add(road);
                        ReconcileRoadName(road);
                    }
                    RemoveDeletedRoads(currentRoads);
                }
                else
                {
                    // Only inspect structurally changed chunks between full safety audits.
                    using var chunks = m_AggregateQuery.ToArchetypeChunkArray(Allocator.Temp);
                    var entityHandle = GetEntityTypeHandle();
                    var elementHandle = GetBufferTypeHandle<AggregateElement>(true);
                    foreach (ArchetypeChunk chunk in chunks)
                    {
                        if (!chunk.DidOrderChange(m_LastDiscoveryVersion) &&
                            !chunk.DidChange(ref elementHandle, m_LastDiscoveryVersion)) continue;
                        foreach (Entity road in chunk.GetNativeArray(entityHandle))
                        {
                            if (!m_KnownRoads.Contains(road) && IsRoadAggregate(road))
                                unknownRoads.Add(road);
                        }
                    }

                    // External manual name edits must be visible before any new names are assigned.
                    if (unknownRoads.Count != 0)
                    {
                        using var roads = m_AggregateQuery.ToEntityArray(Allocator.Temp);
                        foreach (Entity road in roads)
                            if (IsRoadAggregate(road)) ReconcileRoadName(road);
                    }
                }

                if (unknownRoads.Count == 0) return;

                bool detailedLogging = Mod.Settings?.EnableDetailedLogging ?? false;
                bool automaticallyRename =
                    Mod.Settings?.AutomaticallyRenameNewRoads
                    ?? true;

                int renamedRoadCount = 0;
                int registeredWithoutRenameCount = 0;
                var generators = new Dictionary<(NamingStyle, CustomNameMode, NamingTheme), IRoadNameGenerator>();

                // Main motorways must receive their names before their ramps.
                if (unknownRoads.Count > 1 && ((Mod.Settings?.SelectedNamingStyle == NamingStyle.Sequential) || HasSequentialDistrict()))
                {
                    Entity[] ordered = unknownRoads.ToArray();
                    SortRoadsForNumbering(ordered);
                    unknownRoads.Clear();
                    unknownRoads.AddRange(ordered);
                }
                // Stable partition keeps the spatial order within each road group.
                var rampRoads = new List<Entity>();
                foreach (Entity road in unknownRoads)
                    if (IsHighwayRampCandidate(road)) rampRoads.Add(road);
                if (rampRoads.Count != 0)
                {
                    var rampSet = new HashSet<Entity>(rampRoads);
                    unknownRoads.RemoveAll(rampSet.Contains);
                    unknownRoads.AddRange(rampRoads);
                }


                foreach (Entity aggregateEntity in unknownRoads)
                {
                    m_KnownRoads.Add(aggregateEntity);

                    string currentName =
                        m_NameSystem.GetRenderedLabelName(
                            aggregateEntity
                        );

                    if (!automaticallyRename)
                    {
                        RegisterExistingName(
                            currentName
                        );

                        registeredWithoutRenameCount++;
                        continue;
                    }
                    if (EntityManager.HasComponent<CustomName>(aggregateEntity))
                    {
                        RegisterExistingName(currentName);
                        Mod.LogDetailed(
                            $"Newly detected road {aggregateEntity.Index} already has a custom name; " +
                            $"preserved: \"{currentName}\"."
                        );
                        continue;
                    }

                    string prefabName = detailedLogging ? GetRoadPrefabName(aggregateEntity) : string.Empty;

                    RoadCategory category =
                        DetectRoadCategory(aggregateEntity);

                    var source = GetRoadNameSource(aggregateEntity);
                    bool isRamp = IsHighwayRampCandidate(aggregateEntity);
                    string newName;
                    if (isRamp)
                    {
                        if (!TryCreateRampName(aggregateEntity, out newName))
                        {
                            // The motorway may be connected later; retry.
                            m_PendingRampNames.Add(aggregateEntity);
                            RegisterExistingName(currentName);
                            continue;
                        }
                    }
                    else
                    {
                        newName = GetNameGenerator(source, generators).Generate(category);
                    }

                    if (string.IsNullOrWhiteSpace(newName))
                    {
                        RegisterExistingName(currentName);
                        Mod.LogDetailed("No allowed road name available; the current name was preserved.");
                        continue;
                    }

                    m_NameSystem.SetCustomName(
                        aggregateEntity,
                        newName
                    );
                    RememberAutomaticallyAssignedName(aggregateEntity, newName, isRamp ? null : source.Style);

                    if (isRamp)
                    {
                        m_TrackedRampNames.Add(aggregateEntity);
                        // Avoid a second assignment from the deferred queue.
                        m_PendingRampNames.Remove(aggregateEntity);
                    }

                    RegisterExistingName(
                        newName
                    );

                    renamedRoadCount++;

                    if (detailedLogging) Mod.LogDetailed(
                        $"New road renamed: " +
                        $"Entity {aggregateEntity.Index}, " +
                        $"Prefab: \"{prefabName}\", " +
                        $"Category: {category}, " +
                        $"Naming style: {source.Style}, " +
                        $"Previous name: \"{currentName}\", " +
                        $"New name: \"{newName}\""
                    );
                }

                if (renamedRoadCount > 0)
                {
                    Mod.LogDetailed(
                        $"Total road segments renamed: " +
                        $"{renamedRoadCount}"
                    );
                }

                if (registeredWithoutRenameCount > 0)
                {
                    Mod.LogDetailed(
                        $"{registeredWithoutRenameCount} new " +
                        $"road segments were not renamed because " +
                        $"automatic road naming is " +
                        $"disabled."
                    );
                }

            }
            finally
            {
                m_LastDiscoveryVersion = EntityManager.GlobalSystemVersion;
                m_LastAggregateOrderVersion = unchecked((int)m_AggregateQuery.GetCombinedComponentOrderVersion());
                if (audit) m_NextFullRoadAudit = now + RoadAuditInterval;
            }
        }

        private sealed class ExistingRoadScan
        {
            public Entity[] Roads;
            public HashSet<Entity> Districts;
            public bool WholeCity;
            public bool AllDistricts;
            public bool NeedDistrict;
            public bool OverwriteNames;
            public ExistingRoadMode Mode;
            public NamingStyle Style;
            public CustomNameMode CustomMode;
            public int NextRoad;
            public int NextRamp;
            public int Checked;
            public int Renamed;
            public int Preserved;
            public readonly List<RoadNameUndoEntry> Undo = new();
            public readonly List<(Entity Road, Entity District)> Ramps = new();
            public readonly Dictionary<(NamingStyle, CustomNameMode, NamingTheme), IRoadNameGenerator> Generators = new();
        }

        private bool UpdateExistingRoadScan()
        {
            int frame = UnityEngine.Time.frameCount;
            long started = System.Diagnostics.Stopwatch.GetTimestamp();
            if (m_ExistingRoadScan == null)
            {
                // Leave requests queued until the existing names have been registered.
                if (!m_InitialRoadsLoaded || m_LastExistingRoadScanFrame == frame)
                    return false;

                bool wholeCity = Mod.ConsumeExistingRoadScanRequest();
                if (!wholeCity && !m_AllDistrictsRequested && m_RequestedDistricts == null)
                    return false;

                using NativeArray<Entity> roads = m_AggregateQuery.ToEntityArray(Allocator.Temp);
                foreach (Entity road in roads)
                    if (IsRoadAggregate(road)) RegisterExistingName(m_NameSystem.GetRenderedLabelName(road));
                m_ExistingRoadScan = new ExistingRoadScan
                {
                    Roads = roads.ToArray(),
                    WholeCity = wholeCity,
                    AllDistricts = m_AllDistrictsRequested,
                    Districts = m_RequestedDistricts,
                    NeedDistrict = !wholeCity || !m_DistrictProfiles.IsEmptyIgnoreFilter,
                    OverwriteNames = Mod.Settings?.OverwriteIndividuallyNamedRoads ?? false,
                    Mode = Mod.Settings?.ExistingRoadCheckMode ?? ExistingRoadMode.GameGeneratedOnly,
                    Style = Mod.Settings?.SelectedNamingStyle ?? NamingStyle.American,
                    CustomMode = Mod.Settings?.CustomNames ?? CustomNameMode.Disabled
                };
                if (m_ExistingRoadScan.Style == NamingStyle.Sequential || HasSequentialDistrict())
                    SortRoadsForNumbering(m_ExistingRoadScan.Roads);
                m_AllDistrictsRequested = false;
                m_RequestedDistricts = null;
            }

            // At most one batch per rendered frame.
            if (m_LastExistingRoadScanFrame == frame)
                return true;

            m_LastExistingRoadScanFrame = frame;
            ExistingRoadScan scan = m_ExistingRoadScan;
            double budget = ExistingRoadBatchMilliseconds * System.Diagnostics.Stopwatch.Frequency / 1000;
            for (int step = 0; step < ExistingRoadsPerBatch; step++)
            {
                if (scan.NextRoad < scan.Roads.Length)
                {
                    Entity road = scan.Roads[scan.NextRoad++];
                    if (IsUsableEntity(road) && IsRoadAggregate(road))
                    {
                        Entity district = scan.NeedDistrict ? FindRoadDistrict(road) : Entity.Null;
                        if (scan.WholeCity || (district != Entity.Null &&
                            (scan.AllDistricts || scan.Districts.Contains(district))))
                        {
                            if (IsHighwayRampCandidate(road))
                                scan.Ramps.Add((road, district));
                            else
                                ScanExistingRoad(scan, road, district, false);
                        }
                    }
                }
                else if (scan.NextRamp < scan.Ramps.Count)
                {
                    // Ramp names depend on the names of the main roads.
                    var (road, district) = scan.Ramps[scan.NextRamp++];
                    if (IsUsableEntity(road) && IsRoadAggregate(road) &&
                        (scan.WholeCity || ResolveDistrict(district) != Entity.Null))
                        ScanExistingRoad(scan, road, district, true);
                }
                else
                {
                    if (scan.WholeCity)
                        m_PendingRampNames.UnionWith(m_TrackedRampNames);

                    Mod.LogDetailed($"Existing road scan completed. Checked: {scan.Checked}, " +
                        $"renamed: {scan.Renamed}, preserved: {scan.Preserved}, mode: {scan.Mode}, " +
                        $"overwrite individually named roads: {scan.OverwriteNames}.");
                    CommitUndo(scan.Undo);
                    m_ExistingRoadScan = null;
                    break;
                }

                if (System.Diagnostics.Stopwatch.GetTimestamp() - started >= budget)
                    break;
            }

            return true;
        }

        private void ScanExistingRoad(ExistingRoadScan scan, Entity road, Entity district, bool isRamp)
        {
            scan.Checked++;
            string currentName = m_NameSystem.GetRenderedLabelName(road);
            RoadCategory category = DetectRoadCategory(road);
            var (style, customMode, theme) = GetDistrictNameSource(district, scan.Style, scan.CustomMode);
            var source = (Style: style, CustomMode: customMode,
                Theme: isRamp ? NamingTheme.Standard : theme);
            IRoadNameGenerator generator = GetNameGenerator(source, scan.Generators);

            if (!ShouldRenameExistingRoad(road, currentName, category, scan.Mode, scan.OverwriteNames, generator))
            {
                scan.Preserved++;
                return;
            }

            string newName;
            if (!isRamp || !TryCreateRampName(road, out newName))
            {
                newName = generator.Generate(category);
                if (isRamp && (Mod.Settings?.EnableDetailedLogging ?? false))
                    Mod.LogDetailed($"Ramp {road.Index}: no unambiguous motorway name; " +
                        "using a generated road name for the requested existing-road scan.");
            }

            if (string.IsNullOrWhiteSpace(newName))
            {
                RegisterExistingName(currentName);
                Mod.LogDetailed("No allowed road name available; the current name was preserved.");
                return;
            }

            var undo = CaptureUndo(road, currentName, newName);
            m_NameSystem.SetCustomName(road, newName);
            scan.Undo.Add(undo);
            RememberAutomaticallyAssignedName(road, newName, isRamp ? null : source.Style);
            if (isRamp)
            {
                m_TrackedRampNames.Add(road);
                m_PendingRampNames.Remove(road);
            }
            RegisterExistingName(newName);
            scan.Renamed++;

            if (Mod.Settings?.EnableDetailedLogging ?? false)
                Mod.LogDetailed($"Existing road renamed: Entity {road.Index}, " +
                    $"Prefab: \"{GetRoadPrefabName(road)}\", Category: {category}, Naming style: {source.Style}, " +
                    $"Previous name: \"{currentName}\", New name: \"{newName}\".");
        }

        private bool ShouldRenameExistingRoad(Entity roadEntity, string currentName, RoadCategory category,
            ExistingRoadMode checkMode, bool overwriteNames, IRoadNameGenerator nameGenerator)
        {
            bool hasCustomName = EntityManager.HasComponent<CustomName>(roadEntity);
            bool automaticallyAssigned = IsAutomaticallyAssignedName(roadEntity, currentName);
            if (hasCustomName && !automaticallyAssigned && !overwriteNames)
                return false;

            switch (checkMode)
            {
                case ExistingRoadMode.GameGeneratedOnly:
                    {
                        return !hasCustomName;
                    }

                case ExistingRoadMode.NonMatchingPortfolio:
                    {
                        return !nameGenerator.IsNameFromPortfolio(
                            currentName,
                            category
                        );
                    }

                case ExistingRoadMode.AllRoads:
                    {
                        return true;
                    }

                default:
                    {
                        return false;
                    }
            }
        }

        private bool TryGetRoadEdge(Entity aggregateEntity, out Entity roadEdge)
        {
            roadEdge = Entity.Null;

            if (!EntityManager.HasBuffer<AggregateElement>(aggregateEntity))
            {
                return false;
            }

            DynamicBuffer<AggregateElement> elements =
                EntityManager.GetBuffer<AggregateElement>(
                    aggregateEntity,
                    true
                );

            foreach (AggregateElement element in elements)
            {
                Entity edgeEntity = element.m_Edge;

                if (edgeEntity == Entity.Null)
                {
                    continue;
                }

                if (!EntityManager.HasComponent<Road>(edgeEntity))
                {
                    continue;
                }

                roadEdge = edgeEntity;
                return true;
            }

            return false;
        }

        private RoadCategory DetectRoadCategory(Entity aggregateEntity)
        {
            string prefabName =
                GetRoadPrefabName(aggregateEntity);

            if (string.IsNullOrWhiteSpace(prefabName))
            {
                return RoadCategory.Standard;
            }

            string cleanedPrefabName =
                prefabName.Trim();

            if (s_CustomRoadCategories.TryGetValue(
                    cleanedPrefabName,
                    out RoadCategory mappedCategory))
            {
                return mappedCategory;
            }

            string normalizedName =
                cleanedPrefabName.ToLowerInvariant();


            if (normalizedName.Contains("gravel") ||
                normalizedName.Contains("dirt") ||
                normalizedName.Contains("unpaved"))
            {
                return RoadCategory.Dirt;
            }


            if (normalizedName.Contains("alley"))
            {
                return RoadCategory.Alley;
            }


            if (normalizedName.Contains("highway") ||
                normalizedName.Contains("freeway") ||
                normalizedName.Contains("expressway") ||
                normalizedName.Contains("motorway"))
            {
                return RoadCategory.Highway;
            }


            if (normalizedName.Contains("large") ||
                normalizedName.Contains("xl road") ||
                normalizedName.Contains("arterial") ||
                normalizedName.Contains("boulevard") ||
                normalizedName.Contains("medium road divided"))
            {
                return RoadCategory.Avenue;
            }


            if (normalizedName.Contains("medium road oneway") &&
                normalizedName.Contains("5 lanes"))
            {
                return RoadCategory.Avenue;
            }

            if (normalizedName.Contains("suburban") ||
                normalizedName.Contains("residential") ||
                normalizedName.Contains("neighborhood") ||
                normalizedName.Contains("neighbourhood") ||
                normalizedName.Contains("local road") ||
                normalizedName.Contains("small"))
            {
                return RoadCategory.Residential;
            }


            if (normalizedName.Contains("medium") ||
                normalizedName.Contains("collector"))
            {
                return RoadCategory.Standard;
            }


            if (TryDetectRoadBuilderCategory(
                    aggregateEntity,
                    cleanedPrefabName,
                    out RoadCategory roadBuilderCategory))
            {
                return roadBuilderCategory;
            }


            if (m_UnknownRoadPrefabs.Add(cleanedPrefabName))
            {
                Mod.LogDiagnosticWarning(
                    $"Unknown road prefab: " +
                    $"\"{cleanedPrefabName}\". " +
                    $"Temporary category: Standard."
                );
            }

            return RoadCategory.Standard;
        }

        private string GetRoadPrefabName(Entity aggregateEntity)
        {
            if (!TryGetRoadEdge(
                    aggregateEntity,
                    out Entity roadEdge))
            {
                return "Unknown";
            }

            if (!EntityManager.HasComponent<PrefabRef>(roadEdge))
            {
                return "No PrefabRef";
            }

            PrefabRef prefabRef =
                EntityManager.GetComponentData<PrefabRef>(roadEdge);

            if (prefabRef.m_Prefab == Entity.Null)
            {
                return "Prefab Entity.Null";
            }

            try
            {
                PrefabBase prefab =
                    m_PrefabSystem.GetPrefab<PrefabBase>(
                        prefabRef.m_Prefab
                    );

                if (prefab == null)
                {
                    return "Prefab not found";
                }

                return prefab.name;
            }
            catch (Exception exception)
            {
                Mod.Log.Warn(
                    $"Prefab name for road edge " +
                    $"{roadEdge.Index} could not be read: " +
                    $"{exception.Message}"
                );

                return "Prefab access error";
            }
        }

        private void LoadExistingRoads(NativeArray<Entity> aggregateEntities)
        {
            int roadCount = 0;

            foreach (Entity aggregateEntity in aggregateEntities)
            {
                if (!IsRoadAggregate(aggregateEntity))
                {
                    continue;
                }

                m_KnownRoads.Add(aggregateEntity);

                try
                {
                    string existingName =
                        m_NameSystem.GetRenderedLabelName(aggregateEntity);

                    RegisterExistingName(existingName);

                    if (IsHighwayRampCandidate(aggregateEntity) &&
                        IsAutomaticallyAssignedName(aggregateEntity, existingName))
                    {
                        m_TrackedRampNames.Add(aggregateEntity);
                        m_PendingRampNames.Add(aggregateEntity);
                    }
                }
                catch (Exception exception)
                {
                    Mod.Log.Warn(
                        $"Name of entity {aggregateEntity.Index} " +
                        $"could not be read: {exception.Message}"
                    );
                }

                roadCount++;
            }

            m_InitialRoadsLoaded = true;

            Mod.LogDetailed(
                $"Existing road network registered: {roadCount}"
            );

            Mod.LogDetailed(
                "New roads will now be named using the selected naming style."
            );
        }

        private void RemoveDeletedRoads(HashSet<Entity> existingRoads)
        {
            m_KnownRoads.RemoveWhere(
                roadEntity => !existingRoads.Contains(roadEntity)
            );
            m_PendingRampNames.RemoveWhere(
                roadEntity => !existingRoads.Contains(roadEntity)
            );
            m_TrackedRampNames.RemoveWhere(
                roadEntity => !existingRoads.Contains(roadEntity)
            );
            // Keep diagnostic state bounded when road aggregates are deleted.
            var obsoleteLogEntities = new List<Entity>();
            foreach (Entity roadEntity in m_LastRampLinkLog.Keys)
                if (!existingRoads.Contains(roadEntity))
                    obsoleteLogEntities.Add(roadEntity);
            foreach (Entity roadEntity in obsoleteLogEntities)
            {
                m_LastRampLinkLog.Remove(roadEntity);
                m_AmbiguousRampsLogged.Remove(roadEntity);
            }
        }

        private bool IsRoadAggregate(Entity aggregateEntity)
        {
            return TryGetRoadEdge(
                aggregateEntity,
                out _
            );
        }

        protected override void OnDestroy()
        {
            m_KnownRoads.Clear();
            m_UsedRoadNames.Clear();
            m_BaseGenerators.Clear();
            ResetUndoHistory();
            m_PendingRampNames.Clear();
            m_TrackedRampNames.Clear();
            m_LastRampLinkLog.Clear();
            m_AmbiguousRampsLogged.Clear();
            m_UnknownRoadPrefabs.Clear();
            m_RoadBuilderCategoryCache.Clear();

            Mod.LogDetailed("RoadNamingSystem is shutting down.");

            base.OnDestroy();
        }
    }
}

