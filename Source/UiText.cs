using System;
using System.Collections.Generic;
using Verse;

namespace MicvChanChineseNames
{
    /// <summary>
    /// 界面文案表。列的先后顺序固定：
    /// 0 简中  1 繁中  2 日  3 韩  4 英  5 法  6 德  7 西  8 波  9 葡(巴)  10 俄
    /// 找不到对应语言就回落到英文。
    /// </summary>
    public static class UiText
    {
        public const int ZhCn = 0;
        public const int ZhTw = 1;
        public const int Ja = 2;
        public const int Ko = 3;
        public const int En = 4;
        public const int Fr = 5;
        public const int De = 6;
        public const int Es = 7;
        public const int Pl = 8;
        public const int PtBr = 9;
        public const int Ru = 10;

        private static readonly Dictionary<string, string[]> Table =
            new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "category", new[] {
                "名字文化", "名字文化", "名前文化", "이름 문화", "Name Culture",
                "Culture des noms", "Namenskultur", "Cultura de nombres", "Kultura imion",
                "Cultura de nomes", "Культура имён" } },

            { "picker.title", new[] {
                "选择名字文化", "選擇名字文化", "名前文化を選ぶ", "이름 문화 선택", "Choose name culture",
                "Choisir la culture des noms", "Namenskultur wählen", "Elegir cultura de nombres",
                "Wybierz kulturę imion", "Escolher cultura de nomes", "Выбрать культуру имён" } },

            { "picker.search", new[] {
                "搜索国家 / 文化…", "搜尋國家 / 文化…", "国・文化を検索…", "국가 / 문화 검색…", "Search country / culture…",
                "Rechercher un pays / une culture…", "Land / Kultur suchen…", "Buscar país / cultura…",
                "Szukaj kraju / kultury…", "Pesquisar país / cultura…", "Поиск страны или культуры…" } },

            { "picker.nomatch", new[] {
                "没有匹配的文化", "沒有匹配的文化", "一致する文化がない", "일치하는 문화 없음", "No matching culture",
                "Aucune culture correspondante", "Keine passende Kultur", "Ninguna cultura coincide",
                "Brak pasującej kultury", "Nenhuma cultura correspondente", "Совпадений нет" } },

            { "picker.close", new[] {
                "关闭", "關閉", "閉じる", "닫기", "Close",
                "Fermer", "Schließen", "Cerrar", "Zamknij", "Fechar", "Закрыть" } },

            { "picker.mixed", new[] {
                "全国混用", "全國混用", "各国混用", "여러 국가 혼용", "Multi-country mix",
                "Mix de pays", "Mix aus allen Ländern", "Mezcla de países", "Mieszanka krajów",
                "Mistura de países", "Смесь стран" } },

            { "picker.scopedNotice", new[] {
                "只影响这一次改名：点骰子会用这里选的文化，全局默认不变。",
                "只影響這一次改名：點骰子會用這裡選的文化，全域預設不變。",
                "この改名にだけ適用：サイコロはここで選んだ文化を使い、全体の既定は変えない。",
                "이번 개명에만 적용: 주사위는 여기서 고른 문화를 쓰고 전역 기본값은 그대로다.",
                "Applies to this rename only; the global default is unchanged.",
                "Ne s'applique qu'à ce renommage ; la valeur par défaut globale ne change pas.",
                "Gilt nur für diese Umbenennung; die globale Vorgabe bleibt unverändert.",
                "Solo se aplica a este cambio de nombre; el valor global no cambia.",
                "Dotyczy tylko tej zmiany imienia; ustawienie globalne się nie zmienia.",
                "Vale só para esta renomeação; o padrão global não muda.",
                "Только для этого переименования; глобальная настройка не меняется." } },

            { "picker.globalToggle", new[] {
                "同时设为全局默认", "同時設為全域預設", "全体の既定にもする", "전역 기본값으로도 설정",
                "Also set as global default", "Définir aussi par défaut", "Auch als globale Vorgabe",
                "También como valor global", "Ustaw też jako domyślne", "Definir também como padrão",
                "Сделать значением по умолчанию" } },

            { "picker.scopedPrefix", new[] {
                "本次：", "本次：", "今回：", "이번：", "This: ",
                "Cette fois : ", "Diesmal: ", "Esta vez: ", "Tym razem: ", "Desta vez: ", "Сейчас: " } },

