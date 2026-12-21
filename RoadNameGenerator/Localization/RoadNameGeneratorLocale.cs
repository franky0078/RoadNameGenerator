using System.Collections.Generic;
using RoadNameGenerator.Naming;

namespace RoadNameGenerator.Localization
{
    internal static class RoadNameGeneratorLocale
    {
        public static IEnumerable<KeyValuePair<string, string>> AddEntries(
            Dictionary<string, string> entries, Setting setting, string language)
        {
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.NamingStyleSelection))] =
                entries[setting.GetOptionLabelLocaleID(nameof(Setting.SelectedNamingStyle))];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.NamingStyleSelection))] =
                entries[setting.GetOptionDescLocaleID(nameof(Setting.SelectedNamingStyle))];
            string[] text;
            switch (language)
            {
                default:
                    text = new[]
                    {
                        "Custom road names", // CustomNamesGroup
                        "Individual roads", // SingleRoadGroup
                        "Name source", // CustomNamesLabel
                        "Choose the selected naming style, only your custom list, or a 50/50 mix while custom names are available. In custom-only mode, roads keep their current names when the list is empty or exhausted.", // CustomNamesDesc
                        "Open name list folder", // OpenFolderLabel
                        "Opens ModsData/RoadNameGenerator. Edit CustomRoadNames.txt as UTF-8: one complete road name per line. Empty lines and # comments are ignored. Names longer than 128 characters are ignored.", // OpenFolderDesc
                        "Reload custom name list", // ReloadLabel
                        "Reloads CustomRoadNames.txt without restarting the game. Duplicate entries are ignored. Existing roads are not renamed by reloading.", // ReloadDesc
                        "Show road name button", // ShowButtonLabel
                        "Shows a toolbar button for a movable window with suggestions for the selected road. Click a suggestion to apply it.", // ShowButtonDesc
                        "Selected naming style", // Disabled
                        "Only custom names", // CustomOnly
                        "Mix custom names and naming style", // Mixed
                        "Road name suggestions", // Toggle
                        "Road Name Generator", // Title
                        "Current road name", // CurrentName
                        "Name suggestions", // Suggestions
                        "Apply", // Apply
                        "Apply this name to the selected road.", // ApplyHint
                        "New suggestions", // Refresh
                        "No unused names are available. Add more names to your custom list or select another name source in the mod options.", // NoSuggestions
                        "Select a road using the game’s information tool. The suggestions apply to the entire named road, including its connected segments.", // SelectRoad
                        "Loaded custom names", // CustomList
                        "CustomRoadNames.txt: one complete name per line. Select the name source in the dropdown above.", // ListHint
                        "Open folder", // OpenFolder
                        "Reload list", // ReloadList
                        "Could not read the list. Check the file, UTF-8 encoding and access permissions. The last successfully loaded list is retained.", // ListError
                        "Road renamed.", // Applied
                        "The road or name is no longer available. Suggestions have been refreshed.", // Unavailable
                        "The selection or settings changed. Suggestions have been refreshed.", // Stale
                        "No list loaded", // NoList
                        "Naming style", // NamingStyle
                        "Choose a naming style or your custom list here. The selection is saved in the mod options and suggestions are refreshed.", // NamingStyleHint
                        "Custom name list", // CustomListSource
                    };
                    break;
                case "ja":
                    text = new[]
                    {
                        "カスタム道路名", // CustomNamesGroup
                        "個別の道路", // SingleRoadGroup
                        "名前の取得元", // CustomNamesLabel
                        "選択したスタイル、カスタムリストのみ、またはカスタム名が残っている間は両方を50/50で使用します。カスタム名のみの場合、リストが空か使い切られると現在の道路名を維持します。", // CustomNamesDesc
                        "名前リストのフォルダーを開く", // OpenFolderLabel
                        "ModsData/RoadNameGeneratorを開きます。CustomRoadNames.txtをUTF-8で編集し、1行に完全な道路名を1つ入力してください。空行、#コメント、128文字を超える名前は無視されます。", // OpenFolderDesc
                        "カスタム名前リストを再読み込み", // ReloadLabel
                        "ゲームを再起動せずにCustomRoadNames.txtを再読み込みします。重複は無視されます。既存の道路名は変更しません。", // ReloadDesc
                        "道路名ボタンを表示", // ShowButtonLabel
                        "選択した道路の名前候補を表示する移動可能なウィンドウのボタンをツールバーに表示します。候補をクリックすると適用されます。", // ShowButtonDesc
                        "選択した命名スタイル", // Disabled
                        "カスタム名のみ", // CustomOnly
                        "カスタム名とスタイルを混合", // Mixed
                        "道路名の候補", // Toggle
                        "Road Name Generator", // Title
                        "現在の道路名", // CurrentName
                        "名前の候補", // Suggestions
                        "適用", // Apply
                        "この名前を選択した道路に適用します。", // ApplyHint
                        "候補を更新", // Refresh
                        "未使用の名前がありません。カスタムリストに名前を追加するか、Mod設定で別の取得元を選択してください。", // NoSuggestions
                        "ゲームの情報ツールで道路を選択してください。候補は接続された区間を含む、名前を共有する道路全体に適用されます。", // SelectRoad
                        "読み込んだカスタム名", // CustomList
                        "CustomRoadNames.txt：1行に完全な名前を1つ入力します。上のドロップダウンで取得元を選択してください。", // ListHint
                        "フォルダーを開く", // OpenFolder
                        "リストを再読み込み", // ReloadList
                        "リストを読み込めませんでした。ファイル、UTF-8形式、アクセス権を確認してください。最後に正常に読み込んだリストを維持します。", // ListError
                        "道路名を変更しました。", // Applied
                        "道路または名前を利用できなくなりました。候補を更新しました。", // Unavailable
                        "選択または設定が変更されました。候補を更新しました。", // Stale
                        "リスト未読み込み", // NoList
                        "命名スタイル", // NamingStyle
                        "命名スタイルまたはカスタムリストを選択してください。選択はMod設定に保存され、候補が更新されます。", // NamingStyleHint
                        "カスタム名前リスト", // CustomListSource
                    };
                    break;
                case "ko":
                    text = new[]
                    {
                        "사용자 지정 도로 이름", // CustomNamesGroup
                        "개별 도로", // SingleRoadGroup
                        "이름 출처", // CustomNamesLabel
                        "선택한 스타일, 사용자 목록만 또는 사용자 이름이 남아 있는 동안 두 출처를 50/50으로 사용합니다. 사용자 이름 전용 모드에서는 목록이 비어 있거나 소진되면 현재 도로 이름을 유지합니다.", // CustomNamesDesc
                        "이름 목록 폴더 열기", // OpenFolderLabel
                        "ModsData/RoadNameGenerator를 엽니다. CustomRoadNames.txt를 UTF-8로 편집하고 한 줄에 완전한 도로 이름 하나를 입력하세요. 빈 줄, # 주석 및 128자를 초과하는 이름은 무시됩니다.", // OpenFolderDesc
                        "사용자 이름 목록 다시 불러오기", // ReloadLabel
                        "게임을 다시 시작하지 않고 CustomRoadNames.txt를 다시 불러옵니다. 중복 항목은 무시되며 기존 도로 이름은 바뀌지 않습니다.", // ReloadDesc
                        "도로 이름 버튼 표시", // ShowButtonLabel
                        "선택한 도로의 이름을 제안하는 이동 가능한 창의 버튼을 도구 모음에 표시합니다. 제안을 클릭하면 적용됩니다.", // ShowButtonDesc
                        "선택한 이름 스타일", // Disabled
                        "사용자 이름만", // CustomOnly
                        "사용자 이름과 스타일 혼합", // Mixed
                        "도로 이름 제안", // Toggle
                        "Road Name Generator", // Title
                        "현재 도로 이름", // CurrentName
                        "이름 제안", // Suggestions
                        "적용", // Apply
                        "이 이름을 선택한 도로에 적용합니다.", // ApplyHint
                        "새 제안", // Refresh
                        "사용하지 않은 이름이 없습니다. 사용자 목록에 이름을 추가하거나 모드 설정에서 다른 이름 출처를 선택하세요.", // NoSuggestions
                        "게임의 정보 도구로 도로를 선택하세요. 제안은 연결된 구간을 포함하여 같은 이름을 사용하는 도로 전체에 적용됩니다.", // SelectRoad
                        "불러온 사용자 이름", // CustomList
                        "CustomRoadNames.txt: 한 줄에 완전한 이름 하나를 입력하세요. 위의 드롭다운에서 이름 출처를 선택하세요.", // ListHint
                        "폴더 열기", // OpenFolder
                        "목록 다시 불러오기", // ReloadList
                        "목록을 읽지 못했습니다. 파일, UTF-8 인코딩 및 접근 권한을 확인하세요. 마지막으로 정상적으로 불러온 목록을 유지합니다.", // ListError
                        "도로 이름을 변경했습니다.", // Applied
                        "도로 또는 이름을 더 이상 사용할 수 없습니다. 제안을 새로 고쳤습니다.", // Unavailable
                        "선택 또는 설정이 변경되었습니다. 제안을 새로 고쳤습니다.", // Stale
                        "불러온 목록 없음", // NoList
                        "이름 스타일", // NamingStyle
                        "이름 스타일이나 사용자 목록을 선택하세요. 선택은 모드 설정에 저장되며 제안이 새로 고쳐집니다.", // NamingStyleHint
                        "사용자 이름 목록", // CustomListSource
                    };
                    break;
                case "ru":
                    text = new[]
                    {
                        "Свои названия дорог", // CustomNamesGroup
                        "Отдельные дороги", // SingleRoadGroup
                        "Источник названий", // CustomNamesLabel
                        "Использует выбранный стиль, только свой список или оба источника в пропорции 50/50, пока доступны свои названия. В режиме только своего списка дороги сохраняют текущие названия, если список пуст или исчерпан.", // CustomNamesDesc
                        "Открыть папку списка названий", // OpenFolderLabel
                        "Открывает ModsData/RoadNameGenerator. Редактируйте CustomRoadNames.txt в UTF-8: одно полное название дороги на строку. Пустые строки, комментарии # и названия длиннее 128 символов игнорируются.", // OpenFolderDesc
                        "Перезагрузить свой список названий", // ReloadLabel
                        "Перезагружает CustomRoadNames.txt без перезапуска игры. Повторы игнорируются. Названия существующих дорог при этом не меняются.", // ReloadDesc
                        "Показывать кнопку названий дорог", // ShowButtonLabel
                        "Показывает на панели инструментов кнопку перемещаемого окна с предложениями для выбранной дороги. Нажмите на предложение, чтобы применить его.", // ShowButtonDesc
                        "Выбранный стиль", // Disabled
                        "Только свои названия", // CustomOnly
                        "Смешивать свой список и стиль", // Mixed
                        "Предложения названий дорог", // Toggle
                        "Road Name Generator", // Title
                        "Текущее название дороги", // CurrentName
                        "Варианты названий", // Suggestions
                        "Применить", // Apply
                        "Применить это название к выбранной дороге.", // ApplyHint
                        "Новые варианты", // Refresh
                        "Неиспользованных названий нет. Добавьте названия в свой список или выберите другой источник в настройках мода.", // NoSuggestions
                        "Выберите дорогу инструментом информации игры. Предложения применяются ко всей именованной дороге, включая соединённые участки.", // SelectRoad
                        "Загруженные свои названия", // CustomList
                        "CustomRoadNames.txt: одно полное название на строку. Выберите источник в раскрывающемся списке выше.", // ListHint
                        "Открыть папку", // OpenFolder
                        "Перезагрузить список", // ReloadList
                        "Не удалось прочитать список. Проверьте файл, кодировку UTF-8 и права доступа. Последний успешно загруженный список сохранён.", // ListError
                        "Дорога переименована.", // Applied
                        "Дорога или название больше недоступны. Варианты обновлены.", // Unavailable
                        "Выбор или настройки изменились. Варианты обновлены.", // Stale
                        "Список не загружен", // NoList
                        "Стиль названий", // NamingStyle
                        "Выберите стиль или свой список. Выбор сохраняется в настройках мода, а варианты обновляются.", // NamingStyleHint
                        "Свой список названий", // CustomListSource
                    };
                    break;
                case "pt-BR":
                    text = new[]
                    {
                        "Nomes personalizados de vias", // CustomNamesGroup
                        "Vias individuais", // SingleRoadGroup
                        "Origem dos nomes", // CustomNamesLabel
                        "Usa o estilo selecionado, apenas sua lista ou uma mistura de 50/50 enquanto houver nomes personalizados disponíveis. No modo apenas personalizado, as vias mantêm seus nomes atuais se a lista estiver vazia ou esgotada.", // CustomNamesDesc
                        "Abrir pasta da lista de nomes", // OpenFolderLabel
                        "Abre ModsData/RoadNameGenerator. Edite CustomRoadNames.txt em UTF-8: um nome completo de via por linha. Linhas vazias, comentários com # e nomes com mais de 128 caracteres são ignorados.", // OpenFolderDesc
                        "Recarregar lista personalizada", // ReloadLabel
                        "Recarrega CustomRoadNames.txt sem reiniciar o jogo. Entradas duplicadas são ignoradas. O recarregamento não renomeia vias existentes.", // ReloadDesc
                        "Mostrar botão de nomes de vias", // ShowButtonLabel
                        "Exibe um botão na barra de ferramentas para uma janela móvel com sugestões para a via selecionada. Clique em uma sugestão para aplicá-la.", // ShowButtonDesc
                        "Estilo selecionado", // Disabled
                        "Somente nomes personalizados", // CustomOnly
                        "Misturar nomes personalizados e estilo", // Mixed
                        "Sugestões de nomes de vias", // Toggle
                        "Road Name Generator", // Title
                        "Nome atual da via", // CurrentName
                        "Sugestões de nomes", // Suggestions
                        "Aplicar", // Apply
                        "Aplica este nome à via selecionada.", // ApplyHint
                        "Novas sugestões", // Refresh
                        "Não há nomes não utilizados disponíveis. Adicione nomes à sua lista ou selecione outra origem nas opções do mod.", // NoSuggestions
                        "Selecione uma via com a ferramenta de informações do jogo. As sugestões se aplicam à via inteira com esse nome, incluindo seus trechos conectados.", // SelectRoad
                        "Nomes personalizados carregados", // CustomList
                        "CustomRoadNames.txt: um nome completo por linha. Selecione a origem no menu suspenso acima.", // ListHint
                        "Abrir pasta", // OpenFolder
                        "Recarregar lista", // ReloadList
                        "Não foi possível ler a lista. Verifique o arquivo, a codificação UTF-8 e as permissões de acesso. A última lista carregada com sucesso será mantida.", // ListError
                        "Via renomeada.", // Applied
                        "A via ou o nome não está mais disponível. As sugestões foram atualizadas.", // Unavailable
                        "A seleção ou as configurações mudaram. As sugestões foram atualizadas.", // Stale
                        "Nenhuma lista carregada", // NoList
                        "Estilo de nomes", // NamingStyle
                        "Escolha um estilo ou sua lista personalizada. A seleção é salva nas opções do mod e as sugestões são atualizadas.", // NamingStyleHint
                        "Lista de nomes personalizados", // CustomListSource
                    };
                    break;
                case "zh-HANS":
                    text = new[]
                    {
                        "自定义道路名称", // CustomNamesGroup
                        "单条道路", // SingleRoadGroup
                        "名称来源", // CustomNamesLabel
                        "使用所选命名风格、仅自定义列表，或在自定义名称可用时按50/50混合。仅自定义模式下，列表为空或用尽时保留道路原名。", // CustomNamesDesc
                        "打开名称列表文件夹", // OpenFolderLabel
                        "打开ModsData/RoadNameGenerator。请以UTF-8编码编辑CustomRoadNames.txt，每行填写一个完整道路名称。空行、#注释和超过128个字符的名称将被忽略。", // OpenFolderDesc
                        "重新加载自定义名称列表", // ReloadLabel
                        "无需重启游戏即可重新加载CustomRoadNames.txt。重复条目将被忽略，重新加载不会更改现有道路名称。", // ReloadDesc
                        "显示道路名称按钮", // ShowButtonLabel
                        "在工具栏显示按钮，用于打开可移动的道路名称建议窗口。点击建议即可应用到所选道路。", // ShowButtonDesc
                        "所选命名风格", // Disabled
                        "仅自定义名称", // CustomOnly
                        "混合自定义名称与命名风格", // Mixed
                        "道路名称建议", // Toggle
                        "Road Name Generator", // Title
                        "当前道路名称", // CurrentName
                        "名称建议", // Suggestions
                        "应用", // Apply
                        "将此名称应用到所选道路。", // ApplyHint
                        "刷新建议", // Refresh
                        "没有未使用的名称。请向自定义列表添加名称，或在模组设置中选择其他名称来源。", // NoSuggestions
                        "请使用游戏的信息工具选择道路。建议将应用到整条同名道路，包括相连路段。", // SelectRoad
                        "已加载的自定义名称", // CustomList
                        "CustomRoadNames.txt：每行一个完整名称。请在上方下拉菜单中选择名称来源。", // ListHint
                        "打开文件夹", // OpenFolder
                        "重新加载列表", // ReloadList
                        "无法读取列表。请检查文件、UTF-8编码和访问权限。保留上次成功加载的列表。", // ListError
                        "道路已重命名。", // Applied
                        "道路或名称已不可用。建议已刷新。", // Unavailable
                        "选择或设置已更改。建议已刷新。", // Stale
                        "未加载列表", // NoList
                        "命名风格", // NamingStyle
                        "在此选择命名风格或自定义列表。选择将保存到模组设置并刷新建议。", // NamingStyleHint
                        "自定义名称列表", // CustomListSource
                    };
                    break;
                case "zh-HANT":
                    text = new[]
                    {
                        "自訂道路名稱", // CustomNamesGroup
                        "個別道路", // SingleRoadGroup
                        "名稱來源", // CustomNamesLabel
                        "使用所選命名風格、僅自訂清單，或在自訂名稱可用時以50/50混合。僅自訂模式下，清單為空或用盡時保留道路原名。", // CustomNamesDesc
                        "開啟名稱清單資料夾", // OpenFolderLabel
                        "開啟ModsData/RoadNameGenerator。請以UTF-8編碼編輯CustomRoadNames.txt，每行填寫一個完整道路名稱。空白行、#註解及超過128個字元的名稱將被忽略。", // OpenFolderDesc
                        "重新載入自訂名稱清單", // ReloadLabel
                        "無需重新啟動遊戲即可重新載入CustomRoadNames.txt。重複項目將被忽略，重新載入不會更改現有道路名稱。", // ReloadDesc
                        "顯示道路名稱按鈕", // ShowButtonLabel
                        "在工具列顯示按鈕，用於開啟可移動的道路名稱建議視窗。點選建議即可套用至所選道路。", // ShowButtonDesc
                        "所選命名風格", // Disabled
                        "僅自訂名稱", // CustomOnly
                        "混合自訂名稱與命名風格", // Mixed
                        "道路名稱建議", // Toggle
                        "Road Name Generator", // Title
                        "目前道路名稱", // CurrentName
                        "名稱建議", // Suggestions
                        "套用", // Apply
                        "將此名稱套用至所選道路。", // ApplyHint
                        "更新建議", // Refresh
                        "沒有未使用的名稱。請在自訂清單新增名稱，或於模組設定中選擇其他名稱來源。", // NoSuggestions
                        "請使用遊戲的資訊工具選取道路。建議將套用至整條同名道路，包括相連路段。", // SelectRoad
                        "已載入的自訂名稱", // CustomList
                        "CustomRoadNames.txt：每行一個完整名稱。請在上方下拉式選單中選擇名稱來源。", // ListHint
                        "開啟資料夾", // OpenFolder
                        "重新載入清單", // ReloadList
                        "無法讀取清單。請檢查檔案、UTF-8編碼及存取權限。保留上次成功載入的清單。", // ListError
                        "已重新命名道路。", // Applied
                        "道路或名稱已無法使用。建議已更新。", // Unavailable
                        "選取項目或設定已變更。建議已更新。", // Stale
                        "未載入清單", // NoList
                        "命名風格", // NamingStyle
                        "在此選擇命名風格或自訂清單。選擇將儲存至模組設定並更新建議。", // NamingStyleHint
                        "自訂名稱清單", // CustomListSource
                    };
                    break;
                case "de":
                    text = new[]
                    {
                        "Eigene Straßennamen", // CustomNamesGroup
                        "Einzelne Straßen", // SingleRoadGroup
                        "Namensquelle", // CustomNamesLabel
                        "Verwendet den gewählten Namensstil, nur die eigene Liste oder eine 50/50-Mischung, solange eigene Namen verfügbar sind. Bei „Nur eigene Namen“ bleiben die bisherigen Namen erhalten, wenn die Liste leer oder aufgebraucht ist.", // CustomNamesDesc
                        "Ordner der Namensliste öffnen", // OpenFolderLabel
                        "Öffnet ModsData/RoadNameGenerator. CustomRoadNames.txt als UTF-8 bearbeiten: ein vollständiger Straßenname pro Zeile. Leerzeilen und #-Kommentare werden ignoriert. Namen mit mehr als 128 Zeichen werden ignoriert.", // OpenFolderDesc
                        "Eigene Namensliste neu laden", // ReloadLabel
                        "Lädt CustomRoadNames.txt ohne Spielneustart neu. Doppelte Einträge werden ignoriert. Vorhandene Straßen werden durch das Neuladen nicht umbenannt.", // ReloadDesc
                        "Button für Straßennamen anzeigen", // ShowButtonLabel
                        "Zeigt einen Toolbar-Button für ein verschiebbares Fenster mit Vorschlägen zur ausgewählten Straße. Ein Klick auf einen Vorschlag übernimmt den Namen.", // ShowButtonDesc
                        "Gewählter Namensstil", // Disabled
                        "Nur eigene Namen", // CustomOnly
                        "Eigene Namen und Namensstil mischen", // Mixed
                        "Namensvorschläge für Straßen", // Toggle
                        "Road Name Generator", // Title
                        "Aktueller Straßenname", // CurrentName
                        "Namensvorschläge", // Suggestions
                        "Übernehmen", // Apply
                        "Diesen Namen für die ausgewählte Straße übernehmen.", // ApplyHint
                        "Neue Vorschläge", // Refresh
                        "Keine ungenutzten Namen verfügbar. Ergänze die eigene Namensliste oder wähle eine andere Namensquelle in den Modoptionen.", // NoSuggestions
                        "Wähle eine Straße mit dem Informationswerkzeug des Spiels aus. Die Vorschläge gelten für die gesamte benannte Straße einschließlich ihrer verbundenen Abschnitte.", // SelectRoad
                        "Geladene eigene Namen", // CustomList
                        "CustomRoadNames.txt: ein vollständiger Name pro Zeile. Die Namensquelle wählst du im Dropdown oben.", // ListHint
                        "Ordner öffnen", // OpenFolder
                        "Liste neu laden", // ReloadList
                        "Die Liste konnte nicht gelesen werden. Datei, UTF-8-Kodierung und Zugriffsrechte prüfen. Die zuletzt erfolgreich geladene Liste bleibt erhalten.", // ListError
                        "Straße umbenannt.", // Applied
                        "Die Straße oder der Name ist nicht mehr verfügbar. Die Vorschläge wurden aktualisiert.", // Unavailable
                        "Auswahl oder Einstellungen geändert. Die Vorschläge wurden aktualisiert.", // Stale
                        "Keine Liste geladen", // NoList
                        "Namensstil", // NamingStyle
                        "Wähle hier einen Namensstil oder deine eigene Liste. Die Auswahl wird in den Modoptionen gespeichert und die Vorschläge werden aktualisiert.", // NamingStyleHint
                        "Eigene Namensliste", // CustomListSource
                    };
                    break;
                case "es":
                    text = new[]
                    {
                        "Nombres de calles personalizados", // CustomNamesGroup
                        "Calles individuales", // SingleRoadGroup
                        "Origen de los nombres", // CustomNamesLabel
                        "Usa el estilo elegido, solo tu lista o una mezcla al 50 % mientras queden nombres personalizados. Con solo nombres personalizados, las calles conservan su nombre si la lista está vacía o agotada.", // CustomNamesDesc
                        "Abrir carpeta de nombres", // OpenFolderLabel
                        "Abre ModsData/RoadNameGenerator. Edita CustomRoadNames.txt en UTF-8: un nombre completo por línea. Se ignoran líneas vacías, comentarios # y nombres de más de 128 caracteres.", // OpenFolderDesc
                        "Recargar lista personalizada", // ReloadLabel
                        "Recarga CustomRoadNames.txt sin reiniciar el juego. Se ignoran duplicados. Recargar no cambia los nombres de las calles existentes.", // ReloadDesc
                        "Mostrar botón de nombres", // ShowButtonLabel
                        "Muestra un botón para una ventana móvil con sugerencias para la calle seleccionada. Haz clic en una sugerencia para aplicarla.", // ShowButtonDesc
                        "Estilo seleccionado", // Disabled
                        "Solo nombres personalizados", // CustomOnly
                        "Mezclar lista y estilo", // Mixed
                        "Sugerencias de nombres", // Toggle
                        "Road Name Generator", // Title
                        "Nombre actual", // CurrentName
                        "Nombres sugeridos", // Suggestions
                        "Aplicar", // Apply
                        "Aplicar este nombre a la calle seleccionada.", // ApplyHint
                        "Nuevas sugerencias", // Refresh
                        "No quedan nombres disponibles. Añade nombres a tu lista o cambia el origen en las opciones del mod.", // NoSuggestions
                        "Selecciona una calle con la herramienta de información del juego. Las sugerencias se aplican a toda la calle y sus tramos conectados.", // SelectRoad
                        "Nombres personalizados cargados", // CustomList
                        "CustomRoadNames.txt: un nombre completo por línea. Elige el origen en el desplegable de arriba.", // ListHint
                        "Abrir carpeta", // OpenFolder
                        "Recargar lista", // ReloadList
                        "No se pudo leer la lista. Revisa el archivo, UTF-8 y los permisos. Se conserva la última lista cargada correctamente.", // ListError
                        "Nombre de calle cambiado.", // Applied
                        "La calle o el nombre ya no está disponible. Se actualizaron las sugerencias.", // Unavailable
                        "La selección o los ajustes cambiaron. Se actualizaron las sugerencias.", // Stale
                        "Ninguna lista cargada", // NoList
                        "Estilo de nombres", // NamingStyle
                        "Elige un estilo o tu lista. La selección se guarda en las opciones del mod y actualiza las sugerencias.", // NamingStyleHint
                        "Lista de nombres personalizados", // CustomListSource
                    };
                    break;
                case "fr":
                    text = new[]
                    {
                        "Noms de rues personnalisés", // CustomNamesGroup
                        "Rues individuelles", // SingleRoadGroup
                        "Source des noms", // CustomNamesLabel
                        "Utilise le style choisi, uniquement votre liste ou un mélange à 50/50 tant que des noms personnalisés restent disponibles. En mode personnalisé uniquement, les noms actuels sont conservés si la liste est vide ou épuisée.", // CustomNamesDesc
                        "Ouvrir le dossier des noms", // OpenFolderLabel
                        "Ouvre ModsData/RoadNameGenerator. Modifiez CustomRoadNames.txt en UTF-8 : un nom complet par ligne. Les lignes vides, commentaires # et noms de plus de 128 caractères sont ignorés.", // OpenFolderDesc
                        "Recharger la liste personnalisée", // ReloadLabel
                        "Recharge CustomRoadNames.txt sans redémarrer le jeu. Les doublons sont ignorés. Le rechargement ne renomme pas les rues existantes.", // ReloadDesc
                        "Afficher le bouton des noms", // ShowButtonLabel
                        "Affiche un bouton pour une fenêtre déplaçable proposant des noms pour la rue sélectionnée. Cliquez sur une proposition pour l’appliquer.", // ShowButtonDesc
                        "Style sélectionné", // Disabled
                        "Noms personnalisés uniquement", // CustomOnly
                        "Mélanger la liste et le style", // Mixed
                        "Propositions de noms de rues", // Toggle
                        "Road Name Generator", // Title
                        "Nom actuel", // CurrentName
                        "Noms proposés", // Suggestions
                        "Appliquer", // Apply
                        "Appliquer ce nom à la rue sélectionnée.", // ApplyHint
                        "Nouvelles propositions", // Refresh
                        "Aucun nom inutilisé disponible. Ajoutez des noms à votre liste ou changez la source dans les options du mod.", // NoSuggestions
                        "Sélectionnez une rue avec l’outil d’information du jeu. Les propositions concernent toute la rue nommée et ses tronçons reliés.", // SelectRoad
                        "Noms personnalisés chargés", // CustomList
                        "CustomRoadNames.txt : un nom complet par ligne. Choisissez la source dans la liste déroulante ci-dessus.", // ListHint
                        "Ouvrir le dossier", // OpenFolder
                        "Recharger la liste", // ReloadList
                        "Impossible de lire la liste. Vérifiez le fichier, UTF-8 et les permissions. La dernière liste chargée avec succès est conservée.", // ListError
                        "Rue renommée.", // Applied
                        "La rue ou le nom n’est plus disponible. Les propositions ont été actualisées.", // Unavailable
                        "La sélection ou les paramètres ont changé. Les propositions ont été actualisées.", // Stale
                        "Aucune liste chargée", // NoList
                        "Style de noms", // NamingStyle
                        "Choisissez un style ou votre liste. Le choix est enregistré dans les options du mod et les propositions sont actualisées.", // NamingStyleHint
                        "Liste de noms personnalisés", // CustomListSource
                    };
                    break;
                case "it":
                    text = new[]
                    {
                        "Nomi stradali personalizzati", // CustomNamesGroup
                        "Singole strade", // SingleRoadGroup
                        "Origine dei nomi", // CustomNamesLabel
                        "Usa lo stile selezionato, solo il tuo elenco o una combinazione al 50 % finché sono disponibili nomi personalizzati. Con solo nomi personalizzati, le strade mantengono il nome attuale se l’elenco è vuoto o esaurito.", // CustomNamesDesc
                        "Apri cartella dei nomi", // OpenFolderLabel
                        "Apre ModsData/RoadNameGenerator. Modifica CustomRoadNames.txt in UTF-8: un nome completo per riga. Righe vuote, commenti # e nomi oltre 128 caratteri vengono ignorati.", // OpenFolderDesc
                        "Ricarica elenco personalizzato", // ReloadLabel
                        "Ricarica CustomRoadNames.txt senza riavviare il gioco. I duplicati vengono ignorati. Ricaricare non rinomina le strade esistenti.", // ReloadDesc
                        "Mostra pulsante dei nomi", // ShowButtonLabel
                        "Mostra un pulsante per una finestra spostabile con suggerimenti per la strada selezionata. Fai clic su un suggerimento per applicarlo.", // ShowButtonDesc
                        "Stile selezionato", // Disabled
                        "Solo nomi personalizzati", // CustomOnly
                        "Combina elenco e stile", // Mixed
                        "Suggerimenti per i nomi", // Toggle
                        "Road Name Generator", // Title
                        "Nome attuale", // CurrentName
                        "Nomi suggeriti", // Suggestions
                        "Applica", // Apply
                        "Applica questo nome alla strada selezionata.", // ApplyHint
                        "Nuovi suggerimenti", // Refresh
                        "Nessun nome inutilizzato disponibile. Aggiungi nomi all’elenco o cambia l’origine nelle opzioni del mod.", // NoSuggestions
                        "Seleziona una strada con lo strumento informazioni del gioco. I suggerimenti riguardano tutta la strada e i suoi tratti collegati.", // SelectRoad
                        "Nomi personalizzati caricati", // CustomList
                        "CustomRoadNames.txt: un nome completo per riga. Scegli l’origine nel menu a discesa in alto.", // ListHint
                        "Apri cartella", // OpenFolder
                        "Ricarica elenco", // ReloadList
                        "Impossibile leggere l’elenco. Controlla file, UTF-8 e permessi. Viene mantenuto l’ultimo elenco caricato correttamente.", // ListError
                        "Strada rinominata.", // Applied
                        "La strada o il nome non è più disponibile. I suggerimenti sono stati aggiornati.", // Unavailable
                        "La selezione o le impostazioni sono cambiate. I suggerimenti sono stati aggiornati.", // Stale
                        "Nessun elenco caricato", // NoList
                        "Stile dei nomi", // NamingStyle
                        "Scegli uno stile o il tuo elenco. La scelta viene salvata nelle opzioni del mod e aggiorna i suggerimenti.", // NamingStyleHint
                        "Elenco di nomi personalizzati", // CustomListSource
                    };
                    break;
                case "pl":
                    text = new[]
                    {
                        "Własne nazwy ulic", // CustomNamesGroup
                        "Pojedyncze ulice", // SingleRoadGroup
                        "Źródło nazw", // CustomNamesLabel
                        "Używa wybranego stylu, tylko własnej listy lub mieszanki 50/50, dopóki dostępne są własne nazwy. W trybie własnych nazw ulice zachowują obecną nazwę, gdy lista jest pusta lub wyczerpana.", // CustomNamesDesc
                        "Otwórz folder nazw", // OpenFolderLabel
                        "Otwiera ModsData/RoadNameGenerator. Edytuj CustomRoadNames.txt w UTF-8: jedna pełna nazwa na wiersz. Puste wiersze, komentarze # i nazwy dłuższe niż 128 znaków są pomijane.", // OpenFolderDesc
                        "Wczytaj ponownie własną listę", // ReloadLabel
                        "Wczytuje CustomRoadNames.txt bez ponownego uruchamiania gry. Duplikaty są pomijane. Ponowne wczytanie nie zmienia nazw istniejących ulic.", // ReloadDesc
                        "Pokaż przycisk nazw ulic", // ShowButtonLabel
                        "Pokazuje przycisk otwierający przesuwalne okno z propozycjami dla wybranej ulicy. Kliknij propozycję, aby ją zastosować.", // ShowButtonDesc
                        "Wybrany styl", // Disabled
                        "Tylko własne nazwy", // CustomOnly
                        "Połącz listę i styl", // Mixed
                        "Propozycje nazw ulic", // Toggle
                        "Road Name Generator", // Title
                        "Obecna nazwa", // CurrentName
                        "Proponowane nazwy", // Suggestions
                        "Zastosuj", // Apply
                        "Zastosuj tę nazwę do wybranej ulicy.", // ApplyHint
                        "Nowe propozycje", // Refresh
                        "Brak niewykorzystanych nazw. Dodaj nazwy do listy lub zmień źródło w opcjach moda.", // NoSuggestions
                        "Wybierz ulicę narzędziem informacji w grze. Propozycje dotyczą całej nazwanej ulicy wraz z połączonymi odcinkami.", // SelectRoad
                        "Wczytane własne nazwy", // CustomList
                        "CustomRoadNames.txt: jedna pełna nazwa na wiersz. Wybierz źródło z listy rozwijanej powyżej.", // ListHint
                        "Otwórz folder", // OpenFolder
                        "Wczytaj listę", // ReloadList
                        "Nie udało się odczytać listy. Sprawdź plik, UTF-8 i uprawnienia. Ostatnia poprawnie wczytana lista zostaje zachowana.", // ListError
                        "Zmieniono nazwę ulicy.", // Applied
                        "Ulica lub nazwa nie jest już dostępna. Propozycje zostały odświeżone.", // Unavailable
                        "Wybór lub ustawienia uległy zmianie. Propozycje zostały odświeżone.", // Stale
                        "Nie wczytano listy", // NoList
                        "Styl nazw", // NamingStyle
                        "Wybierz styl lub własną listę. Wybór jest zapisywany w opcjach moda, a propozycje są odświeżane.", // NamingStyleHint
                        "Własna lista nazw", // CustomListSource
                    };
                    break;
            }
            entries[setting.GetOptionGroupLocaleID(Setting.kCustomNamesGroup)] = text[0];
            entries[setting.GetOptionGroupLocaleID(Setting.kSingleRoadGroup)] = text[1];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.CustomNames))] = text[2];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.CustomNames))] = text[3];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.OpenCustomNamesFolder))] = text[4];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.OpenCustomNamesFolder))] = text[5];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.ReloadCustomNames))] = text[6];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.ReloadCustomNames))] = text[7];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.ShowRoadSuggestionsButton))] = text[8];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.ShowRoadSuggestionsButton))] = text[9];
            entries[setting.GetEnumValueLocaleID(CustomNameMode.Disabled)] = text[10];
            entries[setting.GetEnumValueLocaleID(CustomNameMode.CustomOnly)] = text[11];
            entries[setting.GetEnumValueLocaleID(CustomNameMode.Mixed)] = text[12];
            string[] keys =
            {
                "RoadNameGenerator.UI.Toggle",
                "RoadNameGenerator.UI.Title",
                "RoadNameGenerator.UI.CurrentName",
                "RoadNameGenerator.UI.Suggestions",
                "RoadNameGenerator.UI.Apply",
                "RoadNameGenerator.UI.ApplyHint",
                "RoadNameGenerator.UI.Refresh",
                "RoadNameGenerator.UI.NoSuggestions",
                "RoadNameGenerator.UI.SelectRoad",
                "RoadNameGenerator.UI.CustomList",
                "RoadNameGenerator.UI.ListHint",
                "RoadNameGenerator.UI.OpenFolder",
                "RoadNameGenerator.UI.ReloadList",
                "RoadNameGenerator.UI.ListError",
                "RoadNameGenerator.UI.Applied",
                "RoadNameGenerator.UI.Unavailable",
                "RoadNameGenerator.UI.Stale",
                "RoadNameGenerator.UI.NoList",
                "RoadNameGenerator.UI.NamingStyle",
                "RoadNameGenerator.UI.NamingStyleHint",
                "RoadNameGenerator.UI.CustomSource",
            };
            for (int i = 0; i < keys.Length; i++)
                entries[keys[i]] = text[i + 13];
            entries["RoadNameGenerator.UI.MixedSource"] = text[12];
            string[] exclusions = language switch
            {
                "de" => new[]
                {
                    "Geladene Ausschlussregeln",
                    "Keine Ausschlussliste aktiv",
                    "ExcludedRoadNames.txt: ein Name oder Muster pro Zeile. * steht für beliebigen Text, z. B. Autoroute *. Groß-/Kleinschreibung wird ignoriert.",
                    "Ausschlüsse laden",
                    "Entfernen",
                    "Deaktiviert die Ausschlussliste. Die Datei bleibt erhalten und kann erneut geladen werden.",
                    "Kein erlaubter ungenutzter Name gefunden. Ausschlussregeln prüfen, eigene Namen ergänzen oder eine andere Namensquelle wählen.",
                    "Ausschlussliste verwenden",
                    "Wendet ExcludedRoadNames.txt auf alle Namensstile und eigene Namen an. Bestehende Straßen ändern sich erst beim bewussten erneuten Benennen.",
                    "Ausschlussliste neu laden",
                    "Lädt und aktiviert ExcludedRoadNames.txt aus dem Namenslistenordner (UTF-8). Ein vollständiger Name oder *-Muster pro Zeile; Leerzeilen und #-Kommentare werden ignoriert. Das Neuladen benennt keine bestehenden Straßen um.",
                },
                "es" => new[]
                {
                    "Reglas de exclusión cargadas",
                    "Ninguna lista de exclusión activa",
                    "ExcludedRoadNames.txt: un nombre o patrón por línea. * representa cualquier texto, p. ej. Autoroute *. No distingue mayúsculas de minúsculas.",
                    "Cargar exclusiones",
                    "Quitar",
                    "Desactiva las exclusiones. El archivo se conserva y puede cargarse de nuevo.",
                    "No se encontró ningún nombre permitido sin usar. Revisa las exclusiones, añade nombres o cambia el origen.",
                    "Usar lista de exclusión",
                    "Aplica ExcludedRoadNames.txt a todos los estilos y nombres personalizados. Las calles existentes solo cambian al renombrarlas expresamente.",
                    "Recargar exclusiones",
                    "Carga y activa ExcludedRoadNames.txt desde la carpeta de nombres (UTF-8). Un nombre completo o patrón con * por línea; ignora líneas vacías y comentarios #. No renombra calles existentes.",
                },
                "fr" => new[]
                {
                    "Règles d’exclusion chargées",
                    "Aucune liste d’exclusion active",
                    "ExcludedRoadNames.txt : un nom ou motif par ligne. * représente tout texte, p. ex. Autoroute *. La casse est ignorée.",
                    "Charger exclusions",
                    "Retirer",
                    "Désactive les exclusions. Le fichier est conservé et peut être rechargé.",
                    "Aucun nom autorisé inutilisé trouvé. Vérifiez les exclusions, ajoutez des noms ou changez la source.",
                    "Utiliser la liste d’exclusion",
                    "Applique ExcludedRoadNames.txt à tous les styles et noms personnalisés. Les rues existantes ne changent que lors d’un renommage explicite.",
                    "Recharger les exclusions",
                    "Charge et active ExcludedRoadNames.txt depuis le dossier des noms (UTF-8). Un nom complet ou motif avec * par ligne ; ignore les lignes vides et commentaires #. Ne renomme pas les rues existantes.",
                },
                "it" => new[]
                {
                    "Regole di esclusione caricate",
                    "Nessun elenco di esclusione attivo",
                    "ExcludedRoadNames.txt: un nome o modello per riga. * indica qualsiasi testo, ad es. Autoroute *. Ignora maiuscole e minuscole.",
                    "Carica esclusioni",
                    "Rimuovi",
                    "Disattiva le esclusioni. Il file viene conservato e può essere ricaricato.",
                    "Nessun nome consentito inutilizzato trovato. Controlla le esclusioni, aggiungi nomi o cambia origine.",
                    "Usa elenco di esclusione",
                    "Applica ExcludedRoadNames.txt a tutti gli stili e nomi personalizzati. Le strade esistenti cambiano solo quando rinominate esplicitamente.",
                    "Ricarica esclusioni",
                    "Carica e attiva ExcludedRoadNames.txt dalla cartella dei nomi (UTF-8). Un nome completo o modello con * per riga; ignora righe vuote e commenti #. Non rinomina strade esistenti.",
                },
                "pl" => new[]
                {
                    "Wczytane reguły wykluczeń",
                    "Brak aktywnej listy wykluczeń",
                    "ExcludedRoadNames.txt: jedna nazwa lub wzorzec w wierszu. * oznacza dowolny tekst, np. Autoroute *. Wielkość liter jest ignorowana.",
                    "Wczytaj wykluczenia",
                    "Usuń",
                    "Wyłącza wykluczenia. Plik zostaje zachowany i można go wczytać ponownie.",
                    "Nie znaleziono dozwolonej niewykorzystanej nazwy. Sprawdź wykluczenia, dodaj nazwy lub zmień źródło.",
                    "Używaj listy wykluczeń",
                    "Stosuje ExcludedRoadNames.txt do wszystkich stylów i własnych nazw. Istniejące ulice zmieniają się tylko po jawnym ponownym nazwaniu.",
                    "Wczytaj ponownie wykluczenia",
                    "Wczytuje i włącza ExcludedRoadNames.txt z folderu nazw (UTF-8). Jedna pełna nazwa lub wzorzec z * na wiersz; pomija puste wiersze i komentarze #. Nie zmienia nazw istniejących ulic.",
                },
                "ja" => new[]
                {
                    "読み込んだ除外ルール",
                    "有効な除外リストなし",
                    "ExcludedRoadNames.txt：1行に名前またはパターンを1つ入力します。*は任意の文字列に一致します（例：Autoroute *）。大文字と小文字は区別しません。",
                    "除外リストを読み込み",
                    "解除",
                    "除外リストを無効にします。ファイルは保持され、再読み込みできます。",
                    "使用可能な未使用の名前がありません。除外ルールを確認するか、カスタム名を追加するか、別の取得元を選択してください。",
                    "名前の除外リストを使用",
                    "ExcludedRoadNames.txtをすべての命名スタイルとカスタム名に適用します。既存の道路名は明示的に改名した場合のみ変更されます。",
                    "除外リストを再読み込み",
                    "名前リストのフォルダーからUTF-8のExcludedRoadNames.txtを読み込み、有効にします。1行に完全な名前または*を使ったパターンを1つ入力してください。空行と#コメントは無視されます。既存の道路名は変更しません。",
                },
                "ko" => new[]
                {
                    "불러온 제외 규칙",
                    "활성화된 제외 목록 없음",
                    "ExcludedRoadNames.txt: 한 줄에 이름이나 패턴 하나를 입력하세요. *는 모든 문자열과 일치합니다(예: Autoroute *). 대소문자를 구분하지 않습니다.",
                    "제외 목록 불러오기",
                    "해제",
                    "제외 목록을 비활성화합니다. 파일은 유지되며 다시 불러올 수 있습니다.",
                    "허용된 미사용 이름이 없습니다. 제외 규칙을 확인하거나 사용자 이름을 추가하거나 다른 이름 출처를 선택하세요.",
                    "이름 제외 목록 사용",
                    "ExcludedRoadNames.txt를 모든 이름 스타일과 사용자 이름에 적용합니다. 기존 도로는 명시적으로 이름을 바꿀 때만 변경됩니다.",
                    "제외 목록 다시 불러오기",
                    "이름 목록 폴더에서 UTF-8 형식의 ExcludedRoadNames.txt를 불러와 활성화합니다. 한 줄에 완전한 이름이나 * 패턴 하나를 입력하세요. 빈 줄과 # 주석은 무시됩니다. 기존 도로 이름은 바뀌지 않습니다.",
                },
                "ru" => new[]
                {
                    "Загруженные правила исключения",
                    "Нет активного списка исключений",
                    "ExcludedRoadNames.txt: одно название или шаблон на строку. * означает любой текст, например Autoroute *. Регистр букв не учитывается.",
                    "Загрузить исключения",
                    "Отключить",
                    "Отключает список исключений. Файл сохраняется, его можно загрузить снова.",
                    "Нет разрешённых неиспользованных названий. Проверьте исключения, добавьте свои названия или выберите другой источник.",
                    "Использовать исключения названий",
                    "Применяет ExcludedRoadNames.txt ко всем стилям и своим названиям. Существующие дороги меняются только при явном переименовании.",
                    "Перезагрузить исключения",
                    "Загружает и включает ExcludedRoadNames.txt из папки списков названий в UTF-8. Одно полное название или шаблон с * на строку; пустые строки и комментарии # игнорируются. Перезагрузка не переименовывает существующие дороги.",
                },
                "pt-BR" => new[]
                {
                    "Regras de exclusão carregadas",
                    "Nenhuma lista de exclusões ativa",
                    "ExcludedRoadNames.txt: um nome ou padrão por linha. * corresponde a qualquer texto, por exemplo Autoroute *. A comparação ignora maiúsculas e minúsculas.",
                    "Carregar exclusões",
                    "Desativar",
                    "Desativa a lista de exclusões. O arquivo é mantido e pode ser carregado novamente.",
                    "Nenhum nome permitido e não utilizado foi encontrado. Verifique as exclusões, adicione nomes personalizados ou escolha outra origem.",
                    "Usar lista de exclusões de nomes",
                    "Aplica ExcludedRoadNames.txt a todos os estilos e nomes personalizados. As vias existentes só mudam quando são renomeadas explicitamente.",
                    "Recarregar lista de exclusões",
                    "Carrega e ativa ExcludedRoadNames.txt da pasta de listas de nomes em UTF-8. Um nome completo ou padrão com * por linha; linhas vazias e comentários com # são ignorados. O recarregamento não renomeia vias existentes.",
                },
                "zh-HANS" => new[]
                {
                    "已加载的排除规则",
                    "没有启用的排除列表",
                    "ExcludedRoadNames.txt：每行一个名称或模式。*匹配任意文本，例如Autoroute *。匹配时不区分大小写。",
                    "加载排除列表",
                    "停用",
                    "停用排除列表。文件会保留，可再次加载。",
                    "未找到允许使用的未用名称。请检查排除规则、添加自定义名称或选择其他名称来源。",
                    "使用名称排除列表",
                    "将ExcludedRoadNames.txt应用于所有命名风格和自定义名称。现有道路仅在明确执行重命名时更改。",
                    "重新加载排除列表",
                    "从名称列表文件夹加载并启用UTF-8格式的ExcludedRoadNames.txt。每行一个完整名称或含*的模式；空行和#注释将被忽略。重新加载不会重命名现有道路。",
                },
                "zh-HANT" => new[]
                {
                    "已載入的排除規則",
                    "沒有啟用的排除清單",
                    "ExcludedRoadNames.txt：每行一個名稱或模式。*符合任意文字，例如Autoroute *。比對時不區分大小寫。",
                    "載入排除清單",
                    "停用",
                    "停用排除清單。檔案會保留，可再次載入。",
                    "找不到允許使用的未用名稱。請檢查排除規則、新增自訂名稱或選擇其他名稱來源。",
                    "使用名稱排除清單",
                    "將ExcludedRoadNames.txt套用至所有命名風格及自訂名稱。現有道路僅在明確執行重新命名時變更。",
                    "重新載入排除清單",
                    "從名稱清單資料夾載入並啟用UTF-8格式的ExcludedRoadNames.txt。每行一個完整名稱或含*的模式；空白行及#註解將被忽略。重新載入不會重新命名現有道路。",
                },
                _ => new[]
                {
                    "Loaded exclusion rules",
                    "No exclusion list active",
                    "ExcludedRoadNames.txt: one name or pattern per line. * matches any text, e.g. Autoroute *. Matching ignores letter case.",
                    "Load exclusions",
                    "Remove",
                    "Disables the exclusion list. The file is kept and can be loaded again.",
                    "No allowed unused name found. Check the exclusion rules, add custom names or choose another name source.",
                    "Use name exclusion list",
                    "Applies ExcludedRoadNames.txt to all naming styles and custom names. Existing roads change only when explicitly renamed.",
                    "Reload exclusion list",
                    "Loads and enables ExcludedRoadNames.txt from the name list folder (UTF-8). One complete name or * pattern per line; empty lines and # comments are ignored. Reloading does not rename existing roads.",
                },
            };
            entries["RoadNameGenerator.UI.ExclusionList"] = exclusions[0];
            entries["RoadNameGenerator.UI.NoExclusions"] = exclusions[1];
            entries["RoadNameGenerator.UI.ExclusionHint"] = exclusions[2];
            entries["RoadNameGenerator.UI.ReloadExclusions"] = exclusions[3];
            entries["RoadNameGenerator.UI.RemoveExclusions"] = exclusions[4];
            entries["RoadNameGenerator.UI.RemoveExclusionsHint"] = exclusions[5];
            entries["RoadNameGenerator.UI.ExclusionsUnavailable"] = exclusions[6];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.UseNameExclusions))] = exclusions[7];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.UseNameExclusions))] = exclusions[8];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.ReloadExcludedNames))] = exclusions[9];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.ReloadExcludedNames))] = exclusions[10];

            string[] rampNumbering = language switch
            {
                "de" => new[] { "Rampen nummerieren", "Fügt Rampennamen eine laufende Nummer hinzu, z. B. A35 Rampe 1. Ausgeschaltet: A35 Rampe. Die Autobahnnummer bleibt erhalten. Automatisch benannte Rampen werden bei aktiver automatischer Benennung aktualisiert; manuelle Namen bleiben geschützt." },
                "fr" => new[] { "Numéroter les bretelles", "Ajoute un numéro aux noms des bretelles, par exemple A35 Bretelle 1. Sans cette option : A35 Bretelle. Le numéro de l’autoroute est conservé. Les noms automatiques sont actualisés si le nommage automatique est actif ; les noms manuels restent protégés." },
                "it" => new[] { "Numera le rampe", "Aggiunge un numero ai nomi delle rampe, ad esempio A35 Rampa 1. Se disattivato: A35 Rampa. Il numero dell’autostrada resta invariato. I nomi automatici vengono aggiornati se la denominazione automatica è attiva; i nomi manuali restano protetti." },
                "es" => new[] { "Numerar las rampas", "Añade un número a los nombres de las rampas, por ejemplo A35 Enlace 1. Desactivado: A35 Enlace. Se conserva el número de la autopista. Los nombres automáticos se actualizan si la asignación automática está activa; los nombres manuales permanecen protegidos." },
                "pl" => new[] { "Numeruj łącznice", "Dodaje numer do nazw łącznic. Po wyłączeniu pozostaje nazwa autostrady i określenie łącznicy, bez kolejnego numeru. Numer autostrady pozostaje bez zmian. Automatyczne nazwy są aktualizowane, gdy automatyczne nadawanie nazw jest włączone; ręczne nazwy pozostają chronione." },
                "ja" => new[] { "ランプに連番を付ける", "ランプ名に連番を追加します（例：A35 Ramp 1）。無効時はA35 Rampとなり、高速道路の番号は残ります。自動命名が有効な間は自動で付けたランプ名が更新されます。手動の名前は保護されます。" },
                "ko" => new[] { "진출입로에 번호 붙이기", "진출입로 이름에 일련번호를 추가합니다(예: A35 Ramp 1). 끄면 A35 Ramp가 되며 고속도로 번호는 유지됩니다. 자동 이름 지정이 켜져 있으면 자동으로 지정한 진출입로 이름을 갱신합니다. 수동 이름은 보호됩니다." },
                "ru" => new[] { "Нумеровать съезды", "Добавляет порядковый номер к названиям съездов, например A35 Ramp 1. При отключении: A35 Ramp. Номер автомагистрали сохраняется. Автоматические названия съездов обновляются, пока включено автоматическое именование; ручные названия остаются защищёнными." },
                "pt-BR" => new[] { "Numerar alças de acesso", "Adiciona um número sequencial aos nomes das alças, por exemplo A35 Ramp 1. Quando desativado: A35 Ramp. O número da rodovia é mantido. Os nomes automáticos das alças são atualizados enquanto a nomeação automática está ativada; os nomes manuais continuam protegidos." },
                "zh-HANS" => new[] { "为匝道编号", "为匝道名称添加序号，例如A35 Ramp 1。关闭时为A35 Ramp，高速公路编号仍保留。启用自动命名时会更新自动命名的匝道，手动名称仍受保护。" },
                "zh-HANT" => new[] { "為匝道編號", "為匝道名稱加入序號，例如A35 Ramp 1。關閉時為A35 Ramp，高速公路編號仍保留。啟用自動命名時會更新自動命名的匝道，手動名稱仍受保護。" },
                _ => new[] { "Number ramps", "Adds a sequential number to ramp names, for example A35 Ramp 1. When disabled: A35 Ramp. The motorway number is retained. Automatically named ramps are updated while automatic naming is enabled; manual names remain protected." },
            };
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.NumberRamps))] = rampNumbering[0];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.NumberRamps))] = rampNumbering[1];
            entries["RoadNameGenerator.UI.NumberRamps"] = rampNumbering[0];

            string[] protection = language switch
            {
                "de" => new[] { "Einzeln benannte Straßen überschreiben", "Erlaubt der Bestandsprüfung, einzeln eingegebene oder über Namensvorschläge gewählte Namen zu ersetzen. Standardmäßig bleiben sie geschützt, auch bei „Alle Straßen“. Automatisch durch diese Version vergebene Namen können weiterhin geändert werden. Namen aus älteren Versionen ohne Herkunftskennzeichnung gelten als geschützt. Der gewählte Prüfmodus gilt weiterhin; „Nur vom Spiel generierte Namen“ überspringt alle benutzerdefinierten Namen." },
                "fr" => new[] { "Remplacer les noms attribués individuellement", "Autorise la vérification à remplacer les noms saisis manuellement ou choisis parmi les suggestions. Par défaut, ils restent protégés, même en mode Toutes les voies. Les noms attribués automatiquement par cette version restent modifiables. Les anciens noms personnalisés sans origine connue sont protégés. Le mode sélectionné reste applicable ; le mode Noms du jeu uniquement ignore tous les noms personnalisés." },
                "it" => new[] { "Sovrascrivi i nomi assegnati singolarmente", "Consente alla verifica di sostituire i nomi inseriti manualmente o scelti dai suggerimenti. Per impostazione predefinita restano protetti anche in modalità Tutte le strade. I nomi assegnati automaticamente da questa versione restano modificabili. I vecchi nomi personalizzati di origine sconosciuta sono protetti. La modalità selezionata resta valida; Solo nomi del gioco ignora tutti i nomi personalizzati." },
                "es" => new[] { "Sobrescribir nombres asignados individualmente", "Permite que la revisión sustituya nombres escritos manualmente o elegidos entre las sugerencias. Por defecto quedan protegidos incluso en el modo Todas las vías. Los nombres asignados automáticamente por esta versión siguen siendo modificables. Los nombres personalizados antiguos sin origen conocido están protegidos. El modo seleccionado sigue aplicándose; Solo nombres del juego omite todos los nombres personalizados." },
                "pl" => new[] { "Nadpisuj nazwy nadane pojedynczym drogom", "Pozwala kontroli zastępować nazwy wpisane ręcznie lub wybrane z propozycji. Domyślnie pozostają chronione także w trybie Wszystkie drogi. Nazwy nadane automatycznie przez tę wersję nadal można zmieniać. Starsze własne nazwy o nieznanym pochodzeniu są chronione. Wybrany tryb nadal obowiązuje; Tylko nazwy z gry pomija wszystkie własne nazwy." },
                "ja" => new[] { "個別に付けた名前を上書き", "既存の道路の確認で、手入力または候補から選んだ名前を置き換えられるようにします。既定では「すべての道路」でも保護されます。このバージョンで自動命名した道路は変更できます。由来を記録していない旧バージョンのカスタム名は保護されます。選択した確認モードも適用され、「ゲームが生成した名前のみ」ではすべてのカスタム名を除外します。" },
                "ko" => new[] { "개별 지정 이름 덮어쓰기", "기존 도로 검사 시 직접 입력하거나 제안에서 선택한 이름을 바꿀 수 있습니다. 기본적으로 모든 도로 모드에서도 해당 이름은 보호됩니다. 이 버전에서 자동 지정한 이름은 계속 변경할 수 있습니다. 출처 기록이 없는 이전 사용자 이름은 보호됩니다. 선택한 검사 모드도 적용되며, 게임에서 생성한 이름만 모드에서는 모든 사용자 이름을 건너뜁니다." },
                "ru" => new[] { "Заменять индивидуальные названия", "Разрешает проверке заменять названия, введённые вручную или выбранные из предложений. По умолчанию они защищены даже в режиме всех дорог. Названия, автоматически присвоенные этой версией, можно изменять. Старые пользовательские названия без сведений об источнике защищены. Выбранный режим проверки также действует: режим только игровых названий пропускает все пользовательские названия." },
                "pt-BR" => new[] { "Substituir nomes atribuídos individualmente", "Permite que a verificação substitua nomes digitados manualmente ou escolhidos nas sugestões. Por padrão, eles ficam protegidos mesmo no modo Todas as vias. Nomes atribuídos automaticamente por esta versão ainda podem ser alterados. Nomes personalizados antigos sem registro de origem ficam protegidos. O modo de verificação selecionado continua valendo; Somente nomes gerados pelo jogo ignora todos os nomes personalizados." },
                "zh-HANS" => new[] { "覆盖单独指定的名称", "允许现有道路检查替换手动输入或从建议中选择的名称。默认情况下，即使在所有道路模式下也会保护这些名称。此版本自动分配的名称仍可更改。没有来源记录的旧自定义名称会受到保护。所选检查模式仍然生效；仅游戏生成模式会跳过所有自定义名称。" },
                "zh-HANT" => new[] { "覆寫個別指定的名稱", "允許現有道路檢查取代手動輸入或從建議中選擇的名稱。預設情況下，即使在所有道路模式中也會保護這些名稱。此版本自動指定的名稱仍可更改。沒有來源記錄的舊自訂名稱會受到保護。所選檢查模式仍然適用；僅遊戲產生模式會略過所有自訂名稱。" },
                _ => new[] { "Overwrite individually named roads", "Allows the existing-road scan to replace names entered manually or selected from suggestions. By default they remain protected, even in All roads mode. Names automatically assigned by this version can still be changed. Older custom names without provenance are protected. The selected scan mode still applies; Game-generated only skips all custom names." },
            };
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.OverwriteIndividuallyNamedRoads))] = protection[0];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.OverwriteIndividuallyNamedRoads))] = protection[1];
            // Compact in-game panel and its separate options window.
            string[] compactKeys = { "SettingsTitle", "RenameAll", "CheckExisting", "ConfirmScan", "Confirm", "Cancel", "AutomaticNamingSection", "AutomaticNaming", "ExistingRoadsSection", "ScanMode", "ScanGameOnly", "ScanNonMatching", "ScanAll", "OverwriteNames", "ScanExplanation", "CustomListsSection", "DetailedLogging", "ScanQueued" };
            string[] compactText = language switch
            {
                "de" => new[] { "Einstellungen", "Alle umbenennen", "Bestehende prüfen", "Diesen Scan wirklich starten? Modus:", "Jetzt ausführen", "Abbrechen", "Automatische Benennung", "Neue Straßen automatisch benennen", "Bestehende Straßen", "Prüfmodus", "Nur Spielnamen", "Nicht passende Namen", "Alle Straßen", "Individuelle Namen überschreiben", "Manuell vergebene Namen bleiben geschützt, sofern das Überschreiben ausgeschaltet ist.", "Namenslisten", "Detailliertes Logging", "Prüfung bestehender Straßen angefordert." },
                "fr" => new[] { "Paramètres", "Renommer toutes les routes", "Vérifier les routes", "Lancer l’analyse en mode :", "Lancer", "Annuler", "Nommage automatique", "Nommer automatiquement les nouvelles routes", "Routes existantes", "Mode d’analyse", "Noms générés par le jeu", "Noms hors du style choisi", "Toutes les routes", "Écraser les noms personnalisés", "Les noms attribués manuellement sont protégés sauf si leur remplacement est activé.", "Listes de noms", "Journal détaillé", "Analyse des routes demandée." },
                "es" => new[] { "Ajustes", "Renombrar todas las vías", "Revisar vías existentes", "¿Iniciar la revisión en modo:", "Iniciar", "Cancelar", "Nombres automáticos", "Nombrar automáticamente vías nuevas", "Vías existentes", "Modo de revisión", "Solo nombres del juego", "Nombres fuera del estilo", "Todas las vías", "Sobrescribir nombres individuales", "Los nombres asignados manualmente están protegidos salvo que se permita sobrescribirlos.", "Listas de nombres", "Registro detallado", "Revisión de vías solicitada." },
                "it" => new[] { "Impostazioni", "Rinomina tutte le strade", "Controlla strade esistenti", "Avviare il controllo in modalità:", "Avvia", "Annulla", "Denominazione automatica", "Assegna nomi alle nuove strade", "Strade esistenti", "Modalità di controllo", "Solo nomi del gioco", "Nomi fuori dallo stile", "Tutte le strade", "Sovrascrivi nomi personalizzati", "I nomi assegnati manualmente sono protetti se la sovrascrittura è disattivata.", "Elenchi nomi", "Registro dettagliato", "Controllo delle strade richiesto." },
                "pl" => new[] { "Ustawienia", "Zmień nazwy wszystkich dróg", "Sprawdź istniejące drogi", "Uruchomić skanowanie w trybie:", "Uruchom", "Anuluj", "Automatyczne nazwy", "Automatycznie nazywaj nowe drogi", "Istniejące drogi", "Tryb skanowania", "Tylko nazwy z gry", "Nazwy niezgodne ze stylem", "Wszystkie drogi", "Nadpisuj nazwy własne", "Nazwy nadane ręcznie są chronione, chyba że włączono nadpisywanie.", "Listy nazw", "Szczegółowe logowanie", "Zlecono sprawdzenie istniejących dróg." },
                "ja" => new[] { "設定", "すべての道路名を変更", "既存の道路を確認", "次のモードで道路の確認を開始しますか：", "確認を開始", "キャンセル", "自動命名", "新しい道路に自動で名前を付ける", "既存の道路", "確認モード", "ゲームが生成した名前のみ", "選択したスタイル以外の名前", "すべての道路", "個別に付けた名前を上書き", "上書きを有効にしない限り、プレイヤーが付けた名前は保護されます。", "名前リスト", "詳細ログ", "既存の道路の確認を要求しました。" },
                "ko" => new[] { "설정", "모든 도로 이름 변경", "기존 도로 검사", "다음 모드로 도로 검사를 시작할까요:", "검사 시작", "취소", "자동 이름 지정", "새 도로에 자동으로 이름 지정", "기존 도로", "검사 모드", "게임에서 생성한 이름만", "선택한 스타일에 없는 이름", "모든 도로", "개별 지정 이름 덮어쓰기", "덮어쓰기를 켜지 않으면 플레이어가 지정한 이름은 보호됩니다.", "이름 목록", "상세 로그", "기존 도로 검사를 요청했습니다." },
                "ru" => new[] { "Настройки", "Переименовать все дороги", "Проверить существующие дороги", "Начать проверку дорог в режиме:", "Начать проверку", "Отмена", "Автоматическое именование", "Автоматически называть новые дороги", "Существующие дороги", "Режим проверки", "Только названия, созданные игрой", "Названия вне выбранного стиля", "Все дороги", "Заменять индивидуальные названия", "Названия, заданные игроком, защищены, пока замена не разрешена.", "Списки названий", "Подробный журнал", "Запрошена проверка существующих дорог." },
                "pt-BR" => new[] { "Configurações", "Renomear todas as vias", "Verificar vias existentes", "Iniciar a verificação de vias no modo:", "Iniciar verificação", "Cancelar", "Nomeação automática", "Nomear novas vias automaticamente", "Vias existentes", "Modo de verificação", "Somente nomes gerados pelo jogo", "Nomes fora do estilo selecionado", "Todas as vias", "Substituir nomes atribuídos individualmente", "Os nomes atribuídos pelo jogador ficam protegidos, a menos que a substituição esteja ativada.", "Listas de nomes", "Registro detalhado", "Verificação das vias existentes solicitada." },
                "zh-HANS" => new[] { "设置", "重命名所有道路", "检查现有道路", "是否使用以下模式开始道路检查：", "开始检查", "取消", "自动命名", "自动命名新道路", "现有道路", "检查模式", "仅游戏生成的名称", "所选风格以外的名称", "所有道路", "覆盖单独指定的名称", "除非启用覆盖，否则玩家指定的名称会受到保护。", "名称列表", "详细日志", "已请求检查现有道路。" },
                "zh-HANT" => new[] { "設定", "重新命名所有道路", "檢查現有道路", "是否使用以下模式開始道路檢查：", "開始檢查", "取消", "自動命名", "自動命名新道路", "現有道路", "檢查模式", "僅遊戲產生的名稱", "所選風格以外的名稱", "所有道路", "覆寫個別指定的名稱", "除非啟用覆寫，否則玩家指定的名稱會受到保護。", "名稱清單", "詳細記錄", "已要求檢查現有道路。" },
                _ => new[] { "Settings", "Rename all roads", "Check existing roads", "Start road scan with mode:", "Start scan", "Cancel", "Automatic naming", "Automatically name new roads", "Existing roads", "Scan mode", "Game-generated names only", "Names outside selected style", "All roads", "Overwrite individually named roads", "Player-assigned names are protected unless overwriting is enabled.", "Name lists", "Detailed logging", "Existing-road scan requested." }
            };
            for (int i = 0; i < compactKeys.Length; i++)
                entries["RoadNameGenerator.UI." + compactKeys[i]] = compactText[i];

            entries["RoadNameGenerator.UI.ConfirmAgain"] = language switch
            {
                "de" => "Zum Bestätigen erneut klicken",
                "fr" => "Cliquer à nouveau pour confirmer",
                "es" => "Pulsa de nuevo para confirmar",
                "it" => "Clicca di nuovo per confermare",
                "pl" => "Kliknij ponownie, aby potwierdzić",
                "ja" => "もう一度クリックして確定",
                "ko" => "다시 클릭하여 확인",
                "ru" => "Нажмите ещё раз для подтверждения",
                "pt-BR" => "Clique novamente para confirmar",
                "zh-HANS" => "再次点击以确认",
                "zh-HANT" => "再次點選以確認",
                _ => "Click again to confirm"
            };

            entries["RoadNameGenerator.UI.UseExclusions"] = language switch
            {
                "de" => "Ausschlussliste verwenden",
                "fr" => "Utiliser la liste d’exclusion",
                "es" => "Usar lista de exclusiones",
                "it" => "Usa elenco di esclusione",
                "pl" => "Używaj listy wykluczeń",
                "ja" => "除外リストを使用",
                "ko" => "제외 목록 사용",
                "ru" => "Использовать список исключений",
                "pt-BR" => "Usar lista de exclusões",
                "zh-HANS" => "使用排除列表",
                "zh-HANT" => "使用排除清單",
                _ => "Use exclusion list"
            };


            string[] districtKeys = { "GeneralNamingStyle", "DistrictNamingStyle", "Districts", "District", "UseGeneralStyle", "NoDistricts", "SelectRoadOrDistrict" };
            string[] districtText = language switch
            {
                "de" => new[] { "Allgemeiner Namensstil", "Bezirksnamensstil", "Bezirke", "Bezirk", "Allgemeiner Stil", "Keine Bezirke vorhanden.", "Wähle eine Straße oder einen Bezirk aus." },
                "fr" => new[] { "Style de noms général", "Style de noms du quartier", "Quartiers", "Quartier", "Utiliser le style général", "Aucun quartier.", "Sélectionnez une route ou un quartier." },
                "es" => new[] { "Estilo de nombres general", "Estilo de nombres del distrito", "Distritos", "Distrito", "Usar el estilo general", "No hay distritos.", "Selecciona una vía o un distrito." },
                "it" => new[] { "Stile dei nomi generale", "Stile dei nomi del distretto", "Distretti", "Distretto", "Usa lo stile generale", "Nessun distretto.", "Seleziona una strada o un distretto." },
                "pl" => new[] { "Ogólny styl nazw", "Styl nazw dzielnicy", "Dzielnice", "Dzielnica", "Użyj stylu ogólnego", "Brak dzielnic.", "Wybierz drogę lub dzielnicę." },
                "ja" => new[] { "共通の命名スタイル", "地区の命名スタイル", "地区一覧", "地区", "共通スタイルを使用", "地区がありません。", "道路または地区を選択してください。" },
                "ko" => new[] { "일반 이름 스타일", "구역 이름 스타일", "구역 목록", "구역", "일반 스타일 사용", "구역이 없습니다.", "도로 또는 구역을 선택하세요." },
                "ru" => new[] { "Общий стиль названий", "Стиль названий района", "Районы", "Район", "Использовать общий стиль", "Районов нет.", "Выберите дорогу или район." },
                "pt-BR" => new[] { "Estilo geral de nomes", "Estilo de nomes do distrito", "Distritos", "Distrito", "Usar estilo geral", "Nenhum distrito.", "Selecione uma via ou um distrito." },
                "zh-HANS" => new[] { "全市命名风格", "区域命名风格", "区域列表", "区域", "使用全市风格", "没有区域。", "请选择道路或区域。" },
                "zh-HANT" => new[] { "全市命名風格", "區域命名風格", "區域清單", "區域", "使用全市風格", "沒有區域。", "請選擇道路或區域。" },
                _ => new[] { "General naming style", "District naming style", "Districts", "District", "Use general style", "No districts.", "Select a road or a district." }
            };
            for (int i = 0; i < districtKeys.Length; i++)
                entries["RoadNameGenerator.UI." + districtKeys[i]] = districtText[i];

            string[] themeKeys = { "DistrictCountry", "DistrictTheme", "ThemeStandard", "ThemeHarbor", "ThemeIndustry" };
            string[] themeText = language switch
            {
                "de" => new[] { "Land / Namensstil", "Namensthema", "Standard", "Hafen", "Industrie" },
                "fr" => new[] { "Pays / Style de noms", "Thème des noms", "Standard", "Port", "Industrie" },
                "es" => new[] { "País / Estilo de nombres", "Tema de los nombres", "Estándar", "Puerto", "Industria" },
                "it" => new[] { "Paese / Stile dei nomi", "Tema dei nomi", "Standard", "Porto", "Industria" },
                "pl" => new[] { "Kraj / Styl nazw", "Motyw nazw", "Standardowy", "Port", "Przemysł" },
                "ja" => new[] { "国 / 命名スタイル", "名前のテーマ", "標準", "港湾", "工業" },
                "ko" => new[] { "국가 / 이름 스타일", "이름 테마", "기본", "항만", "산업" },
                "ru" => new[] { "Страна / Стиль названий", "Тематика названий", "Обычная", "Порт", "Промышленность" },
                "pt-BR" => new[] { "País / Estilo de nomes", "Tema dos nomes", "Padrão", "Porto", "Indústria" },
                "zh-HANS" => new[] { "国家 / 命名风格", "命名主题", "标准", "港口", "工业" },
                "zh-HANT" => new[] { "國家 / 命名風格", "命名主題", "標準", "港口", "工業" },
                _ => new[] { "Country / Naming style", "Name theme", "Standard", "Harbor", "Industry" }
            };
            for (int i = 0; i < themeKeys.Length; i++)
                entries["RoadNameGenerator.UI." + themeKeys[i]] = themeText[i];

            string[] actionKeys = { "OnlyDistrict", "SelectDistrict", "RenameShort", "CheckShort", "RenameAllDistricts", "CheckAllDistricts", "ConfirmShort", "UiSize", "UiNormal", "UiCompact" };
            string[] actionText = language switch
            {
                "de" => new[] { "Nur Bezirk", "Wähle einen Bezirk aus", "Umbenennen", "Prüfen", "Straßen aller Bezirke umbenennen", "Straßen aller Bezirke prüfen", "Bestätigen", "UI-Größe", "Normal", "Kompakt" },
                "fr" => new[] { "Quartier seul", "Sélectionnez un quartier", "Renommer", "Vérifier", "Renommer tous les quartiers", "Vérifier tous les quartiers", "Confirmer", "Taille de l’interface", "Normale", "Compacte" },
                "es" => new[] { "Solo distrito", "Selecciona un distrito", "Renombrar", "Revisar", "Renombrar todos los distritos", "Revisar todos los distritos", "Confirmar", "Tamaño de interfaz", "Normal", "Compacto" },
                "it" => new[] { "Solo distretto", "Seleziona un distretto", "Rinomina", "Controlla", "Rinomina in tutti i distretti", "Controlla tutti i distretti", "Conferma", "Dimensione interfaccia", "Normale", "Compatta" },
                "pl" => new[] { "Tylko dzielnica", "Wybierz dzielnicę", "Zmień nazwy", "Sprawdź", "Zmień nazwy we wszystkich dzielnicach", "Sprawdź wszystkie dzielnice", "Potwierdź", "Rozmiar interfejsu", "Normalny", "Kompaktowy" },
                "ja" => new[] { "選択した地区のみ", "地区を選択してください", "名前を変更", "確認", "全地区の道路名を変更", "全地区の道路を確認", "実行", "UIサイズ", "標準", "コンパクト" },
                "ko" => new[] { "선택한 구역만", "구역을 선택하세요", "이름 변경", "검사", "모든 구역의 도로 이름 변경", "모든 구역의 도로 검사", "확인", "UI 크기", "보통", "작게" },
                "ru" => new[] { "Только район", "Выберите район", "Переименовать", "Проверить", "Переименовать дороги во всех районах", "Проверить все районы", "Подтвердить", "Размер интерфейса", "Обычный", "Компактный" },
                "pt-BR" => new[] { "Só este distrito", "Selecione um distrito", "Renomear", "Verificar", "Renomear em todos os distritos", "Verificar todos os distritos", "Confirmar", "Tamanho da interface", "Normal", "Compacto" },
                "zh-HANS" => new[] { "仅此区域", "请选择一个区域", "重命名", "检查", "重命名所有区域的道路", "检查所有区域的道路", "确认", "界面大小", "普通", "紧凑" },
                "zh-HANT" => new[] { "僅此區域", "請選擇一個區域", "重新命名", "檢查", "重新命名所有區域的道路", "檢查所有區域的道路", "確認", "介面大小", "一般", "緊湊" },
                _ => new[] { "Only this district", "Select a district", "Rename", "Check", "Rename all districts’ roads", "Check all districts’ roads", "Confirm", "UI size", "Normal", "Compact" }
            };
            for (int i = 0; i < actionKeys.Length; i++)
                entries["RoadNameGenerator.UI." + actionKeys[i]] = actionText[i];

            string[] undoText = language switch
            {
                "de" => new[] { "Fortlaufende Nummerierung", "Straßennamen rückgängig", "Letzte Namensänderung dieser Sitzung rückgängig machen. Später geänderte oder gelöschte Straßen werden übersprungen." },
                "fr" => new[] { "Numérotation séquentielle", "Annuler les noms de rues", "Annule le dernier changement de noms de cette session. Les rues modifiées ou supprimées depuis sont ignorées." },
                "es" => new[] { "Numeración consecutiva", "Deshacer nombres de calles", "Deshace el último cambio de nombres de esta sesión. Se omiten las calles modificadas o eliminadas después." },
                "it" => new[] { "Numerazione progressiva", "Annulla nomi delle strade", "Annulla l’ultima modifica dei nomi della sessione. Le strade modificate o eliminate dopo vengono ignorate." },
                "pl" => new[] { "Numeracja kolejna", "Cofnij nazwy ulic", "Cofa ostatnią zmianę nazw w tej sesji. Później zmienione i usunięte ulice są pomijane." },
                "ja" => new[] { "連番の道路名", "道路名を元に戻す", "今回のセッションで最後に行った名前変更を元に戻します。その後変更または削除された道路は対象外です。" },
                "ko" => new[] { "연속 번호 도로명", "도로 이름 실행 취소", "이번 세션의 마지막 이름 변경을 되돌립니다. 이후 변경되거나 삭제된 도로는 건너뜁니다." },
                "ru" => new[] { "Последовательная нумерация", "Отменить названия улиц", "Отменяет последнее переименование в этой сессии. Изменённые или удалённые позже дороги пропускаются." },
                "pt-BR" => new[] { "Numeração sequencial", "Desfazer nomes de ruas", "Desfaz a última alteração de nomes desta sessão. Ruas alteradas ou removidas depois são ignoradas." },
                "zh-HANS" => new[] { "连续编号", "撤销道路命名", "撤销本次会话的上一次道路名称更改。之后已修改或删除的道路将被跳过。" },
                "zh-HANT" => new[] { "連續編號", "復原道路命名", "復原本次工作階段的上一次道路名稱變更。之後已修改或刪除的道路將被略過。" },
                _ => new[] { "Sequential numbering", "Undo road names", "Undo the last renaming operation in this session. Roads changed or deleted afterwards are skipped." },
            };
            entries[setting.GetEnumValueLocaleID(NamingStyle.Sequential)] = undoText[0];
            entries[setting.GetOptionLabelLocaleID(nameof(Setting.UndoRoadNames))] = undoText[1];
            entries[setting.GetOptionDescLocaleID(nameof(Setting.UndoRoadNames))] = undoText[2];
            entries["RoadNameGenerator.UI.UndoNames"] = undoText[1];
            entries["RoadNameGenerator.UI.UndoNamesHint"] = undoText[2];

            return entries;
        }
    }
}

