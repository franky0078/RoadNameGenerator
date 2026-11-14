// Road Name Generator
// Copyright (C) 2026 franky0078
// Licensed under the GNU General Public License version 3 or later.

using System;

namespace RoadNameGenerator.Naming
{
    public sealed class RussianRoadNameGenerator : RegionalRoadNameGenerator
    {
        public RussianRoadNameGenerator() : base(
            new[]
            {
                RussianRoadNames.Dirt,
                RussianRoadNames.Alley,
                RussianRoadNames.Residential,
                RussianRoadNames.Standard,
                RussianRoadNames.Avenue
            },
            RussianRoadNames.Highway,
            Array.Empty<string>(),
            new[] { "Грунтовая дорога ", "Переулок ", "Улица ", "Городская улица ", "Проспект ", "Автомагистраль " })
        {
        }
    }
}
