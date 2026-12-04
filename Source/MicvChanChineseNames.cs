using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace MicvChanChineseNames
{
    // ─────────────────────────── 设置 ───────────────────────────

    public class ChineseNamesSettings : ModSettings
    {
        // 旧版：按读音把名字写成汉字
        public bool convertGenerated;
        public bool convertExisting = true;
        public bool undoLegacy = true;

        // 新版：按文化池生成名字（姓与名同文化），文字随游戏语言
        public bool useCultureEngine = true;
        /// <summary>"mixed" = 全球混合；"single" = 固定某个文化</summary>
        public string cultureMode = "mixed";
        public string preferredCulture = "japanese";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref convertGenerated, "convertGenerated", false);
            Scribe_Values.Look(ref convertExisting, "convertExisting", true);
            Scribe_Values.Look(ref undoLegacy, "undoLegacy", true);
            Scribe_Values.Look(ref useCultureEngine, "useCultureEngine", true);
            Scribe_Values.Look(ref cultureMode, "cultureMode", "mixed");
            Scribe_Values.Look(ref preferredCulture, "preferredCulture", "japanese");
        }
    }

    public class ChineseNamesMod : Mod
    {
        public static ChineseNamesSettings Settings;

        public ChineseNamesMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<ChineseNamesSettings>();
            try
            {
                if (!string.IsNullOrEmpty(content.RootDir))
                    NameCultureDatabase.EnsureLoaded(content.RootDir);
                else
                    Log.Warning(Bootstrap.Prefix + "取不到模组目录，文化名字库未载入");
            }
            catch (Exception e) { Log.Error(Bootstrap.Prefix + "载入文化名字库失败: " + e); }
            Log.Message(Bootstrap.Prefix + "设置已载入");
        }

        public override string SettingsCategory()
        {
            switch (CultureNameIndex())
            {
                case 1: return "名字文化";
                case 2: return "名前文化";
                case 3: return "이름 문화";
                case 4: return "Name Culture";
                default: return "名字文化";
            }
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Listing_Standard list = new Listing_Standard();
            list.Begin(inRect);

            list.CheckboxLabeled("按文化生成名字（姓与名同文化）", ref Settings.useCultureEngine,
                "每个小人先抽一个文化，姓和名都从同一个文化池取，不会出现日文名配英文姓。"
                + "\n名字用哪种文字写，跟着游戏语言走：中文界面写汉字，日文界面写日文，英文界面写拉丁字母。");

            if (Settings.useCultureEngine)
            {
                list.Label("骰子（随机名按钮）用哪个文化的名字：" + CultureLabel());
                if (list.ButtonText(showCultureList ? "收起文化清单 ▲" : "选择名字文化 ▼（共 "
                        + (NameCultureEngine.UsableCultureIds().Count + 1) + " 项）"))
                    showCultureList = !showCultureList;
                if (showCultureList) DrawCultureList(list, inRect.width - 16f);
                list.Label("「全球混合」= 每次随机一个文化；点具体国家 = 骰子固定出那一国的名字。");
            }

            list.GapLine();
            list.Label("兼容模式（旧的读音音译，默认关闭）：");
            list.CheckboxLabeled("新生成的小人：名字按读音写成汉字", ref Settings.convertGenerated,
                "仅当上面的文化引擎关闭时生效：Frankie → 弗兰基、Ayaka → 绫香。");
            list.CheckboxLabeled("载入存档时：把仍是英文名的小人按读音音译", ref Settings.convertExisting,
                "只处理玩家殖民地的小人，只动含拉丁字母的名字；每处改动记录到 _State\\chinese_translit.log。");
            list.CheckboxLabeled("把上一版误改成的中国名换回音译名", ref Settings.undoLegacy,
                "读取 _State\\chinese_rename.log 里的旧名对照，把「江世杰」这类换成「克里斯托夫」这类。");

            list.GapLine();
            list.Label("当前语言下会写成：" + PreviewText());
            list.End();
        }

        private static bool showCultureList;

        /// <summary>文化 id → 显示名：[0]简中 [1]繁中 [2]日文 [3]韩文 [4]英文。缺项时回落到 NameCultures/*.txt 的 name=。</summary>
        private static readonly Dictionary<string, string[]> CultureNames = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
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

        private static int CultureNameIndex()
        {
            string lang = NameCultureEngine.CurrentLanguageFolder;
            if (string.IsNullOrEmpty(lang)) return 4;
            if (lang.StartsWith("ChineseTraditional", StringComparison.OrdinalIgnoreCase)) return 1;
            if (lang.StartsWith("Chinese", StringComparison.OrdinalIgnoreCase)) return 0;
            if (lang.StartsWith("Japanese", StringComparison.OrdinalIgnoreCase)) return 2;
            if (lang.StartsWith("Korean", StringComparison.OrdinalIgnoreCase)) return 3;
            return 4;
        }

        private static string CultureDisplayName(string id, NameCulture c)
        {
            string[] names;
            if (!string.IsNullOrEmpty(id) && CultureNames.TryGetValue(id, out names) && names != null)
            {
                int i = CultureNameIndex();
                if (i >= 0 && i < names.Length && !string.IsNullOrEmpty(names[i])) return names[i];
            }
            if (c != null && !string.IsNullOrEmpty(c.DisplayName)) return c.DisplayName;
            return id;
        }

        private static string CultureLabel()
        {
            if (Settings == null) return "全球混合";
            if (Settings.cultureMode != "single") return "全球混合";
            NameCulture c = NameCultureDatabase.Get(Settings.preferredCulture);
            string shown = CultureDisplayName(Settings.preferredCulture, c);
            return string.IsNullOrEmpty(shown) ? Settings.preferredCulture : shown;
        }

        /// <summary>文化清单：一次列出全部国家，直接点选，不用循环切换。</summary>
        private static void DrawCultureList(Listing_Standard list, float width)
        {
            List<string> ids = NameCultureEngine.UsableCultureIds();
            List<string> order = new List<string>();
            string[] pinned = { "chinese", "japanese", "korean", "english" };
            foreach (string p in pinned) if (ids.Contains(p)) order.Add(p);
            foreach (string id in ids) if (!order.Contains(id)) order.Add(id);

            int total = order.Count + 1;                       // 首位是「全球混合」
            int cols = Mathf.Clamp(Mathf.FloorToInt(width / 150f), 2, 6);
            int rows = Mathf.CeilToInt(total / (float)cols);
            float rowH = Text.LineHeight + 4f;
            Rect area = list.GetRect(rows * rowH + 4f);
            float colW = (area.width - 4f) / cols;

            for (int i = 0; i < total; i++)
            {
                Rect r = new Rect(area.x + (i % cols) * colW, area.y + (i / cols) * rowH, colW - 4f, rowH - 2f);
                bool isMixed = i == 0;
                string id = isMixed ? "mixed" : order[i - 1];
                bool selected = isMixed ? Settings.cultureMode != "single"
                                        : (Settings.cultureMode == "single" && Settings.preferredCulture == id);
                string label = isMixed ? "全球混合" : CultureDisplayName(id, NameCultureDatabase.Get(id));

                if (Widgets.ButtonText(r, (selected ? "● " : "○ ") + label))
                {
                    if (isMixed) Settings.cultureMode = "mixed";
                    else { Settings.cultureMode = "single"; Settings.preferredCulture = id; }
                }
            }
        }

        private static string PreviewText()
        {
            try
            {
                Name sample = NameCultureEngine.BuildName(Gender.Male, null, NameCultureEngine.CurrentLanguageFolder);
                Name sampleF = NameCultureEngine.BuildName(Gender.Female, null, NameCultureEngine.CurrentLanguageFolder);
                if (sample == null) return "（文化名字库未载入）";
                return sample.ToStringFull.Trim() + " / " + sampleF.ToStringFull.Trim();
            }
            catch (Exception e) { return "（生成示例失败：" + e.Message + "）"; }
        }
    }

    // ─────────────────────────── 名字转换 ───────────────────────────

    public static class NameConverter
    {
        private static Dictionary<string, string> legacyMap;

        /// <summary>读上一版留下的对照表：新中文名 → 原始英文名。</summary>
        private static void EnsureLegacyMap()
        {
            if (legacyMap != null) return;
            legacyMap = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                string path = @"E:\RimWorld\_State\chinese_rename.log";
                if (!File.Exists(path)) return;
                foreach (string raw in File.ReadAllLines(path))
                {
                    string line = raw.TrimEnd();
                    if (line.Length == 0 || line.StartsWith("===")) continue;
                    string[] cols = line.Split('\t');
                    if (cols.Length < 5) continue;
                    string oldName = cols[2].Trim();
                    string newName = cols[4].Trim();
                    if (oldName.Length == 0 || newName.Length == 0) continue;
                    if (!Transliterator.HasLatinLetter(oldName)) continue;
                    if (!legacyMap.ContainsKey(newName)) legacyMap[newName] = oldName;
                }
                Bootstrap.Trace("旧名对照表载入 " + legacyMap.Count + " 条");
            }
            catch (Exception e) { Bootstrap.Trace("读取旧名对照表失败: " + e.Message); }
        }

        private static bool TryLegacy(string current, out string latinOriginal)
        {
            latinOriginal = null;
            if (ChineseNamesMod.Settings != null && !ChineseNamesMod.Settings.undoLegacy) return false;
            EnsureLegacyMap();
            return legacyMap != null && legacyMap.TryGetValue(current.Trim(), out latinOriginal);
        }

        public static Name Convert(Name name)
        {
            if (name == null) return null;

            NameTriple triple = name as NameTriple;
            if (triple != null) return ConvertTriple(triple);

            NameSingle single = name as NameSingle;
            if (single != null)
            {
                if (Transliterator.HasLatinLetter(single.Name))
                    return new NameSingle(Transliterator.Translate(single.Name));
                string oldLatin;
                if (TryLegacy(single.Name, out oldLatin))
                    return new NameSingle(Transliterator.Translate(oldLatin));
                return name;
            }
            return name;
        }

        private static Name ConvertTriple(NameTriple t)
        {
            string first = t.First ?? "";
            string nick = t.Nick;
            string last = t.Last ?? "";

            bool firstLatin = Transliterator.HasLatinLetter(first);
            bool nickLatin = Transliterator.HasLatinLetter(nick);
            bool lastLatin = Transliterator.HasLatinLetter(last);

            // 整名已经是汉字：可能上一版误改过，试对照表换回原始英文名再音译
            if (!firstLatin && !nickLatin && !lastLatin)
            {
                string display = t.ToStringFull.Trim();
                string oldLatin;
                if (TryLegacy(display, out oldLatin))
                {
                    string han = Transliterator.Translate(oldLatin);
                    Name rebuilt = new NameTriple(han, han, "");
                    Bootstrap.Trace("旧名回退: \"" + display + "\" → \"" + oldLatin + "\" → \"" + rebuilt.ToStringFull.Trim() + "\"");
                    return rebuilt;
                }
                return t;
            }

            string newFirst = firstLatin ? Transliterator.Translate(first) : first;
            string newLast = lastLatin ? Transliterator.Translate(last) : last;

            // 没姓时昵称放不进这个结构（会多出一对空引号），只留名
            if (string.IsNullOrEmpty(newLast))
            {
                string only = newFirst.Length > 0 ? newFirst : (nickLatin ? Transliterator.Translate(nick) : "");
                if (string.IsNullOrEmpty(only)) only = "无名";
                return new NameTriple(only, only, "");
            }

            // 保留昵称：殖民者列表的短名取 Nick，显示「弗兰基」比「弗朗切斯科」好读
            string newNick = null;
            if (nickLatin)
            {
                newNick = Transliterator.Translate(nick);
                if (string.IsNullOrEmpty(newNick)) newNick = null;
            }
            if (string.IsNullOrEmpty(newNick) || newNick == newFirst)
                return new NameTriple(newFirst, newFirst, newLast); // ToStringFull 走简式：「名 姓」
            return new NameTriple(newFirst, newNick, newLast);      // 「名 '昵称' 姓」
        }
    }

    // ─────────────────────────── 补丁 ───────────────────────────

    /// <summary>文化引擎：在名字生成的最上游直接产出一个「姓与名同文化」的名字。</summary>
    [HarmonyPatch]
    public static class Patch_GeneratePawnName_Culture
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PawnBioAndNameGenerator), "GeneratePawnName");
        }

        private static bool Prefix(Pawn __0, ref Name __result, object[] __args)
        {
            try
            {
                if (__0 == null || __0.RaceProps == null || !__0.RaceProps.Humanlike) return true;
                if (ChineseNamesMod.Settings == null || !ChineseNamesMod.Settings.useCultureEngine) return true;

                string forced = null;
                if (__args != null && __args.Length >= 3 && __args[2] is string) forced = (string)__args[2];

                Name made = NameCultureEngine.BuildName(__0.gender, forced, NameCultureEngine.CurrentLanguageFolder);
                if (made == null) return true;

                __result = made;
                NameCultureEngine.JustGenerated = true;
                Bootstrap.Trace("文化名: " + made.ToStringFull.Trim() + "  lang=" + NameCultureEngine.CurrentLanguageFolder);
                return false;
            }
            catch (Exception e)
            {
                Bootstrap.Trace("GeneratePawnName 前置异常: " + e);
                return true;
            }
        }
    }

    /// <summary>所有「生成一个小人名字」的最高层入口；捏人界面的骰子按钮最终也走这里。</summary>
    [HarmonyPatch]
    public static class Patch_GeneratePawnName
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PawnBioAndNameGenerator), "GeneratePawnName");
        }

        private static void Postfix(Pawn __0, ref Name __result)
        {
            try
            {
                if (NameCultureEngine.JustGenerated) { NameCultureEngine.JustGenerated = false; return; }
                if (__0 == null || __0.RaceProps == null || !__0.RaceProps.Humanlike) return;
                if (ChineseNamesMod.Settings != null && !ChineseNamesMod.Settings.convertGenerated) return;
                Name before = __result;
                __result = NameConverter.Convert(__result);
                if (before != null && __result != null && before.ToStringFull != __result.ToStringFull)
                    Bootstrap.Trace("生成名: \"" + before.ToStringFull.Trim() + "\" → \"" + __result.ToStringFull.Trim() + "\"");
            }
            catch (Exception e) { Bootstrap.Trace("GeneratePawnName 后置异常: " + e); }
        }
    }

    /// <summary>规则包解析出名字的实际位置，覆盖不经过 GeneratePawnName 的调用方。</summary>
    [HarmonyPatch]
    public static class Patch_GenerateFullPawnName
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PawnBioAndNameGenerator), "GenerateFullPawnName");
        }

        private static void Postfix(ThingDef __0, ref Name __result)
        {
            try
            {
                if (__0 == null || __0.race == null || !__0.race.Humanlike) return;
                if (ChineseNamesMod.Settings != null && !ChineseNamesMod.Settings.convertGenerated) return;
                if (ChineseNamesMod.Settings != null && ChineseNamesMod.Settings.useCultureEngine) return;
                __result = NameConverter.Convert(__result);
            }
            catch (Exception e) { Bootstrap.Trace("GenerateFullPawnName 后置异常: " + e); }
        }
    }

    /// <summary>固定背景（PawnBio）自带英文名时会绕过生成器，这里兜一层。</summary>
    [HarmonyPatch]
    public static class Patch_GiveAppropriateBioAndNameTo
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PawnBioAndNameGenerator), "GiveAppropriateBioAndNameTo");
        }

        private static void Postfix(Pawn __0)
        {
            try
            {
                if (__0 == null || __0.RaceProps == null || !__0.RaceProps.Humanlike) return;
                if (ChineseNamesMod.Settings != null && !ChineseNamesMod.Settings.convertGenerated) return;
                if (ChineseNamesMod.Settings != null && ChineseNamesMod.Settings.useCultureEngine) return;
                Name cur = __0.Name;
                if (cur == null) return;
                Name next = NameConverter.Convert(cur);
                if (next == null || next == cur) return;
                if (next.ToStringFull == cur.ToStringFull) return;
                Bootstrap.Trace("背景名: \"" + cur.ToStringFull.Trim() + "\" → \"" + next.ToStringFull.Trim() + "\"");
                __0.Name = next;
            }
            catch (Exception e) { Bootstrap.Trace("GiveAppropriateBioAndNameTo 后置异常: " + e); }
        }
    }

    /// <summary>读档完成后，把玩家殖民地里仍是英文名的小人按读音音译。</summary>
    [HarmonyPatch]
    public static class Patch_Game_FinalizeInit
    {
        private static System.Reflection.MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Game), "FinalizeInit");
        }

        private static void Postfix()
        {
            try
            {
                if (Current.Game == null) return;
                if (ChineseNamesMod.Settings != null && !ChineseNamesMod.Settings.convertExisting) return;
                // 文化引擎开启时，只在中文界面下才把老存档的拉丁名改写成汉字，日/英文界面保持原样
                if (ChineseNamesMod.Settings != null && ChineseNamesMod.Settings.useCultureEngine
                    && !NameCultureEngine.CurrentLanguageFolder.StartsWith("Chinese", StringComparison.OrdinalIgnoreCase)) return;
                LongEventHandler.ExecuteWhenFinished(RenameExistingPlayerPawns);
            }
            catch (Exception e) { Bootstrap.Trace("FinalizeInit 后置异常: " + e); }
        }

        private static void RenameExistingPlayerPawns()
        {
            try
            {
                if (Current.Game == null || Find.Maps == null) return;
                if (Faction.OfPlayer == null) return;
                List<string> lines = new List<string>();
                int changed = 0;
                foreach (Map map in Find.Maps)
                {
                    if (map == null || map.mapPawns == null) continue;
                    foreach (Pawn p in map.mapPawns.AllPawns)
                    {
                        if (p == null || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                        if (p.Faction != Faction.OfPlayer) continue;
                        Name cur = p.Name;
                        if (cur == null) continue;
                        try
                        {
                            Name next = NameConverter.Convert(cur);
                            if (next == null || next.ToStringFull == cur.ToStringFull) continue;
                            lines.Add(map.Index + "\t" + (p.ThingID ?? "?") + "\t" + cur.ToStringFull.Trim()
                                + "\t=>\t" + next.ToStringFull.Trim());
                            p.Name = next;
                            changed++;
                        }
                        catch (Exception ex) { Bootstrap.Trace("单人音译失败 " + (p.ThingID ?? "?") + ": " + ex.Message); }
                    }
                }
                if (changed > 0 && lines.Count > 0)
                {
                    try
                    {
                        File.AppendAllText(@"E:\RimWorld\_State\chinese_translit.log",
                            "=== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + lines.Count + " 条" + Environment.NewLine
                            + string.Join(Environment.NewLine, lines.ToArray()) + Environment.NewLine);
                    }
                    catch { }
                }
                Bootstrap.Trace("存量音译完成: " + changed + " 人");
                if (changed > 0)
                {
                    Log.Message(Bootstrap.Prefix + "已按读音音译 " + changed + " 名小人（记录见 chinese_translit.log）");
                }
            }
            catch (Exception e) { Bootstrap.Trace("存量音译异常: " + e); }
        }
    }

    // ─────────────────────────── 启动 ───────────────────────────

    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        public const string Prefix = "[MICVCHAN 中文人名] ";
        public static readonly Harmony HarmonyInst = new Harmony("local.micvchan.chinesenames");

        public static void Trace(string msg)
        {
            try
            {
                File.AppendAllText(@"E:\RimWorld\_State\chinese_names.log",
                    DateTime.Now.ToString("HH:mm:ss.fff") + "  " + msg + Environment.NewLine);
            }
            catch { }
        }

        static Bootstrap()
        {
            try
            {
                HarmonyInst.PatchAll(typeof(Bootstrap).Assembly);
                // 先摸一下音译引擎，表有问题会在这里就报出来，而不是等生成第一个小人时
                Transliterator.Translate("Test Name");
                Trace("Harmony 补丁已应用（读音音译版 v2）");
                Log.Message(Prefix + "人名音译补丁已加载");
            }
            catch (Exception e)
            {
                Log.Error(Prefix + "打补丁失败: " + e);
                Trace("打补丁失败: " + e);
            }
        }
    }
}