            { "picker.globalPrefix", new[] {
                "文化：", "文化：", "文化：", "문화：", "Culture: ",
                "Culture : ", "Kultur: ", "Cultura: ", "Kultura: ", "Cultura: ", "Культура: " } },

            { "notes.title", new[] {
                "注意事项", "注意事項", "注意", "주의", "Notes",
                "Remarques", "Hinweise", "Notas", "Uwagi", "Observações", "Примечания" } },

            { "notes.body", new[] {
                "· 改名窗口里的「文化」按钮只管这一次改名：骰子照你选的文化出名字，全局默认不变。\n"
                + "· 只有勾了「同时设为全局默认」，才会写进全局，之后所有新生成的小人都用那一国。\n"
                + "· 平时显示「全国混用」= 每次从各国随机取一个文化。",
                "· 改名視窗裡的「文化」按鈕只管這一次改名：骰子照你選的文化出名字，全域預設不變。\n"
                + "· 只有勾了「同時設為全域預設」，才會寫進全域，之後所有新生成的小人都用那一國。\n"
                + "· 平時顯示「全國混用」= 每次從各國隨機取一個文化。",
                "・改名画面の「文化」ボタンは今回の改名にだけ効く。サイコロは選んだ文化で名前を出し、全体の既定は変わらない。\n"
                + "・「全体の既定にもする」を入れたときだけ全体設定に書き込まれ、以後の小人はすべてその国になる。\n"
                + "・通常表示の「各国混用」は毎回ランダムに一国を選ぶ。",
                "· 개명 창의 「문화」 버튼은 이번 개명에만 적용된다. 주사위는 고른 문화로 이름을 만들고 전역 기본값은 그대로다.\n"
                + "· 「전역 기본값으로도 설정」을 체크해야 전역에 저장되고, 이후 모든 폰이 그 나라를 쓴다.\n"
                + "· 평소 표시되는 「여러 국가 혼용」은 매번 무작위로 한 나라를 고른다.",
                "· The Culture button in the rename dialog affects that rename only: the dice use the culture you picked and the global default stays as it is.\n"
                + "· Only ticking \"Also set as global default\" writes it globally, and every pawn generated afterwards uses that country.\n"
                + "· \"Multi-country mix\" means one culture is drawn at random each time.",
                "· Le bouton Culture de la fenêtre de renommage ne vaut que pour ce renommage : le dé suit la culture choisie et le défaut global ne change pas.\n"
                + "· Seule la case « Définir aussi par défaut » écrit dans le global ; tous les pawns suivants prendront alors ce pays.\n"
                + "· « Mix de pays » = une culture tirée au hasard à chaque fois.",
                "· Die Kultur-Schaltfläche im Umbenennen-Fenster gilt nur für diese Umbenennung: der Würfel nutzt die gewählte Kultur, die globale Vorgabe bleibt.\n"
                + "· Nur mit „Auch als globale Vorgabe“ wird sie global gespeichert, danach nutzen alle neuen Pawns dieses Land.\n"
                + "· „Mix aus allen Ländern“ heißt: jedes Mal zufällig ein Land.",
                "· El botón Cultura del diálogo de renombrado solo afecta a ese renombrado: el dado usa la cultura elegida y el valor global no cambia.\n"
                + "· Solo al marcar «También como valor global» se guarda en global, y todos los pawns nuevos usarán ese país.\n"
                + "· «Mezcla de países» significa una cultura al azar cada vez.",
                "· Przycisk Kultury w oknie zmiany imienia dotyczy tylko tej zmiany: kostka używa wybranej kultury, a ustawienie globalne się nie zmienia.\n"
                + "· Dopiero zaznaczenie „Ustaw też jako domyślne” zapisuje je globalnie i wszystkie nowe pawny dostają ten kraj.\n"
                + "· „Mieszanka krajów” to losowy kraj za każdym razem.",
                "· O botão Cultura na janela de renomear vale só para essa renomeação: o dado usa a cultura escolhida e o padrão global não muda.\n"
                + "· Só marcando «Definir também como padrão» ele vai para o global, e todos os pawns novos passam a usar esse país.\n"
                + "· «Mistura de países» é uma cultura sorteada a cada vez.",
                "· Кнопка «Культура» в окне переименования действует только на это переименование: кубик использует выбранную культуру, глобальная настройка не меняется.\n"
                + "· Только галочка «Сделать значением по умолчанию» записывает её глобально, и все новые пешки получают эту страну.\n"
                + "· «Смесь стран» — каждый раз случайная культура." } },

