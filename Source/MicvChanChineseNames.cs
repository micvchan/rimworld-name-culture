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
        /// <summary>"mixed" = 全国混用；"single" = 固定某个文化</summary>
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

        /// <summary>设置页里点「选择名字文化」：这里改的是全局默认。</summary>
        internal void OpenPicker()
        {
            string cur = cultureMode == "single" ? preferredCulture : CultureCatalog.MixedId;
            Find.WindowStack.Add(new Dialog_PickCulture(cur, null, false, delegate(string id, bool globalDefault)
            {
                ApplyCulture(id);
            }));
        }

        /// <summary>游戏内改名对话框里点「文化」：直接改全局设置，骰子立刻换那一国的名字。</summary>
        internal static void OpenPickerFromGame()
        {
            ChineseNamesSettings s = ChineseNamesMod.Settings;
            if (s != null) s.OpenPicker();
        }

        /// <summary>当前选择的一句标签，给按钮用。</summary>
        internal static string SnapshotLabel()
        {
            ChineseNamesSettings s = ChineseNamesMod.Settings;
            if (s == null) return CultureCatalog.MixedLabel;
            return CultureCatalog.Label(s.cultureMode, s.preferredCulture);
        }

        /// <summary>当前全局默认的文化 id，"mixed" 表示混合。</summary>
        internal static string CurrentId()
        {
            ChineseNamesSettings s = ChineseNamesMod.Settings;
            if (s == null) return CultureCatalog.MixedId;
            if (s.cultureMode == "single" && !string.IsNullOrEmpty(s.preferredCulture)) return s.preferredCulture;
            return CultureCatalog.MixedId;
        }

        internal void ApplyCulture(string id)
        {
            if (id == CultureCatalog.MixedId)
            {
                cultureMode = "mixed";
            }
            else
            {
                cultureMode = "single";
                preferredCulture = id;
            }
            try { Write(); } catch { }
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
            return CultureCatalog.SettingsCategoryName;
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
                if (list.ButtonText("选择名字文化（可搜索、可滚动，共 "
                        + (NameCultureEngine.UsableCultureIds().Count + 1) + " 项）"))
                    Settings.OpenPicker();
                list.Label("「全国混用」= 每次随机一个文化；点具体国家 = 骰子固定出那一国的名字。"
                    + "\n游戏里给小人改名时，骰子右边也有同一个按钮，不用回这里。");
            }

            list.GapLine();
            Text.Font = GameFont.Tiny;
            Color noteColor = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.72f);
            list.Label(CultureCatalog.NotesTitle);
            list.Label(CultureCatalog.NotesBody);
            GUI.color = noteColor;
            Text.Font = GameFont.Small;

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

        private static string CultureLabel()
        {
            if (Settings == null) return CultureCatalog.MixedLabel;
            return CultureCatalog.Label(Settings.cultureMode, Settings.preferredCulture);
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
