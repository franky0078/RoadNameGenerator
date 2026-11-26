using System;
using System.Collections.Generic;

namespace RoadNameGenerator.Naming
{
    internal sealed class ThemedRoadNameGenerator : IRoadNameGenerator
    {
        private readonly IRoadNameGenerator m_Fallback;
        private readonly NamingStyle m_Style;
        private readonly NamingTheme m_Theme;
        private readonly HashSet<string> m_UsedNames;
        private readonly Random m_Random = new();

        public ThemedRoadNameGenerator(IRoadNameGenerator fallback, NamingStyle style,
            NamingTheme theme, HashSet<string> usedNames)
        {
            m_Fallback = fallback;
            m_Style = style;
            m_Theme = theme;
            m_UsedNames = usedNames;
        }

        public string Generate(RoadCategory category)
        {
            if (category != RoadCategory.Highway && m_Random.Next(3) != 0)
            {
                string selected = null;
                int available = 0;
                foreach (string candidate in DistrictThemeNames.Get(m_Style, m_Theme, category))
                {
                    if (!m_UsedNames.Contains(candidate) && !RoadNameExclusionList.IsExcluded(candidate) &&
                        m_Random.Next(++available) == 0)
                        selected = candidate;
                }
                if (selected != null)
                {
                    RegisterExistingName(selected);
                    return selected;
                }
            }

            return m_Fallback.Generate(category);
        }

        public bool IsNameFromPortfolio(string name, RoadCategory category)
        {
            if (m_Fallback.IsNameFromPortfolio(name, category))
                return true;

            foreach (string candidate in DistrictThemeNames.Get(m_Style, m_Theme, category))
                if (string.Equals(candidate, name?.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;

            return false;
        }

        public void RegisterExistingName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            m_UsedNames.Add(name.Trim());
            m_Fallback.RegisterExistingName(name);
        }
    }
}