            { "settings.enable", new[] {
                "按文化生成名字（姓与名同文化）", "按文化產生名字（姓與名同文化）",
                "文化ごとに名前を生成（姓と名は同じ文化）", "문화별 이름 생성 (성과 이름이 같은 문화)",
                "Generate names by culture (surname and given name share one culture)",
                "Générer les noms par culture (nom et prénom de même culture)",
                "Namen nach Kultur erzeugen (Vor- und Nachname aus einer Kultur)",
                "Generar nombres por cultura (nombre y apellido de la misma cultura)",
                "Generuj imiona według kultury (imię i nazwisko z jednej kultury)",
                "Gerar nomes por cultura (nome e sobrenome da mesma cultura)",
                "Имена по культуре (имя и фамилия из одной культуры)" } },

            { "settings.enable.tip", new[] {
                "每个小人先抽一个文化，姓和名都从同一个文化池取，不会出现日文名配英文姓。\n名字用哪种文字写，跟着游戏语言走。",
                "每個小人先抽一個文化，姓和名都從同一個文化池取，不會出現日文名配英文姓。\n名字用哪種文字寫，跟著遊戲語言走。",
                "小人ごとに文化を1つ抽選し、姓も名も同じ文化の名前庫から取ります。日本語の名前に英語の姓、という組み合わせは起きません。\n表記はゲームの言語に従います。",
                "폰마다 문화를 하나 뽑고 성과 이름을 같은 문화 풀에서 가져옵니다. 일본어 이름에 영어 성이 붙는 일은 없습니다.\n표기는 게임 언어를 따릅니다.",
                "Each pawn draws one culture, and surname and given name come from the same pool, so you never get a Japanese given name with an English surname.\nThe script follows the game language.",
                "Chaque pawn tire une culture, nom et prénom viennent du même pool : jamais de prénom japonais avec un nom anglais.\nL'écriture suit la langue du jeu.",
                "Jeder Pawn zieht eine Kultur, Vor- und Nachname stammen aus demselben Pool – nie ein japanischer Vorname mit englischem Nachnamen.\nDie Schrift folgt der Spielsprache.",
                "Cada pawn toma una cultura y nombre y apellido salen del mismo fondo: nunca un nombre japonés con apellido inglés.\nLa escritura sigue el idioma del juego.",
                "Każdy pawn losuje kulturę, imię i nazwisko pochodzą z tej samej puli – nie ma japońskiego imienia z angielskim nazwiskiem.\nPismo zależy od języka gry.",
                "Cada pawn sorteia uma cultura, nome e sobrenome vêm do mesmo conjunto: nunca nome japonês com sobrenome inglês.\nA escrita segue o idioma do jogo.",
                "Каждый пешка получает культуру, имя и фамилия из одного набора – японского имени с английской фамилией не бывает.\nПисьменность зависит от языка игры." } },

            { "settings.dice", new[] {
                "骰子（随机名按钮）用哪个文化的名字：{0}", "骰子（隨機名按鈕）用哪個文化的名字：{0}",
                "サイコロ（ランダム名ボタン）が使う文化：{0}", "주사위(무작위 이름 버튼)가 쓰는 문화: {0}",
                "Culture used by the dice (random name button): {0}",
                "Culture utilisée par le dé (bouton nom aléatoire) : {0}",
                "Kultur für den Würfel (Zufallsname): {0}",
                "Cultura que usa el dado (botón de nombre aleatorio): {0}",
                "Kultura używana przez kostkę (losowe imię): {0}",
                "Cultura usada pelo dado (botão de nome aleatório): {0}",
                "Культура для кубика (случайное имя): {0}" } },

            { "settings.pickButton", new[] {
                "选择名字文化（可搜索、可滚动，共 {0} 项）", "選擇名字文化（可搜尋、可捲動，共 {0} 項）",
                "名前文化を選ぶ（検索・スクロール可、全{0}件）", "이름 문화 선택 (검색·스크롤 가능, 총 {0}개)",
                "Choose name culture (searchable, scrollable, {0} entries)",
                "Choisir la culture des noms (recherche, défilement, {0} entrées)",
                "Namenskultur wählen (durchsuchbar, scrollbar, {0} Einträge)",
                "Elegir cultura de nombres (buscable, desplazable, {0} entradas)",
                "Wybierz kulturę imion (wyszukiwanie, przewijanie, {0} pozycji)",
                "Escolher cultura de nomes (pesquisável, rolável, {0} itens)",
                "Выбрать культуру имён (поиск, прокрутка, {0} шт.)" } },

