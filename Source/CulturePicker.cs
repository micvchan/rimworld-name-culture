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

        private static readonly string[] MixedLabels    = { "全球混合",   "全球混合",   "世界中ミックス", "전 세계 혼합", "World mix" };
        private static readonly string[] PickerTitles   = { "选择名字文化", "選擇名字文化", "名前文化を選ぶ", "이름 문화 선택", "Choose name culture" };
        private static readonly string[] SearchHints    = { "搜索国家 / 文化…", "搜尋國家 / 文化…", "国・文化を検索…", "국가 / 문화 검색…", "Search country / culture…" };
        private static readonly string[] NoMatchTexts   = { "没有匹配的文化", "沒有匹配的文化", "一致する文化がない", "일치하는 문화 없음", "No matching culture" };
        private static readonly string[] CloseTexts     = { "关闭",       "關閉",       "閉じる",         "닫기",         "Close" };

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

        public static string MixedLabel { get { return Pick(MixedLabels, "全球混合"); } }
        public static string PickerTitle { get { return Pick(PickerTitles, "Choose name culture"); } }
        public static string SearchHint { get { return Pick(SearchHints, "Search…"); } }
        public static string NoMatchText { get { return Pick(NoMatchTexts, "No matching culture"); } }
        public static string CloseText { get { return Pick(CloseTexts, "Close"); } }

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

        private readonly Action<string> onPick;
        private string search = string.Empty;
        private string current;
        private Vector2 scroll;

        public Dialog_PickCulture(string current, Action<string> onPick)
        {
            this.current = string.IsNullOrEmpty(current) ? CultureCatalog.MixedId : current;
            this.onPick = onPick;
            forcePause = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
            onlyOneOfTypeAllowed = true;
            resizeable = false;
            doCloseX = false;
        }

        public override Vector2 InitialSize { get { return new Vector2(440f, 620f); } }

        public override void DoWindowContents(Rect inRect)
        {
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(inRect.x, inRect.y, inRect.width, 34f), CultureCatalog.PickerTitle);
            Text.Font = GameFont.Small;

            Rect searchRect = new Rect(inRect.x, inRect.y + 40f, inRect.width, 28f);
            GUI.SetNextControlName("MicvCultureSearchField");
            search = Widgets.TextField(searchRect, search);
            if (string.IsNullOrEmpty(search))
            {
                Color old = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.35f);
                Widgets.Label(new Rect(searchRect.x + 8f, searchRect.y, searchRect.width - 16f, searchRect.height), CultureCatalog.SearchHint);
                GUI.color = old;
            }

            float bottomBar = 36f;
            Rect outer = new Rect(inRect.x, searchRect.yMax + 8f, inRect.width, inRect.yMax - searchRect.yMax - 8f - bottomBar);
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
                        if (onPick != null) onPick(rows[i].Id);
                        Close();
                        return;
                    }
                }
                Widgets.EndScrollView();
            }

            Rect closeRect = new Rect(inRect.xMax - 120f, inRect.yMax - 30f, 120f, 30f);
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

        private static bool Prepare()
        {
            if (AccessTools.Method(typeof(Dialog_NamePawn), "DoWindowContents") == null)
            {
                Bootstrap.Trace("找不到 Dialog_NamePawn.DoWindowContents，跳过窗口加宽");
                return false;
            }
            return true;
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
        private const float ButtonWidth = 112f;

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

                string label = ChineseNamesSettings.SnapshotLabel();
                if (Widgets.ButtonText(rect, "文化：" + label))
                {
                    ChineseNamesSettings.OpenPickerFromGame();
                }
            }
            catch (Exception e) { Bootstrap.Trace("改名窗口文化按钮异常: " + e.Message); }
        }
    }
}
