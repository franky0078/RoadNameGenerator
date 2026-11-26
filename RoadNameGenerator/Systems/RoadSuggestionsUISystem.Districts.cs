using System.Collections.Generic;
using System.Linq;
using Colossal.UI.Binding;
using Game.Areas;
using Game.Common;
using Game.Tools;
using RoadNameGenerator.Naming;
using Unity.Collections;
using Unity.Entities;

namespace RoadNameGenerator.Systems
{
    public partial class RoadSuggestionsUISystem
    {
        private EntityQuery m_DistrictQuery;
        private Entity m_SelectedDistrict;
        private RawValueBinding m_DistrictsBinding;
        private List<(string Id, string Name, int Style, NamingTheme Theme)> m_DistrictRows = new();
        private bool m_DistrictsOpen;
        private float m_NextDistrictRefresh;

        private void CreateDistrictBindings()
        {
            m_DistrictQuery = GetEntityQuery(
                ComponentType.ReadOnly<District>(),
                ComponentType.Exclude<Deleted>(),
                ComponentType.Exclude<Temp>());

            AddUpdateBinding(new GetterValueBinding<string>(Group, "selectedDistrict",
                () => DistrictId(m_SelectedDistrict)));
            AddUpdateBinding(new GetterValueBinding<string>(Group, "selectedDistrictName",
                () => m_NamingSystem.GetDistrictName(m_SelectedDistrict)));
            AddUpdateBinding(new GetterValueBinding<int>(Group, "selectedDistrictStyle",
                () => m_NamingSystem.GetDistrictStyle(m_SelectedDistrict)));
            AddUpdateBinding(new GetterValueBinding<int>(Group, "selectedDistrictTheme",
                () => (int)m_NamingSystem.GetDistrictTheme(m_SelectedDistrict)));
            m_DistrictsBinding = new RawValueBinding(Group, "districts", WriteDistricts);
            AddBinding(m_DistrictsBinding);
            AddBinding(new TriggerBinding<int>(Group, "setDistrictsOpen", value =>
            {
                m_DistrictsOpen = value != 0 && m_Open;
                if (m_DistrictsOpen)
                    RefreshDistricts();
            }));
            AddBinding(new TriggerBinding<string, int>(Group, "setDistrictStyle", SetDistrictStyle));
            AddBinding(new TriggerBinding<string, int>(Group, "setDistrictTheme", SetDistrictTheme));
            AddBinding(new TriggerBinding<string>(Group, "scanDistrict", ScanDistrict));
            AddBinding(new TriggerBinding(Group, "scanAllDistricts", () =>
            {
                if (!m_Open || !m_DistrictsOpen || m_DistrictRows.Count == 0)
                    return;

                m_NamingSystem.RequestDistrictRoadScan(Entity.Null);
                m_Message = "RoadNameGenerator.UI.ScanQueued";
            }));
        }

        private void UpdateDistricts()
        {
            m_SelectedDistrict = m_NamingSystem.ResolveDistrict(m_SelectedInfo.selectedEntity);

            if (m_DistrictsOpen && UnityEngine.Time.unscaledTime >= m_NextDistrictRefresh)
                RefreshDistricts();
        }

        private static string DistrictId(Entity district) => district == Entity.Null
            ? string.Empty : $"{district.Index}:{district.Version}";

        private Entity ResolveDistrictAction(string id)
        {
            if (!m_Open || string.IsNullOrEmpty(id))
                return Entity.Null;

            string[] parts = id.Split(':');
            if (parts.Length != 2 || !int.TryParse(parts[0], out int index) ||
                !int.TryParse(parts[1], out int version))
                return Entity.Null;

            Entity district = new Entity { Index = index, Version = version };
            if (district != m_NamingSystem.ResolveDistrict(m_SelectedInfo.selectedEntity) &&
                !m_DistrictsOpen)
                return Entity.Null;

            return m_NamingSystem.ResolveDistrict(district);
        }

        private void ScanDistrict(string id)
        {
            Entity district = ResolveDistrictAction(id);
            if (district == Entity.Null)
                return;

            m_NamingSystem.RequestDistrictRoadScan(district);
            m_Message = "RoadNameGenerator.UI.ScanQueued";
        }

        private void SetDistrictStyle(string id, int style)
        {
            Entity district = ResolveDistrictAction(id);
            if (district == Entity.Null || !m_NamingSystem.SetDistrictStyle(district, style))
                return;

            RefreshDistrictSettings();
        }

        private void SetDistrictTheme(string id, int theme)
        {
            Entity district = ResolveDistrictAction(id);
            if (district != Entity.Null && m_NamingSystem.SetDistrictTheme(district, theme))
                RefreshDistrictSettings();
        }

        private void RefreshDistrictSettings()
        {
            if (m_DistrictsOpen)
                RefreshDistricts();
            if (m_Road != Entity.Null)
                Refresh();
        }

        private void RefreshDistricts()
        {
            m_NextDistrictRefresh = UnityEngine.Time.unscaledTime + 0.5f;
            using NativeArray<Entity> districts = m_DistrictQuery.ToEntityArray(Allocator.Temp);
            var rows = new List<(string Id, string Name, int Style, NamingTheme Theme)>(districts.Length);
            foreach (Entity district in districts)
                rows.Add((DistrictId(district), m_NamingSystem.GetDistrictName(district),
                    m_NamingSystem.GetDistrictStyle(district), m_NamingSystem.GetDistrictTheme(district)));

            rows.Sort((first, second) =>
            {
                int name = System.StringComparer.CurrentCultureIgnoreCase.Compare(first.Name, second.Name);
                return name != 0 ? name : System.StringComparer.Ordinal.Compare(first.Id, second.Id);
            });
            if (rows.SequenceEqual(m_DistrictRows))
                return;

            m_DistrictRows = rows;
            m_DistrictsBinding.Update();
        }

        private void WriteDistricts(IJsonWriter writer)
        {
            writer.ArrayBegin(m_DistrictRows.Count);
            foreach (var row in m_DistrictRows)
            {
                writer.TypeBegin("RoadNameGenerator.DistrictRow");
                writer.PropertyName("id");
                writer.Write(row.Id);
                writer.PropertyName("name");
                writer.Write(row.Name);
                writer.PropertyName("style");
                writer.Write(row.Style);
                writer.PropertyName("theme");
                writer.Write((int)row.Theme);
                writer.TypeEnd();
            }
            writer.ArrayEnd();
        }
    }
}