            { "settings.dice.tip", new[] {
                "「{0}」= 每次随机一个文化；点具体国家 = 骰子固定出那一国的名字。\n游戏里给小人改名时，骰子右边也有同一个按钮，不用回这里。",
                "「{0}」= 每次隨機一個文化；點具體國家 = 骰子固定出那一國的名字。\n遊戲裡給小人改名時，骰子右邊也有同一個按鈕，不用回這裡。",
                "「{0}」= 毎回ランダムに一国。国を選ぶとサイコロはその国に固定。\nゲーム内の改名画面でもサイコロの右に同じボタンがあります。",
                "「{0}」= 매번 무작위 국가. 국가를 고르면 주사위가 그 나라로 고정.\n게임 내 개명 창의 주사위 옆에도 같은 버튼이 있습니다.",
                "\"{0}\" = one culture at random each time; pick a country to pin the dice to it.\nThe same button sits next to the dice in the in-game rename dialog.",
                "« {0} » = une culture au hasard à chaque fois ; choisissez un pays pour y fixer le dé.\nLe même bouton est à côté du dé dans la fenêtre de renommage.",
                "„{0}“ = jedes Mal zufällig ein Land; ein Land wählen fixiert den Würfel darauf.\nDerselbe Knopf steht im Spiel neben dem Würfel.",
                "«{0}» = una cultura al azar cada vez; elige un país para fijar el dado.\nEl mismo botón está junto al dado en el diálogo de renombrado.",
                "„{0}” = losowy kraj za każdym razem; wybór kraju przypina do niego kostkę.\nTen sam przycisk jest obok kostki w oknie zmiany imienia.",
                "«{0}» = uma cultura ao acaso a cada vez; escolha um país para fixar o dado.\nO mesmo botão fica ao lado do dado na janela de renomear.",
                "«{0}» = каждый раз случайная культура; выбор страны закрепляет кубик за ней.\nТа же кнопка есть рядом с кубиком в окне переименования." } },

            { "settings.compatHeader", new[] {
                "兼容模式（旧的读音音译，默认关闭）：", "相容模式（舊的讀音音譯，預設關閉）：",
                "互換モード（読み方ベースの音訳、既定はオフ）：", "호환 모드 (발음 기반 음역, 기본 꺼짐):",
                "Legacy mode (sound-based transliteration, off by default):",
                "Mode hérité (translittération phonétique, désactivé par défaut) :",
                "Legacy-Modus (lautbasierte Umschrift, standardmäßig aus):",
                "Modo heredado (transliteración por sonido, desactivado por defecto):",
                "Tryb zgodności (transliteracja fonetyczna, domyślnie wyłączony):",
                "Modo legado (transliteração por som, desligado por padrão):",
                "Старый режим (транслитерация по звучанию, по умолчанию выкл.):" } },

            { "compat.gen", new[] {
                "新生成的小人：名字按读音写成汉字", "新生成的小人：名字按讀音寫成漢字",
                "新規の小人：名前を読みで漢字にする", "새 폰: 이름을 발음대로 한자로 표기",
                "New pawns: write names as Han characters by sound",
                "Nouveaux pawns : écrire les noms en caractères han selon la prononciation",
                "Neue Pawns: Namen lautgetreu in Han-Schrift schreiben",
                "Pawns nuevos: escribir los nombres en caracteres han según el sonido",
                "Nowe pawny: zapisuj imiona znakami han według wymowy",
                "Novos pawns: escrever nomes em caracteres han pelo som",
                "Новые пешки: записывать имена иероглифами по звучанию" } },

