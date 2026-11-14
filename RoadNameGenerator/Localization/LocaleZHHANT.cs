using System.Collections.Generic;
using Colossal;

namespace RoadNameGenerator.Localization
{
    public sealed class LocaleZHHANT : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleZHHANT(Setting setting)
        {
            m_Setting = setting;
        }

        public IEnumerable<KeyValuePair<string, string>>
            ReadEntries(
                IList<IDictionaryEntryError> errors,
                Dictionary<string, int> indexCounts)
        {
            return RoadNameGeneratorLocale.AddEntries(new Dictionary<string, string>
            {
                /*
                 * Mod name.
                 */
                {
                    m_Setting.GetSettingsLocaleID(),
                    "Road Name Generator"
                },

                /*
                 * Main tab.
                 */
                {
                    m_Setting.GetOptionTabLocaleID(
                        Setting.kMainSection
                    ),
                    "一般"
                },

                /*
                 * Option groups.
                 */
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kAutomaticNamingGroup
                    ),
                    "自動命名道路"
                },
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kExistingRoadsGroup
                    ),
                    "現有道路"
                },
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kDiagnosticsGroup
                    ),
                    "版本 " + ModVersion.Current
                },

                /*
                 * Naming style setting.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.SelectedNamingStyle)
                    ),
                    "命名風格"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.SelectedNamingStyle)
                    ),
                    "選擇產生道路名稱時使用的地區名稱庫。"
                },

                /*
                 * Automatic naming setting.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(
                            Setting.AutomaticallyRenameNewRoads
                        )
                    ),
                    "自動命名新道路"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(
                            Setting.AutomaticallyRenameNewRoads
                        )
                    ),
                    "新建道路會自動獲得所選命名風格中的名稱。"
                },

                /*
                 * Existing-road check mode.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(
                            Setting.ExistingRoadCheckMode
                        )
                    ),
                    "現有道路檢查模式"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(
                            Setting.ExistingRoadCheckMode
                        )
                    ),
                    "決定手動檢查時取代哪些現有道路名稱。"
                },

                /*
                 * Manual existing-road scan.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.CheckExistingRoads)
                    ),
                    "立即檢查現有道路"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.CheckExistingRoads)
                    ),
                    "使用所選模式對現有道路名稱進行一次檢查。"
                },

                /*
                 * Naming style values.
                 */
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[American]",
                    "美國"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[British]",
                    "英國"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[German]",
                    "德國"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Italian]",
                    "義大利"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[French]",
                    "法國"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Swedish]",
                    "瑞典"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Spanish]",
                    "西班牙"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Canadian]",
                    "加拿大"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Australian]",
                    "澳洲"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Polish]",
                    "波蘭"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Dutch]",
                    "荷蘭"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Swiss]",
                    "瑞士（德語）"
                },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Japanese]", "日本" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Greek]", "希臘" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Russian]", "俄羅斯" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[PortugueseBrazil]", "巴西" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[PortuguesePortugal]", "葡萄牙" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissFrench]", "瑞士（法語）" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissItalian]", "瑞士（義大利語）" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissRomansh]", "瑞士（羅曼什語）" },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Norwegian]",
                    "挪威"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Danish]",
                    "丹麥"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Mexican]",
                    "墨西哥"
                },

                /*
                 * Existing-road mode values.
                 */
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[GameGeneratedOnly]",
                    "僅遊戲產生的名稱"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[NonMatchingPortfolio]",
                    "不屬於所選風格的名稱"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[AllRoads]",
                    "重新命名所有道路"
                },

                /*
                 * Detailed logging.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.EnableDetailedLogging)
                    ),
                    "詳細記錄"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.EnableDetailedLogging)
                    ),
                    "將偵測、檢查及重新命名道路的詳細資訊寫入記錄檔。一般使用時可保持關閉。"
                }
            }, m_Setting, "zh-HANT");
        }

        public void Unload()
        {
        }
    }
}
