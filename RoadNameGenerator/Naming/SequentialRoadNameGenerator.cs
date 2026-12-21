using System;
using System.Collections.Generic;
using System.Globalization;

namespace RoadNameGenerator.Naming
{
    internal sealed class SequentialRoadNameGenerator : IRoadNameGenerator, ISharedNameRegistry
    {
        private HashSet<string> m_UsedNames = new(StringComparer.OrdinalIgnoreCase);
        private static readonly string[] s_Suffixes = { "Street", "Avenue", "Alley", "Road" };
        private readonly AmericanRoadNameGenerator m_Highways = new();
        private readonly Dictionary<string, int> m_Next = new(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> m_Blocked = new(StringComparer.OrdinalIgnoreCase);
        private int m_ExclusionRevision = -1;
        private int m_ActiveExclusions = -1;

        public void UseNameRegistry(HashSet<string> names)
        {
            m_UsedNames = names;
            m_Highways.UseNameRegistry(names);
            m_Next.Clear();
            m_Blocked.Clear();
        }

        private static string Suffix(RoadCategory category) => category switch
        {
            RoadCategory.Avenue => "Avenue",
            RoadCategory.Alley => "Alley",
            RoadCategory.Dirt => "Road",
            _ => "Street"
        };

        private static string Format(int number, string suffix)
        {
            int lastTwo = number % 100;
            string ordinal = lastTwo >= 11 && lastTwo <= 13 ? "th" : (number % 10) switch
            {
                1 => "st", 2 => "nd", 3 => "rd", _ => "th"
            };
            return number.ToString(CultureInfo.InvariantCulture) + ordinal + " " + suffix;
        }

        private static bool TryNumber(string name, string suffix, out int number)
        {
            number = 0;
            if (string.IsNullOrWhiteSpace(name)) return false;
            name = name.Trim();
            int length = 0;
            while (length < name.Length && name[length] >= '0' && name[length] <= '9') length++;
            return length > 0 && int.TryParse(name.Substring(0, length), NumberStyles.None,
                CultureInfo.InvariantCulture, out number) && number > 0 &&
                string.Equals(name, Format(number, suffix), StringComparison.OrdinalIgnoreCase);
        }

        public string Generate(RoadCategory category)
        {
            if (category == RoadCategory.Highway) return m_Highways.Generate(category);
            if (RoadNameExclusionList.ExcludesEverything) return null;
            string suffix = Suffix(category);
            if (m_ExclusionRevision != RoadNameExclusionList.Revision || m_ActiveExclusions != RoadNameExclusionList.ActiveCount)
            {
                m_ExclusionRevision = RoadNameExclusionList.Revision;
                m_ActiveExclusions = RoadNameExclusionList.ActiveCount;
                m_Blocked.Clear();
            }
            if (m_Blocked.Contains(suffix)) return null;
            if (!m_Next.TryGetValue(suffix, out int next))
            {
                next = 1;
                foreach (string used in m_UsedNames)
                    if (TryNumber(used, suffix, out int number) && number >= next && number < int.MaxValue)
                        next = number + 1;
            }

            // Bound excluded-name searches even when a wildcard blocks an entire category.
            for (int attempt = 0; attempt < 4096 && next < int.MaxValue; attempt++, next++)
            {
                string candidate = Format(next, suffix);
                if (m_UsedNames.Contains(candidate) || RoadNameExclusionList.IsExcluded(candidate)) continue;
                m_UsedNames.Add(candidate);
                m_Next[suffix] = next + 1;
                return candidate;
            }
            m_Blocked.Add(suffix);
            return null;
        }

        public bool IsNameFromPortfolio(string name, RoadCategory category) =>
            category == RoadCategory.Highway ? m_Highways.IsNameFromPortfolio(name, category) :
            TryNumber(name, Suffix(category), out _);

        public void RegisterExistingName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return;
            m_UsedNames.Add(name.Trim());
            foreach (string suffix in s_Suffixes)
                if (m_Next.TryGetValue(suffix, out int next) && TryNumber(name, suffix, out int number) &&
                    number >= next && number < int.MaxValue)
                    m_Next[suffix] = number + 1;
        }
    }
}
