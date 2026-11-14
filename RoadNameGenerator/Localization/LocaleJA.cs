using System.Collections.Generic;
using Colossal;

namespace RoadNameGenerator.Localization
{
    public sealed class LocaleJA : IDictionarySource
    {
        private readonly Setting m_Setting;

        public LocaleJA(Setting setting)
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
                    "全般"
                },

                /*
                 * Option groups.
                 */
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kAutomaticNamingGroup
                    ),
                    "道路名の自動設定"
                },
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kExistingRoadsGroup
                    ),
                    "既存の道路"
                },
                {
                    m_Setting.GetOptionGroupLocaleID(
                        Setting.kDiagnosticsGroup
                    ),
                    "バージョン " + ModVersion.Current
                },

                /*
                 * Naming style setting.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.SelectedNamingStyle)
                    ),
                    "命名スタイル"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.SelectedNamingStyle)
                    ),
                    "道路名の生成に使用する地域別の名前リストを選択します。"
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
                    "新しい道路に自動で名前を付ける"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(
                            Setting.AutomaticallyRenameNewRoads
                        )
                    ),
                    "新しく建設した道路に、選択した命名スタイルの名前を自動で付けます。"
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
                    "既存の道路の確認モード"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(
                            Setting.ExistingRoadCheckMode
                        )
                    ),
                    "手動確認で置き換える既存の道路名を指定します。"
                },

                /*
                 * Manual existing-road scan.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.CheckExistingRoads)
                    ),
                    "既存の道路を今すぐ確認"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.CheckExistingRoads)
                    ),
                    "選択したモードで既存の道路名を一度確認します。"
                },

                /*
                 * Naming style values.
                 */
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[American]",
                    "アメリカ"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[British]",
                    "イギリス"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[German]",
                    "ドイツ"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Italian]",
                    "イタリア"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[French]",
                    "フランス"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Swedish]",
                    "スウェーデン"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Spanish]",
                    "スペイン"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Canadian]",
                    "カナダ"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Australian]",
                    "オーストラリア"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Polish]",
                    "ポーランド"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Dutch]",
                    "オランダ"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Swiss]",
                    "スイス（ドイツ語）"
                },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Japanese]", "日本" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Greek]", "ギリシャ" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Russian]", "ロシア" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[PortugueseBrazil]", "ブラジル" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[PortuguesePortugal]", "ポルトガル" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissFrench]", "スイス（フランス語）" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissItalian]", "スイス（イタリア語）" },
                { "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[SwissRomansh]", "スイス（ロマンシュ語）" },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Norwegian]",
                    "ノルウェー"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Danish]",
                    "デンマーク"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.NAMINGSTYLE[Mexican]",
                    "メキシコ"
                },

                /*
                 * Existing-road mode values.
                 */
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[GameGeneratedOnly]",
                    "ゲームが生成した名前のみ"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[NonMatchingPortfolio]",
                    "選択したスタイルに含まれない名前"
                },
                {
                    "Options.RoadNameGenerator.RoadNameGenerator.Mod.EXISTINGROADMODE[AllRoads]",
                    "すべての道路名を変更"
                },

                /*
                 * Detailed logging.
                 */
                {
                    m_Setting.GetOptionLabelLocaleID(
                        nameof(Setting.EnableDetailedLogging)
                    ),
                    "詳細ログ"
                },
                {
                    m_Setting.GetOptionDescLocaleID(
                        nameof(Setting.EnableDetailedLogging)
                    ),
                    "検出・確認・改名した道路の詳細をログファイルに記録します。通常は無効のままで構いません。"
                }
            }, m_Setting, "ja");
        }

        public void Unload()
        {
        }
    }
}
