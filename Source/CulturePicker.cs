using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MicvChanChineseNames
{
    /// <summary>
    /// 文化目录：显示名跟着游戏语言走。
    /// 模组设置页和游戏内的「改名」对话框共用这里的文案，避免两边不一致。
    /// </summary>
    public static class CultureCatalog
    {
        public const string MixedId = "mixed";

        /// <summary>文化 id → 显示名：[0]简中 [1]繁中 [2]日文 [3]韩文 [4]英文。缺项回落到 NameCultures/*.txt 的 name=。</summary>
        private static readonly Dictionary<string, string[]> Names = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "arabic",     new[] { "阿拉伯",   "阿拉伯",   "アラビア",     "아랍",       "Arabic" } },
            { "brazilian",  new[] { "巴西",     "巴西",     "ブラジル",     "브라질",     "Brazilian" } },
            { "chinese",    new[] { "中国",     "中國",     "中国",         "중국",       "Chinese" } },
            { "czech",      new[] { "捷克",     "捷克",     "チェコ",       "체코",       "Czech" } },
            { "dutch",      new[] { "荷兰",     "荷蘭",     "オランダ",     "네덜란드",   "Dutch" } },
            { "english",    new[] { "英格兰",   "英格蘭",   "イングランド", "잉글랜드",   "English" } },
            { "filipino",   new[] { "菲律宾",   "菲律賓",   "フィリピン",   "필리핀",     "Filipino" } },
            { "finnish",    new[] { "芬兰",     "芬蘭",     "フィンランド", "핀란드",     "Finnish" } },
            { "french",     new[] { "法国",     "法國",     "フランス",     "프랑스",     "French" } },
            { "german",     new[] { "德国",     "德國",     "ドイツ",       "독일",       "German" } },
            { "greek",      new[] { "希腊",     "希臘",     "ギリシャ",     "그리스",     "Greek" } },
            { "hebrew",     new[] { "希伯来",   "希伯來",   "ヘブライ",     "히브리",     "Hebrew" } },
            { "hungarian",  new[] { "匈牙利",   "匈牙利",   "ハンガリー",   "헝가리",     "Hungarian" } },
            { "indian",     new[] { "印度",     "印度",     "インド",       "인도",       "Indian" } },
            { "indonesian", new[] { "印尼",     "印尼",     "インドネシア", "인도네시아", "Indonesian" } },
            { "italian",    new[] { "意大利",   "義大利",   "イタリア",     "이탈리아",   "Italian" } },
            { "japanese",   new[] { "日本",     "日本",     "日本",         "일본",       "Japanese" } },
            { "korean",     new[] { "韩国",     "韓國",     "韓国",         "한국",       "Korean" } },
            { "mongolian",  new[] { "蒙古",     "蒙古",     "モンゴル",     "몽골",       "Mongolian" } },
            { "nordic",     new[] { "北欧",     "北歐",     "北欧",         "북유럽",     "Nordic" } },
            { "persian",    new[] { "波斯",     "波斯",     "ペルシャ",     "페르시아",   "Persian" } },
            { "polish",     new[] { "波兰",     "波蘭",     "ポーランド",   "폴란드",     "Polish" } },
            { "portuguese", new[] { "葡萄牙",   "葡萄牙",   "ポルトガル",   "포르투갈",   "Portuguese" } },
            { "romanian",   new[] { "罗马尼亚", "羅馬尼亞", "ルーマニア",   "루마니아",   "Romanian" } },
            { "russian",    new[] { "俄罗斯",   "俄羅斯",   "ロシア",       "러시아",     "Russian" } },
            { "spanish",    new[] { "西班牙",   "西班牙",   "スペイン",     "스페인",     "Spanish" } },
            { "swahili",    new[] { "斯瓦希里", "史瓦希利", "スワヒリ",     "스와힐리",   "Swahili" } },
            { "thai",       new[] { "泰国",     "泰國",     "タイ",         "태국",       "Thai" } },
            { "turkish",    new[] { "土耳其",   "土耳其",   "トルコ",       "터키",       "Turkish" } },
            { "ukrainian",  new[] { "乌克兰",   "烏克蘭",   "ウクライナ",   "우크라이나", "Ukrainian" } },
            { "vietnamese", new[] { "越南",     "越南",     "ベトナム",     "베트남",     "Vietnamese" } },
            { "yoruba",     new[] { "约鲁巴",   "約魯巴",   "ヨルバ",       "요루바",     "Yoruba" } }
        };

        private static readonly string[] MixedLabels    = { "全国混用",   "全國混用",   "各国混用",       "여러 국가 혼용", "Multi-country mix" };
        private static readonly string[] PickerTitles   = { "选择名字文化", "選擇名字文化", "名前文化を選ぶ", "이름 문화 선택", "Choose name culture" };
        private static readonly string[] SearchHints    = { "搜索国家 / 文化…", "搜尋國家 / 文化…", "国・文化を検索…", "국가 / 문화 검색…", "Search country / culture…" };
        private static readonly string[] NoMatchTexts   = { "没有匹配的文化", "沒有匹配的文化", "一致する文化がない", "일치하는 문화 없음", "No matching culture" };
        private static readonly string[] CloseTexts     = { "关闭",       "關閉",       "閉じる",         "닫기",         "Close" };
        private static readonly string[] ScopedNotices  = {
            "只影响这一次改名：点骰子会用这里选的文化，全局默认不变。",
            "只影響這一次改名：點骰子會用這裡選的文化，全域預設不變。",
            "この改名にだけ適用：サイコロはここで選んだ文化を使い、全体の既定は変えない。",
            "이번 개명에만 적용: 주사위는 여기서 고른 문화를 쓰고 전역 기본값은 그대로다.",
            "Applies to this rename only; the global default is unchanged."
        };
        private static readonly string[] GlobalToggles  = {
            "同时设为全局默认", "同時設為全域預設", "全体の既定にもする", "전역 기본값으로도 설정", "Also set as global default"
        };
        private static readonly string[] ScopedPrefixes = { "本次：", "本次：", "今回：", "이번：", "This: " };
        private static readonly string[] GlobalPrefixes = { "文化：", "文化：", "文化：", "문화：", "Culture: " };
        private static readonly string[] NotesTitles     = { "注意事项", "注意事項", "注意", "주의", "Notes" };
        private static readonly string[] NotesBodies     = {
            "· 改名窗口里的「文化」按钮只管这一次改名：骰子照你选的文化出名字，全局默认不变。\n· 只有勾了「同时设为全局默认」，才会写进全局，之后所有新生成的小人都用那一国。\n· 平时显示「全国混用」= 每次从各国随机取一个文化。",
            "· 改名視窗裡的「文化」按鈕只管這一次改名：骰子照你選的文化出名字，全域預設不變。\n· 只有勾了「同時設為全域預設」，才會寫進全域，之後所有新生成的小人都用那一國。\n· 平時顯示「全國混用」= 每次從各國隨機取一個文化。",
            "・改名画面の「文化」ボタンは今回の改名にだけ効く。サイコロは選んだ文化で名前を出し、全体の既定は変わらない。\n・「全体の既定にもする」を入れたときだけ全体設定に書き込まれ、以後の小人はすべてその国になる。\n・通常表示の「各国混用」は毎回ランダムに一国を選ぶ。",
            "· 개명 창의 「문화」 버튼은 이번 개명에만 적용된다. 주사위는 고른 문화로 이름을 만들고 전역 기본값은 그대로다.\n· 「전역 기본값으로도 설정」을 체크해야 전역에 저장되고, 이후 모든 폰이 그 나라를 쓴다.\n· 평소 표시되는 「여러 국가 혼용」은 매번 무작위로 한 나라를 고른다.",
            "· The Culture button in the rename dialog affects that rename only: the dice use the culture you picked and the global default stays as it is.\n· Only ticking \"Also set as global default\" writes it globally, and every pawn generated afterwards uses that country.\n· \"Multi-country mix\" means one culture is drawn at random each time."
        };

        public static int LanguageIndex()
        {
            string lang = NameCultureEngine.CurrentLanguageFolder;
            if (string.IsNullOrEmpty(lang)) return 4;
            if (lang.StartsWith("ChineseTraditional", StringComparison.OrdinalIgnoreCase)) return 1;
            if (lang.StartsWith("Chinese", StringComparison.OrdinalIgnoreCase)) return 0;
            if (lang.StartsWith("Japanese", StringComparison.OrdinalIgnoreCase)) return 2;
            if (lang.StartsWith("Korean", StringComparison.OrdinalIgnoreCase)) return 3;
            return 4;
        }

        private static string Pick(string[] arr, string fallback)
        {
            if (arr == null) return fallback;
            int i = LanguageIndex();
            if (i >= 0 && i < arr.Length && !string.IsNullOrEmpty(arr[i])) return arr[i];
            return fallback;
        }

        public static string MixedLabel { get { return Pick(MixedLabels, "全国混用"); } }
        public static string PickerTitle { get { return Pick(PickerTitles, "Choose name culture"); } }
        public static string SearchHint { get { return Pick(SearchHints, "Search…"); } }
        public static string NoMatchText { get { return Pick(NoMatchTexts, "No matching culture"); } }
        public static string CloseText { get { return Pick(CloseTexts, "Close"); } }
        public static string ScopedNotice { get { return Pick(ScopedNotices, "Applies to this rename only."); } }
        public static string GlobalToggleLabel { get { return Pick(GlobalToggles, "Also set as global default"); } }
        public static string ScopedPrefix { get { return Pick(ScopedPrefixes, "This: "); } }
        public static string GlobalPrefix { get { return Pick(GlobalPrefixes, "Culture: "); } }
        public static string NotesTitle { get { return Pick(NotesTitles, "Notes"); } }
        public static string NotesBody { get { return Pick(NotesBodies, ""); } }

        public static string DisplayName(string id, NameCulture c)
        {
            string[] arr;
            if (!string.IsNullOrEmpty(id) && Names.TryGetValue(id, out arr) && arr != null)
            {
                int i = LanguageIndex();
                if (i >= 0 && i < arr.Length && !string.IsNullOrEmpty(arr[i])) return arr[i];
            }
            if (c != null && !string.IsNullOrEmpty(c.DisplayName)) return c.DisplayName;
            return id ?? "";
        }

        /// <summary>当前选择的一句话标签，给按钮和设置页用。</summary>
        public static string Label(string mode, string preferred)
        {
            if (mode != "single") return MixedLabel;
            NameCulture c = NameCultureDatabase.Get(preferred);
            string shown = DisplayName(preferred, c);
            return string.IsNullOrEmpty(shown) ? (preferred ?? "") : shown;
        }

        /// <summary>下拉顺序：四个常用文化置顶，其后按 id 排。</summary>
        public static List<string> OrderedIds()
        {
            List<string> ids = NameCultureEngine.UsableCultureIds();
            List<string> order = new List<string>();
            string[] pinned = { "chinese", "japanese", "korean", "english" };
            foreach (string p in pinned) if (ids.Contains(p)) order.Add(p);
            foreach (string id in ids) if (!order.Contains(id)) order.Add(id);
            return order;
        }

        public static string SettingsCategoryName
        {
            get
            {
                switch (LanguageIndex())
                {
                    case 1: return "名字文化";
                    case 2: return "名前文化";
                    case 3: return "이름 문화";
                    case 4: return "Name Culture";
                    default: return "名字文化";
                }
            }
        }
    }

    /// <summary>带搜索与滚动条的文化选择窗；设置页和游戏内改名对话框共用。</summary>
    public class Dialog_PickCulture : Window
    {
        private struct Row
        {
            public string Id;
            public string Label;
        }

        private readonly Action<string, bool> onPick;
        private readonly string notice;
        private readonly bool showGlobalToggle;
        private bool applyGlobally;
        private string search = string.Empty;
        private string current;
        private Vector2 scroll;

        /// <param name="current">当前选中的文化 id，"mixed" 表示全国混用。</param>
        /// <param name="notice">列表上方的一行提示；null 表示不显示。</param>
        /// <param name="showGlobalToggle">是否显示「同时设为全局默认」勾选框。</param>
        /// <param name="onPick">选中回调：文化 id + 是否同时写全局。</param>
        public Dialog_PickCulture(string current, string notice, bool showGlobalToggle, Action<string, bool> onPick)
        {
            this.current = string.IsNullOrEmpty(current) ? CultureCatalog.MixedId : current;
            this.notice = notice;
            this.showGlobalToggle = showGlobalToggle;
            this.onPick = onPick;
            forcePause = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
            onlyOneOfTypeAllowed = true;
            resizeable = false;
            doCloseX = false;
        }

        public override Vector2 InitialSize { get { return new Vector2(460f, 640f); } }

        public override void DoWindowContents(Rect inRect)
        {
            float y = inRect.y;

            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(inRect.x, y, inRect.width, 34f), CultureCatalog.PickerTitle);
            Text.Font = GameFont.Small;
            y += 38f;

            if (!string.IsNullOrEmpty(notice))
            {
                Text.Font = GameFont.Tiny;
                Color oldNotice = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.6f);
                Widgets.Label(new Rect(inRect.x, y, inRect.width, 22f), notice);
                GUI.color = oldNotice;
                Text.Font = GameFont.Small;
                y += 24f;
            }

            Rect searchRect = new Rect(inRect.x, y, inRect.width, 28f);
            GUI.SetNextControlName("MicvCultureSearchField");
            search = Widgets.TextField(searchRect, search);
            if (string.IsNullOrEmpty(search))
            {
                Color old = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.35f);
                Widgets.Label(new Rect(searchRect.x + 8f, searchRect.y, searchRect.width - 16f, searchRect.height), CultureCatalog.SearchHint);
                GUI.color = old;
            }
            y += 36f;

            float bottomBar = 36f;
            Rect outer = new Rect(inRect.x, y, inRect.width, inRect.yMax - y - bottomBar);
            List<Row> rows = BuildRows();

            if (rows.Count == 0)
            {
                Widgets.Label(new Rect(outer.x + 4f, outer.y + 6f, outer.width, 30f), CultureCatalog.NoMatchText);
            }
            else
            {
                float rowH = 30f;
                Rect view = new Rect(0f, 0f, outer.width - 18f, rows.Count * rowH + 4f);
                Widgets.BeginScrollView(outer, ref scroll, view);
                for (int i = 0; i < rows.Count; i++)
                {
                    Rect r = new Rect(0f, i * rowH, view.width, rowH - 2f);
                    bool selected = rows[i].Id == current;
                    if (Widgets.ButtonText(r, (selected ? "● " : "○ ") + rows[i].Label))
                    {
                        current = rows[i].Id;
                        if (onPick != null) onPick(rows[i].Id, applyGlobally);
                        Close();
                        return;
                    }
                }
                Widgets.EndScrollView();
            }

            float bottomY = inRect.yMax - 30f;
            if (showGlobalToggle)
            {
                Rect toggleRect = new Rect(inRect.x, bottomY, inRect.width - 130f, 30f);
                Widgets.CheckboxLabeled(toggleRect, CultureCatalog.GlobalToggleLabel, ref applyGlobally);
            }
            Rect closeRect = new Rect(inRect.xMax - 120f, bottomY, 120f, 30f);
            if (Widgets.ButtonText(closeRect, CultureCatalog.CloseText)) Close();
        }

        private List<Row> BuildRows()
        {
            string q = (search ?? string.Empty).Trim();
            List<Row> rows = new List<Row>();

            string mixed = CultureCatalog.MixedLabel;
            if (Matches(q, mixed) || Matches(q, CultureCatalog.MixedId))
                rows.Add(new Row { Id = CultureCatalog.MixedId, Label = mixed });

            foreach (string id in CultureCatalog.OrderedIds())
            {
                NameCulture c = NameCultureDatabase.Get(id);
                string shown = CultureCatalog.DisplayName(id, c);
                string english = c != null ? c.DisplayName : null;
                if (q.Length > 0 && !Matches(q, shown) && !Matches(q, id) && !Matches(q, english)) continue;
                rows.Add(new Row { Id = id, Label = shown });
            }
            return rows;
        }

        private static bool Matches(string query, string text)
        {
            if (string.IsNullOrEmpty(query)) return true;
            if (string.IsNullOrEmpty(text)) return false;
            return text.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }

    /// <summary>把改名对话框加宽，给「文化」按钮腾位置。</summary>
    [HarmonyPatch(typeof(Dialog_NamePawn), "DoWindowContents")]
    public static class Patch_DialogNamePawn_Widen
    {
        private const float ExtraWidth = 124f;
        private static readonly ConditionalWeakTable<object, object> widened = new ConditionalWeakTable<object, object>();

        /// <summary>当前正在绘制的改名对话框，供行内按钮取父窗口引用。</summary>
        internal static Dialog_NamePawn Current;

        private static bool Prepare()
        {
            if (AccessTools.Method(typeof(Dialog_NamePawn), "DoWindowContents") == null)
            {
                Bootstrap.Trace("找不到 Dialog_NamePawn.DoWindowContents，跳过窗口加宽");
                return false;
            }
            return true;
        }

        private static void Prefix(Dialog_NamePawn __instance)
        {
            Current = __instance;
        }

        private static void Postfix(Dialog_NamePawn __instance)
        {
            try
            {
                object dummy;
                if (widened.TryGetValue(__instance, out dummy)) return;
                Traverse tr = Traverse.Create(__instance);
                Vector2 size = tr.Field("size").GetValue<Vector2>();
                size.x += ExtraWidth;
                tr.Field("size").SetValue(size);
                widened.Add(__instance, new object());

                // 新开的改名窗口从全局默认开始，不继承上一次的临时选择
                NameCultureOverride.Reset();

                Bootstrap.Trace("改名窗口加宽 " + ExtraWidth + "px");
            }
            catch (Exception e) { Bootstrap.Trace("加宽改名窗口失败: " + e.Message); }
        }
    }

    /// <summary>
    /// 在改名对话框「名字」那一行的骰子按钮右边，插一个当前文化的按钮。
    /// 点它直接换文化，不用回模组设置页。
    /// </summary>
    [HarmonyPatch]
    public static class Patch_NameContext_CultureButton
    {
        private const float ButtonWidth = 120f;

        private static bool Prepare()
        {
            if (AccessTools.Method("Verse.Dialog_NamePawn+NameContext:MakeRow") == null)
            {
                Bootstrap.Trace("找不到 Dialog_NamePawn+NameContext:MakeRow，改名窗口不加文化按钮");
                return false;
            }
            return true;
        }

        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method("Verse.Dialog_NamePawn+NameContext:MakeRow");
        }

        private static void Postfix(object __instance, object[] __args)
        {
            try
            {
                if (__instance == null || __args == null || __args.Length < 5) return;

                Traverse tr = Traverse.Create(__instance);
                int nameIndex = tr.Field("nameIndex").GetValue<int>();
                string textboxName = tr.Field("textboxName").GetValue<string>();
                bool editable = tr.Field("editable").GetValue<bool>();
                if (!editable || nameIndex != 0 || textboxName != "FirstName") return;

                object divObj = __args[4];
                if (divObj == null) return;

                RectDivider divider = (RectDivider)divObj;
                Rect rect = divider.NewCol(ButtonWidth);

                string fallback = ChineseNamesSettings.SnapshotLabel();
                bool scoped = NameCultureOverride.HasValue;
                string prefix = scoped ? CultureCatalog.ScopedPrefix : CultureCatalog.GlobalPrefix;
                string label = NameCultureOverride.Label(fallback);

                if (Widgets.ButtonText(rect, prefix + label))
                {
                    Dialog_NamePawn dialog = Patch_DialogNamePawn_Widen.Current;
                    string start = NameCultureOverride.Current ?? ChineseNamesSettings.CurrentId();

                    Find.WindowStack.Add(new Dialog_PickCulture(
                        start,
                        CultureCatalog.ScopedNotice,
                        true,
                        delegate(string id, bool globalDefault)
                        {
                            NameCultureOverride.Set(dialog, id);
                            if (globalDefault && ChineseNamesMod.Settings != null)
                                ChineseNamesMod.Settings.ApplyCulture(id);
                        }));
                }
            }
            catch (Exception e) { Bootstrap.Trace("改名窗口文化按钮异常: " + e.Message); }
        }
    }
}
