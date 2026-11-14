// Road Name Generator
// Copyright (C) 2026 franky0078
// Licensed under the GNU General Public License version 3 or later.

using System;

namespace RoadNameGenerator.Naming
{
    public sealed class GreekRoadNameGenerator : RegionalRoadNameGenerator
    {
        public GreekRoadNameGenerator() : base(
            new[]
            {
                GreekRoadNames.Dirt,
                GreekRoadNames.Alley,
                GreekRoadNames.Residential,
                GreekRoadNames.Standard,
                GreekRoadNames.Avenue
            },
            GreekRoadNames.Highway,
            Array.Empty<string>(),
            new[] { "Αγροτικός δρόμος ", "Πάροδος ", "Οδός ", "Κεντρική οδός ", "Λεωφόρος ", "Αυτοκινητόδρομος " })
        {
        }
    }
}
