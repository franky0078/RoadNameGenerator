// Road Name Generator
// Copyright (C) 2026 franky0078
// Licensed under the GNU General Public License version 3 or later.

using System;
using System.Collections.Generic;

namespace RoadNameGenerator.Naming
{
    internal static class DistrictThemeNames
    {
        // Curated in-game names, grouped by the local and main road types.
        private static readonly Dictionary<(NamingStyle, NamingTheme), (string[] Local, string[] Main)> s_Names = new()
        {
            [(NamingStyle.American, NamingTheme.Harbor)] = (
                new[]
                {
                    "Wharf Lane", "Dock Street", "Tugboat Way",
                    "Shipwright Lane", "Pier Street",
                },
                new[]
                {
                    "Harbor Boulevard", "Port Terminal Drive", "Waterfront Avenue",
                    "Shipyard Road", "Seaport Drive",
                }),

            [(NamingStyle.American, NamingTheme.Industry)] = (
                new[]
                {
                    "Foundry Lane", "Machine Shop Road", "Warehouse Way",
                    "Foundry Street", "Loading Dock Road",
                },
                new[]
                {
                    "Industrial Parkway", "Freight Street", "Railroad Avenue",
                    "Commerce Drive", "Industrial Boulevard",
                }),

            [(NamingStyle.Australian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Ferry Lane", "Jetty Road", "Pilot Lane",
                    "Boat Ramp Road", "Slipway Road",
                },
                new[]
                {
                    "Harbour Esplanade", "Port Access Road", "Foreshore Drive",
                    "Wharf Road", "Docklands Drive",
                }),

            [(NamingStyle.Australian, NamingTheme.Industry)] = (
                new[]
                {
                    "Foundry Lane", "Workshop Way", "Sawmill Road",
                    "Mill Lane", "Smithy Street",
                },
                new[]
                {
                    "Industrial Drive", "Freight Drive", "Enterprise Drive",
                    "Steelworks Road", "Factory Street",
                }),

            [(NamingStyle.British, NamingTheme.Harbor)] = (
                new[]
                {
                    "Dock Lane", "Ropewalk", "Anchor Lane",
                    "Ferry Lane", "Quay Lane",
                },
                new[]
                {
                    "Harbour Road", "Quayside", "Dock Road",
                    "Shipyard Road", "Marine Parade",
                }),

            [(NamingStyle.British, NamingTheme.Industry)] = (
                new[]
                {
                    "Forge Lane", "Foundry Lane", "Mill Lane",
                    "Kiln Lane", "Works Road",
                },
                new[]
                {
                    "Industrial Estate Road", "Steelworks Road", "Gasworks Road",
                    "Foundry Road", "Canal Road",
                }),

            [(NamingStyle.Canadian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Ferry Slip Road", "Pilot Lane", "Wharf Street",
                    "Fish Plant Road", "Wharf Road",
                },
                new[]
                {
                    "Harbour Drive", "Marine Drive", "Shipyard Road",
                    "Port Road", "Waterfront Drive",
                }),

            [(NamingStyle.Canadian, NamingTheme.Industry)] = (
                new[]
                {
                    "Paper Mill Lane", "Foundry Street", "Sawmill Road",
                    "Tannery Road", "Warehouse Road",
                },
                new[]
                {
                    "Industrial Boulevard", "Industrial Park Road", "Pulp Mill Road",
                    "Commerce Parkway", "Foundry Avenue",
                }),

            [(NamingStyle.Danish, NamingTheme.Harbor)] = (
                new[]
                {
                    "Bådebyggervej", "Lodsstien", "Fiskergade",
                    "Molevej", "Pakhusstræde",
                },
                new[]
                {
                    "Havnevej", "Værftsvej", "Havnegade",
                    "Færgevej", "Toldbodgade",
                }),

            [(NamingStyle.Danish, NamingTheme.Industry)] = (
                new[]
                {
                    "Smedevej", "Støberivej", "Værkstedsvej",
                    "Teglværksvej", "Savværksvej",
                },
                new[]
                {
                    "Industrivej", "Fabriksvej", "Erhvervsvej",
                    "Transportvej", "Maskinvej",
                }),

            [(NamingStyle.Dutch, NamingTheme.Harbor)] = (
                new[]
                {
                    "Kadepad", "Loodsstraat", "Touwslagerssteeg",
                    "Veerstraat", "Schippersstraat",
                },
                new[]
                {
                    "Havenweg", "Werfweg", "Havenstraat",
                    "Handelskade", "Veerhaven",
                }),

            [(NamingStyle.Dutch, NamingTheme.Industry)] = (
                new[]
                {
                    "Smidspad", "Gieterijstraat", "Zaagmolenstraat",
                    "Ambachtsweg", "Pakhuisweg",
                },
                new[]
                {
                    "Industrieweg", "Fabrieksstraat", "Nijverheidsweg",
                    "Transportweg", "Bedrijvenweg",
                }),

            [(NamingStyle.French, NamingTheme.Harbor)] = (
                new[]
                {
                    "Rue des Bateliers", "Rue des Calfats", "Rue des Pêcheurs",
                    "Rue de la Capitainerie", "Rue de la Corderie",
                },
                new[]
                {
                    "Quai du Port", "Quai des Docks", "Avenue du Port",
                    "Route de la Jetée", "Quai de la Douane",
                }),

            [(NamingStyle.French, NamingTheme.Industry)] = (
                new[]
                {
                    "Rue de la Fonderie", "Rue des Ateliers", "Impasse de la Forge",
                    "Rue de la Scierie", "Rue de la Tuilerie",
                },
                new[]
                {
                    "Avenue de l’Industrie", "Route des Usines", "Avenue des Forges",
                    "Avenue de la Métallurgie", "Avenue des Entreprises",
                }),

            [(NamingStyle.German, NamingTheme.Harbor)] = (
                new[]
                {
                    "Lotsenweg", "Am Speicher", "Am Trockendock",
                    "Am Kai", "Kranweg",
                },
                new[]
                {
                    "Hafenstraße", "Werftstraße", "Am Industriehafen",
                    "Kaistraße", "Fährstraße",
                }),

            [(NamingStyle.German, NamingTheme.Industry)] = (
                new[]
                {
                    "An der Gießerei", "Am Walzwerk", "Am Sägewerk",
                    "Am Hochofen", "Am Lokschuppen",
                },
                new[]
                {
                    "Industriestraße", "Güterstraße", "Eisenwerkstraße",
                    "Fabrikstraße", "Stahlwerkstraße",
                }),

            [(NamingStyle.Italian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Via dei Barcaioli", "Via dei Calafati", "Via dei Pescatori",
                    "Via del Molo", "Via del Faro",
                },
                new[]
                {
                    "Viale del Porto", "Via dei Cantieri", "Via della Darsena",
                    "Via della Marina", "Via della Dogana",
                }),

            [(NamingStyle.Italian, NamingTheme.Industry)] = (
                new[]
                {
                    "Via delle Officine", "Via della Fonderia", "Via della Segheria",
                    "Via dei Fabbri", "Via della Fornace",
                },
                new[]
                {
                    "Viale dell’Industria", "Via delle Acciaierie", "Via delle Fabbriche",
                    "Viale dell’Artigianato", "Via dell’Interporto",
                }),

            [(NamingStyle.Mexican, NamingTheme.Harbor)] = (
                new[]
                {
                    "Calle de los Pescadores", "Calle Muelle", "Calle del Embarcadero",
                    "Calle del Faro", "Calle Aduana",
                },
                new[]
                {
                    "Avenida del Puerto", "Boulevard Costero", "Paseo del Malecón",
                    "Avenida del Mar", "Avenida de la Marina",
                }),

            [(NamingStyle.Mexican, NamingTheme.Industry)] = (
                new[]
                {
                    "Calle de la Fundición", "Calle de los Talleres", "Calle Herreros",
                    "Calle del Aserradero", "Calle Torneros",
                },
                new[]
                {
                    "Avenida de la Industria", "Avenida Industrial", "Avenida Fundidora",
                    "Avenida Ferrocarril", "Avenida de las Industrias",
                }),

            [(NamingStyle.Norwegian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Losveien", "Sjøbodveien", "Naustveien",
                    "Moloen", "Tollbodgata",
                },
                new[]
                {
                    "Havneveien", "Verftsveien", "Kaigata",
                    "Fergeveien", "Havnegata",
                }),

            [(NamingStyle.Norwegian, NamingTheme.Industry)] = (
                new[]
                {
                    "Smieveien", "Støperiveien", "Sagbruksveien",
                    "Verkstedgata", "Teglverksveien",
                },
                new[]
                {
                    "Industriveien", "Fabrikkveien", "Terminalveien",
                    "Næringsveien", "Stålverksveien",
                }),

            [(NamingStyle.Polish, NamingTheme.Harbor)] = (
                new[]
                {
                    "ulica Bosmańska", "ulica Rybacka", "ulica Marynarska",
                    "ulica Żeglarska", "ulica Kotwiczna",
                },
                new[]
                {
                    "ulica Portowa", "ulica Stoczniowa", "ulica Nadbrzeżna",
                    "ulica Morska", "ulica Okrętowa",
                }),

            [(NamingStyle.Polish, NamingTheme.Industry)] = (
                new[]
                {
                    "ulica Odlewnicza", "ulica Tokarska", "ulica Magazynowa",
                    "ulica Tartaczna", "ulica Warsztatowa",
                },
                new[]
                {
                    "ulica Przemysłowa", "ulica Fabryczna", "ulica Hutnicza",
                    "ulica Towarowa", "ulica Zakładowa",
                }),

            [(NamingStyle.Spanish, NamingTheme.Harbor)] = (
                new[]
                {
                    "Calle del Varadero", "Calle de los Pescadores", "Calle de la Lonja",
                    "Calle del Faro", "Calle de la Aduana",
                },
                new[]
                {
                    "Avenida del Puerto", "Paseo Marítimo", "Avenida de los Astilleros",
                    "Paseo del Muelle", "Carretera del Puerto",
                }),

            [(NamingStyle.Spanish, NamingTheme.Industry)] = (
                new[]
                {
                    "Calle de la Fundición", "Calle del Aserradero", "Calle de los Talleres",
                    "Calle del Horno", "Calle de los Almacenes",
                },
                new[]
                {
                    "Avenida de la Industria", "Avenida de la Siderurgia", "Calle de las Fábricas",
                    "Avenida del Transporte", "Ronda del Polígono",
                }),

            [(NamingStyle.Swedish, NamingTheme.Harbor)] = (
                new[]
                {
                    "Lotsgränd", "Sjöbodsvägen", "Fiskargränd",
                    "Pirvägen", "Tullhusgatan",
                },
                new[]
                {
                    "Hamnallén", "Varvsgatan", "Kajgatan",
                    "Färjevägen", "Hamnleden",
                }),

            [(NamingStyle.Swedish, NamingTheme.Industry)] = (
                new[]
                {
                    "Smedjegränd", "Gjuterigatan", "Sågverksvägen",
                    "Verkstadsgatan", "Tegelbruksvägen",
                },
                new[]
                {
                    "Industrigatan", "Fabriksvägen", "Stålverksvägen",
                    "Transportgatan", "Företagsvägen",
                }),

            [(NamingStyle.SwissFrench, NamingTheme.Harbor)] = (
                new[]
                {
                    "Chemin du Débarcadère", "Chemin du Port", "Chemin de la Navigation",
                    "Chemin de la Jetée", "Rue des Pêcheurs",
                },
                new[]
                {
                    "Quai du Port", "Route du Port", "Route du Lac",
                    "Rue de la Navigation", "Place de la Navigation",
                }),

            [(NamingStyle.SwissFrench, NamingTheme.Industry)] = (
                new[]
                {
                    "Rue de la Fonderie", "Rue des Ateliers", "Chemin de la Scierie",
                    "Chemin de l’Usine", "Chemin de la Tuilerie",
                },
                new[]
                {
                    "Route de l’Industrie", "Rue de l’Industrie", "Route de la Fonderie",
                    "Rue de la Mécanique", "Route de la Zone Industrielle",
                }),

            [(NamingStyle.Swiss, NamingTheme.Harbor)] = (
                new[]
                {
                    "Schiffländeweg", "Stegweg", "Fischerweg",
                    "Hafenweg", "Schifflände",
                },
                new[]
                {
                    "Hafenstrasse", "Schiffländestrasse", "Quaistrasse",
                    "Werftstrasse", "Seequai",
                }),

            [(NamingStyle.Swiss, NamingTheme.Industry)] = (
                new[]
                {
                    "Giessereiweg", "Sägereiweg", "Ziegelhüttenweg",
                    "Werkhofstrasse", "Webereistrasse",
                },
                new[]
                {
                    "Industriestrasse", "Fabrikstrasse", "Güterstrasse",
                    "Gewerbestrasse", "Maschinenstrasse",
                }),

            [(NamingStyle.SwissItalian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Via Pescatori", "Vicolo al Porto", "Via alla Riva",
                    "Sentiero al Porto", "Via Lago",
                },
                new[]
                {
                    "Via al Vecchio Porto", "Viale Lungolago", "Via Debarcadero",
                    "Via al Lago", "Strada del Porto",
                }),

            [(NamingStyle.SwissItalian, NamingTheme.Industry)] = (
                new[]
                {
                    "Via Segheria", "Via Fornace", "Via Cartiera",
                    "Via Mulino", "Via Officina",
                },
                new[]
                {
                    "Via Industria", "Viale Officina", "Via alla Fabbrica",
                    "Strada Industriale", "Via Industrie",
                }),

            [(NamingStyle.SwissRomansh, NamingTheme.Harbor)] = (
                new[]
                {
                    "Senda dal Lej", "Riva d’Lej", "Via vers il Lej",
                    "Via Surpunt", "Veia Cre digl Lai",
                },
                new[]
                {
                    "Via Dimlej", "Via da Surlej", "Veia sur Lai",
                    "Via Lag la Cauma", "Via Lej Alv",
                }),

            [(NamingStyle.SwissRomansh, NamingTheme.Industry)] = (
                new[]
                {
                    "Via da la Resgia", "Via Mulin", "Via Fuorns",
                    "Via Fuschina", "Via Resgia",
                },
                new[]
                {
                    "Via d’Industria", "Via Fabrica", "Via dal Mulin",
                    "Via Punt la Reisga", "Via Resgias",
                }),

            [(NamingStyle.PortuguesePortugal, NamingTheme.Harbor)] = (
                new[]
                {
                    "Rua dos Pescadores", "Rua da Alfândega", "Travessa do Cais",
                    "Rua dos Armazéns", "Rua do Molhe",
                },
                new[]
                {
                    "Avenida do Mar", "Avenida dos Descobrimentos", "Rua dos Estaleiros",
                    "Avenida dos Pescadores", "Avenida Marginal",
                }),

            [(NamingStyle.PortuguesePortugal, NamingTheme.Industry)] = (
                new[]
                {
                    "Rua da Fundição", "Rua das Oficinas", "Rua da Serraria",
                    "Rua da Fábrica", "Rua da Cerâmica",
                },
                new[]
                {
                    "Avenida da Indústria", "Estrada da Zona Industrial", "Avenida das Fábricas",
                    "Rua da Metalurgia", "Rua da Indústria",
                }),

            [(NamingStyle.PortugueseBrazil, NamingTheme.Harbor)] = (
                new[]
                {
                    "Rua dos Estivadores", "Rua da Alfândega", "Travessa dos Pescadores",
                    "Rua do Atracadouro", "Rua do Armazém",
                },
                new[]
                {
                    "Avenida Portuária", "Avenida do Cais", "Avenida Beira-Mar",
                    "Avenida Beira Rio", "Avenida do Porto",
                }),

            [(NamingStyle.PortugueseBrazil, NamingTheme.Industry)] = (
                new[]
                {
                    "Rua da Fundição", "Rua das Oficinas", "Rua dos Metalúrgicos",
                    "Rua da Serraria", "Rua da Olaria",
                },
                new[]
                {
                    "Avenida Industrial", "Avenida das Indústrias", "Avenida Perimetral",
                    "Avenida das Fábricas", "Avenida dos Operários",
                }),

            [(NamingStyle.Japanese, NamingTheme.Harbor)] = (
                new[]
                {
                    "浜通り", "運河通り", "倉庫通り",
                    "漁港通り", "渡船場通り",
                },
                new[]
                {
                    "臨港通り", "臨港道路", "開港通り",
                    "みなと大通り", "海岸通り",
                }),

            [(NamingStyle.Japanese, NamingTheme.Industry)] = (
                new[]
                {
                    "鋳物通り", "製材所通り", "工場横丁",
                    "倉庫街通り", "機械工場通り",
                },
                new[]
                {
                    "産業通り", "南平工業団地通り", "産業道路",
                    "製鉄所通り", "物流センター通り",
                }),

            [(NamingStyle.Greek, NamingTheme.Harbor)] = (
                new[]
                {
                    "Ψαράδων", "Απωλεσθέντων Ναυτικών", "Πλατεία Λιμένος",
                    "Φάρου", "Αλιέων",
                },
                new[]
                {
                    "Ακτή Ποσειδώνος", "Ακτή Μιαούλη", "Ακτή Κονδύλη",
                    "Παραλιακή", "Λεωφόρος Νίκης",
                }),

            [(NamingStyle.Greek, NamingTheme.Industry)] = (
                new[]
                {
                    "Εργοστασίου", "Μύλων", "Εργατών",
                    "Καπνεργατών", "Μεταλλείων",
                },
                new[]
                {
                    "Βιομηχανίας", "Οδός 3", "Οδός 7Α",
                    "Οδός 12", "Οδός 15Γ",
                }),

            [(NamingStyle.Russian, NamingTheme.Harbor)] = (
                new[]
                {
                    "Причальный переулок", "Якорная улица", "Рыбацкая улица",
                    "Лоцманская улица", "Портовый переулок",
                },
                new[]
                {
                    "Портовая улица", "улица Судостроителей", "Приморский проспект",
                    "Морская набережная", "Морской проспект",
                }),

            [(NamingStyle.Russian, NamingTheme.Industry)] = (
                new[]
                {
                    "Литейный переулок", "Складская улица", "Слесарная улица",
                    "Мельничный переулок", "улица Мастеровых",
                },
                new[]
                {
                    "Промышленная улица", "Заводская улица", "проспект Металлургов",
                    "Индустриальное шоссе", "шоссе Металлургов",
                }),
        };

        internal static IReadOnlyList<string> Get(NamingStyle style, NamingTheme theme, RoadCategory category)
        {
            if (category == RoadCategory.Highway || category == RoadCategory.Dirt ||
                !s_Names.TryGetValue((style, theme), out var names))
                return Array.Empty<string>();

            return category == RoadCategory.Standard || category == RoadCategory.Avenue
                ? names.Main : names.Local;
        }
    }
}