            { "compat.gen.tip", new[] {
                "仅当上面的文化引擎关闭时生效：Frankie → 弗兰基、Ayaka → 绫香。",
                "僅當上面的文化引擎關閉時生效：Frankie → 弗蘭基、Ayaka → 綾香。",
                "上の文化エンジンがオフのときだけ有効：Frankie → 弗兰基、Ayaka → 绫香。",
                "위 문화 엔진이 꺼져 있을 때만 적용: Frankie → 弗兰基, Ayaka → 绫香.",
                "Only applies when the culture engine above is off: Frankie → 弗兰基, Ayaka → 绫香.",
                "Ne s'applique que si le moteur de culture ci-dessus est désactivé : Frankie → 弗兰基, Ayaka → 绫香.",
                "Gilt nur, wenn die Kultur-Engine oben aus ist: Frankie → 弗兰基, Ayaka → 绫香.",
                "Solo si el motor de cultura está desactivado: Frankie → 弗兰基, Ayaka → 绫香.",
                "Działa tylko przy wyłączonym silniku kultury: Frankie → 弗兰基, Ayaka → 绫香.",
                "Só vale com o motor de cultura desligado: Frankie → 弗兰基, Ayaka → 绫香.",
                "Работает только при выключенном движке культур: Frankie → 弗兰基, Ayaka → 绫香." } },

            { "compat.load", new[] {
                "载入存档时：把仍是英文名的小人按读音音译", "載入存檔時：把仍是英文名的小人按讀音音譯",
                "ロード時：ラテン文字の名前を音訳する", "불러올 때: 라틴 문자 이름을 음역",
                "On load: transliterate pawns still named in Latin letters",
                "Au chargement : translittérer les pawns encore nommés en lettres latines",
                "Beim Laden: Pawns mit lateinischen Namen umschreiben",
                "Al cargar: transliterar los pawns que aún tienen nombre en latín",
                "Przy wczytaniu: transliteruj pawny z imionami po łacinie",
                "Ao carregar: transliterar pawns ainda com nome em latim",
                "При загрузке: транслитерировать пешек с латинскими именами" } },

            { "compat.load.tip", new[] {
                "只处理玩家殖民地的小人，只动含拉丁字母的名字；每处改动记录到 _State\\chinese_translit.log。",
                "只處理玩家殖民地的小人，只動含拉丁字母的名字；每處改動記錄到 _State\\chinese_translit.log。",
                "プレイヤー入植地の小人のみ、ラテン文字を含む名前のみ。変更は _State\\chinese_translit.log に記録。",
                "플레이어 콜로니 폰만, 라틴 문자가 든 이름만. 변경은 _State\\chinese_translit.log 에 기록.",
                "Player colony pawns only, and only names containing Latin letters. Every change is logged to _State\\chinese_translit.log.",
                "Uniquement les pawns de la colonie du joueur, et seulement les noms en lettres latines. Chaque changement est journalisé dans _State\\chinese_translit.log.",
                "Nur Pawns der Spielerkolonie und nur Namen mit lateinischen Buchstaben. Jede Änderung wird in _State\\chinese_translit.log protokolliert.",
                "Solo pawns de la colonia del jugador y solo nombres con letras latinas. Cada cambio se registra en _State\\chinese_translit.log.",
                "Tylko pawny kolonii gracza i tylko imiona z literami łacińskimi. Każda zmiana trafia do _State\\chinese_translit.log.",
                "Somente pawns da colônia do jogador e nomes com letras latinas. Cada mudança vai para _State\\chinese_translit.log.",
                "Только пешки колонии игрока и только имена с латиницей. Каждое изменение пишется в _State\\chinese_translit.log." } },

            { "compat.undo", new[] {
                "把上一版误改成的中国名换回音译名", "把上一版誤改成的中國名換回音譯名",
                "前バージョンが誤って中国名にした名前を音訳名に戻す", "이전 버전이 잘못 중국 이름으로 바꾼 것을 음역 이름으로 되돌림",
                "Revert names the previous version wrongly turned into Chinese",
                "Annuler les noms que la version précédente a transformés à tort en chinois",
                "Namen zurücksetzen, die die Vorgängerversion fälschlich chinesisch gemacht hat",
                "Revertir los nombres que la versión anterior volvió chinos por error",
                "Cofnij imiona, które poprzednia wersja błędnie zamieniła na chińskie",
                "Reverter nomes que a versão anterior tornou chineses por engano",
                "Вернуть имена, которые прошлая версия ошибочно сделала китайскими" } },

