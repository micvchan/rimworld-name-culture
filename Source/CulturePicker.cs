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
    /// 文化目录：显示名跟着游戏语言走，覆盖游戏支持的 11 种语言。
    /// 模组设置页和游戏内的「改名」对话框共用这里的文案，避免两边不一致。
    /// </summary>
    public static class CultureCatalog
    {
        public const string MixedId = "mixed";

        /// <summary>
        /// 文化 id → 显示名。
        /// 每一行 11 列，顺序与 UiText 一致：简中 繁中 日 韩 英 法 德 西 波 葡(巴) 俄。
        /// 缺项回落到 NameCultures/*.txt 的 name=。
        /// </summary>
        private static readonly Dictionary<string, string[]> Names = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "arabic",     new[] { "阿拉伯", "阿拉伯", "アラビア", "아랍", "Arabic", "arabe", "arabisch", "árabe", "arabski", "árabe", "арабский" } },
            { "brazilian",  new[] { "巴西", "巴西", "ブラジル", "브라질", "Brazilian", "brésilien", "brasilianisch", "brasileño", "brazylijski", "brasileiro", "бразильский" } },
            { "chinese",    new[] { "中国", "中國", "中国", "중국", "Chinese", "chinois", "chinesisch", "chino", "chiński", "chinês", "китайский" } },
            { "czech",      new[] { "捷克", "捷克", "チェコ", "체코", "Czech", "tchèque", "tschechisch", "checo", "czeski", "tcheco", "чешский" } },
            { "dutch",      new[] { "荷兰", "荷蘭", "オランダ", "네덜란드", "Dutch", "néerlandais", "niederländisch", "neerlandés", "holenderski", "holandês", "нидерландский" } },
            { "english",    new[] { "英格兰", "英格蘭", "イングランド", "잉글랜드", "English", "anglais", "englisch", "inglés", "angielski", "inglês", "английский" } },
            { "filipino",   new[] { "菲律宾", "菲律賓", "フィリピン", "필리핀", "Filipino", "philippin", "philippinisch", "filipino", "filipiński", "filipino", "филиппинский" } },
            { "finnish",    new[] { "芬兰", "芬蘭", "フィンランド", "핀란드", "Finnish", "finnois", "finnisch", "finlandés", "fiński", "finlandês", "финский" } },
            { "french",     new[] { "法国", "法國", "フランス", "프랑스", "French", "français", "französisch", "francés", "francuski", "francês", "французский" } },
            { "german",     new[] { "德国", "德國", "ドイツ", "독일", "German", "allemand", "deutsch", "alemán", "niemiecki", "alemão", "немецкий" } },
            { "greek",      new[] { "希腊", "希臘", "ギリシャ", "그리스", "Greek", "grec", "griechisch", "griego", "grecki", "grego", "греческий" } },
            { "hebrew",     new[] { "希伯来", "希伯來", "ヘブライ", "히브리", "Hebrew", "hébreu", "hebräisch", "hebreo", "hebrajski", "hebraico", "иврит" } },
            { "hungarian",  new[] { "匈牙利", "匈牙利", "ハンガリー", "헝가리", "Hungarian", "hongrois", "ungarisch", "húngaro", "węgierski", "húngaro", "венгерский" } },
            { "indian",     new[] { "印度", "印度", "インド", "인도", "Indian", "indien", "indisch", "indio", "indyjski", "indiano", "индийский" } },
            { "indonesian", new[] { "印尼", "印尼", "インドネシア", "인도네시아", "Indonesian", "indonésien", "indonesisch", "indonesio", "indonezyjski", "indonésio", "индонезийский" } },
            { "italian",    new[] { "意大利", "義大利", "イタリア", "이탈리아", "Italian", "italien", "italienisch", "italiano", "włoski", "italiano", "итальянский" } },
            { "japanese",   new[] { "日本", "日本", "日本", "일본", "Japanese", "japonais", "japanisch", "japonés", "japoński", "japonês", "японский" } },
            { "korean",     new[] { "韩国", "韓國", "韓国", "한국", "Korean", "coréen", "koreanisch", "coreano", "koreański", "coreano", "корейский" } },
            { "mongolian",  new[] { "蒙古", "蒙古", "モンゴル", "몽골", "Mongolian", "mongol", "mongolisch", "mongol", "mongolski", "mongol", "монгольский" } },
            { "nordic",     new[] { "北欧", "北歐", "北欧", "북유럽", "Nordic", "nordique", "nordisch", "nórdico", "nordycki", "nórdico", "скандинавский" } },
            { "persian",    new[] { "波斯", "波斯", "ペルシャ", "페르시아", "Persian", "persan", "persisch", "persa", "perski", "persa", "персидский" } },
            { "polish",     new[] { "波兰", "波蘭", "ポーランド", "폴란드", "Polish", "polonais", "polnisch", "polaco", "polski", "polonês", "польский" } },
            { "portuguese", new[] { "葡萄牙", "葡萄牙", "ポルトガル", "포르투갈", "Portuguese", "portugais", "portugiesisch", "portugués", "portugalski", "português", "португальский" } },
            { "romanian",   new[] { "罗马尼亚", "羅馬尼亞", "ルーマニア", "루마니아", "Romanian", "roumain", "rumänisch", "rumano", "rumuński", "romeno", "румынский" } },
            { "russian",    new[] { "俄罗斯", "俄羅斯", "ロシア", "러시아", "Russian", "russe", "russisch", "ruso", "rosyjski", "russo", "русский" } },
            { "spanish",    new[] { "西班牙", "西班牙", "スペイン", "스페인", "Spanish", "espagnol", "spanisch", "español", "hiszpański", "espanhol", "испанский" } },
            { "swahili",    new[] { "斯瓦希里", "史瓦希利", "スワヒリ", "스와힐리", "Swahili", "swahili", "Swahili", "suajili", "suahili", "suaíli", "суахили" } },
            { "thai",       new[] { "泰国", "泰國", "タイ", "태국", "Thai", "thaï", "thailändisch", "tailandés", "tajski", "tailandês", "тайский" } },
            { "turkish",    new[] { "土耳其", "土耳其", "トルコ", "터키", "Turkish", "turc", "türkisch", "turco", "turecki", "turco", "турецкий" } },
            { "ukrainian",  new[] { "乌克兰", "烏克蘭", "ウクライナ", "우크라이나", "Ukrainian", "ukrainien", "ukrainisch", "ucraniano", "ukraiński", "ucraniano", "украинский" } },
            { "vietnamese", new[] { "越南", "越南", "ベトナム", "베트남", "Vietnamese", "vietnamien", "vietnamesisch", "vietnamita", "wietnamski", "vietnamita", "вьетнамский" } },
            { "yoruba",     new[] { "约鲁巴", "約魯巴", "ヨルバ", "요루바", "Yoruba", "yoruba", "Yoruba", "yoruba", "joruba", "iorubá", "йоруба" } }
        };

        public static int LanguageIndex()
        {
            return UiText.LanguageIndex();
        }

        public static string MixedLabel { get { return UiText.T("picker.mixed"); } }
        public static string PickerTitle { get { return UiText.T("picker.title"); } }
        public static string SearchHint { get { return UiText.T("picker.search"); } }
        public static string NoMatchText { get { return UiText.T("picker.nomatch"); } }
        public static string CloseText { get { return UiText.T("picker.close"); } }
        public static string ScopedNotice { get { return UiText.T("picker.scopedNotice"); } }
        public static string GlobalToggleLabel { get { return UiText.T("picker.globalToggle"); } }
        public static string ScopedPrefix { get { return UiText.T("picker.scopedPrefix"); } }
        public static string GlobalPrefix { get { return UiText.T("picker.globalPrefix"); } }

        public static string DisplayName(string id, NameCulture c)
        {
            string[] arr;
            if (!string.IsNullOrEmpty(id) && Names.TryGetValue(id, out arr) && arr != null)
            {
                int i = LanguageIndex();
                if (i >= 0 && i < arr.Length && !string.IsNullOrEmpty(arr[i])) return arr[i];
                if (arr.Length > UiText.En && !string.IsNullOrEmpty(arr[UiText.En])) return arr[UiText.En];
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

        public static string SettingsCategoryName { get { return UiText.T("category"); } }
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