            { "compat.undo.tip", new[] {
                "读取 _State\\chinese_rename.log 里的旧名对照，把「江世杰」这类换成「克里斯托夫」这类。",
                "讀取 _State\\chinese_rename.log 裡的舊名對照，把「江世杰」這類換成「克里斯托夫」這類。",
                "_State\\chinese_rename.log の旧名対応表を読み、「江世杰」のような名前を「克里斯托夫」のような名前へ戻す。",
                "_State\\chinese_rename.log 의 옛 이름 대조표를 읽어 「江世杰」 같은 이름을 「克里斯托夫」 같은 이름으로 되돌린다.",
                "Reads the old-to-new map in _State\\chinese_rename.log and swaps names like 江世杰 back to names like 克里斯托夫.",
                "Lit la table ancien→nouveau dans _State\\chinese_rename.log et remet les noms comme 江世杰 vers des noms comme 克里斯托夫.",
                "Liest die Alt-Neu-Zuordnung in _State\\chinese_rename.log und setzt Namen wie 江世杰 auf Namen wie 克里斯托夫 zurück.",
                "Lee la tabla antiguo→nuevo en _State\\chinese_rename.log y devuelve nombres como 江世杰 a nombres como 克里斯托夫.",
                "Czyta mapę starych i nowych imion w _State\\chinese_rename.log i przywraca nazwy typu 江世杰 na nazwy typu 克里斯托夫.",
                "Lê o mapa antigo→novo em _State\\chinese_rename.log e devolve nomes como 江世杰 para nomes como 克里斯托夫.",
                "Читает таблицу старых и новых имён в _State\\chinese_rename.log и возвращает имена вида 江世杰 на имена вида 克里斯托夫." } },

            { "settings.preview", new[] {
                "当前语言下会写成：{0}", "當前語言下會寫成：{0}",
                "この言語では：{0}", "이 언어에서는: {0}",
                "Written in this language as: {0}",
                "Écrit dans cette langue : {0}",
                "In dieser Sprache geschrieben: {0}",
                "Escrito en este idioma: {0}",
                "W tym języku zapisane jako: {0}",
                "Escrito neste idioma como: {0}",
                "На этом языке: {0}" } },

            { "settings.noData", new[] {
                "（文化名字库未载入）", "（文化名字庫未載入）",
                "（名前文化の名前庫が未読み込み）", "（문화 이름 풀이 로드되지 않음）",
                "(culture name pools not loaded)", "(banques de noms non chargées)",
                "(Namenspools nicht geladen)", "(fondos de nombres no cargados)",
                "(pule imion nieza\u0142adowane)", "(conjuntos de nomes não carregados)",
                "(наборы имён не загружены)" } },

            { "settings.previewFail", new[] {
                "（生成示例失败：{0}）", "（產生示例失敗：{0}）",
                "（サンプル生成に失敗：{0}）", "（예시 생성 실패: {0}）",
                "(sample generation failed: {0})", "(échec de l'exemple : {0})",
                "(Beispiel fehlgeschlagen: {0})", "(falló el ejemplo: {0})",
                "(nie udało się wygenerować przykładu: {0})", "(falha no exemplo: {0})",
                "(не удалось создать пример: {0})" } }
        };

        public static int LanguageIndex()
        {
            string folder = null;
            try { folder = NameCultureEngine.CurrentLanguageFolder; } catch { }
            if (string.IsNullOrEmpty(folder))
            {
                try { folder = LanguageDatabase.activeLanguage != null ? LanguageDatabase.activeLanguage.folderName : null; }
                catch { }
            }
            if (string.IsNullOrEmpty(folder)) return En;

            switch (folder)
            {
                case "ChineseSimplified": return ZhCn;
                case "ChineseTraditional": return ZhTw;
                case "Japanese": return Ja;
                case "Korean": return Ko;
                case "English": return En;
                case "French": return Fr;
                case "German": return De;
                case "Spanish": return Es;
                case "Polish": return Pl;
                case "PortugueseBrazilian": return PtBr;
                case "Russian": return Ru;
            }
            return En;
        }

        /// <summary>按当前语言取一句文案；没有该语言就用英文，再没有就返回 id 本身。</summary>
        public static string T(string id)
        {
            string[] row;
            if (id != null && Table.TryGetValue(id, out row) && row != null)
            {
                int i = LanguageIndex();
                if (i >= 0 && i < row.Length && !string.IsNullOrEmpty(row[i])) return row[i];
                if (row.Length > En && !string.IsNullOrEmpty(row[En])) return row[En];
            }
            return id ?? "";
        }

        public static string F(string id, params object[] args)
        {
            string s = T(id);
            try { return args == null || args.Length == 0 ? s : string.Format(s, args); }
            catch { return s; }
        }
    }
}
