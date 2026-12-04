using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace MicvChanChineseNames
{
    /// <summary>
    /// 按文化池生成名字：先挑一个文化，再从同一个文化池里取姓和名，
    /// 所以不会出现日文名配英文姓这种混搭。
    /// </summary>
    public static class NameCultureEngine
    {
        /// <summary>本次调用已经由文化引擎出过名字，后续音译 Postfix 要跳过。</summary>
        [ThreadStatic]
        public static bool JustGenerated;
        public static string CurrentLanguageFolder
        {
            get
            {
                try
                {
                    if (LanguageDatabase.activeLanguage != null && !string.IsNullOrEmpty(LanguageDatabase.activeLanguage.folderName))
                        return LanguageDatabase.activeLanguage.folderName;
                }
                catch { }
                return "English";
            }
        }

        public static List<string> UsableCultureIds()
        {
            List<string> ids = new List<string>();
            foreach (NameCulture c in NameCultureDatabase.All)
                if (c.IsUsable) ids.Add(c.Id);
            return ids;
        }

        public static NameCulture PickCulture()
        {
            // 改名对话框里临时选的文化：只对当前这次改名生效，不读全局设置
            string scoped = NameCultureOverride.Current;
            if (!string.IsNullOrEmpty(scoped))
            {
                if (scoped != NameCultureOverride.MixedId)
                {
                    NameCulture only = NameCultureDatabase.Get(scoped);
                    if (only != null && only.IsUsable) return only;
                }
                return PickRandomCulture();
            }

            ChineseNamesSettings s = ChineseNamesMod.Settings;
            string mode = s != null ? s.cultureMode : "mixed";
            if (mode == "single" && s != null)
            {
                NameCulture fixedC = NameCultureDatabase.Get(s.preferredCulture);
                if (fixedC != null && fixedC.IsUsable) return fixedC;
            }

            return PickRandomCulture();
        }

        private static NameCulture PickRandomCulture()
        {
            List<NameCulture> pool = new List<NameCulture>();
            foreach (NameCulture c in NameCultureDatabase.All) if (c.IsUsable) pool.Add(c);
            if (pool.Count == 0) return null;

            // 混合模式：按权重抽样（默认等权，后续可按派系细化）
            int total = 0;
            foreach (NameCulture c in pool) total += Math.Max(1, WeightOf(c));
            int roll = Rand.Range(0, total);
            foreach (NameCulture c in pool)
            {
                roll -= Math.Max(1, WeightOf(c));
                if (roll < 0) return c;
            }
            return pool[pool.Count - 1];
        }

        private static int WeightOf(NameCulture c)
        {
            return 1;
        }

        private static NameEntry PickEntry(List<NameEntry> list)
        {
            return list[Rand.Range(0, list.Count)];
        }

        /// <summary>生成一个名字。forcedLastName 非空时优先尊重调用方指定的姓。</summary>
        public static Name BuildName(Gender gender, string forcedLastName, string langFolder)
        {
            NameCulture c = PickCulture();
            if (c == null) return null;

            List<NameEntry> firstPool;
            if (gender == Gender.Female && c.FirstFemale.Count > 0) firstPool = c.FirstFemale;
            else if (gender == Gender.Male && c.FirstMale.Count > 0) firstPool = c.FirstMale;
            else if (c.FirstUnisex.Count > 0) firstPool = c.FirstUnisex;
            else if (c.FirstMale.Count > 0) firstPool = c.FirstMale;
            else firstPool = c.FirstFemale;

            NameEntry first = PickEntry(firstPool);
            NameEntry last = string.IsNullOrEmpty(forcedLastName) ? PickEntry(c.Last) : new NameEntry(forcedLastName, forcedLastName);

            string f = NameRenderer.Render(first, c, langFolder);
            string l = NameRenderer.Render(last, c, langFolder);
            if (string.IsNullOrEmpty(f)) f = "Unnamed";
            if (string.IsNullOrEmpty(l)) return new NameTriple(f, f, "");
            return new NameTriple(f, f, l);
        }
    }

    /// <summary>
    /// 改名对话框里的临时文化：只对当前这一次改名生效，不写进全局设置。
    /// 窗口一关就失效（靠 WindowStack 里还在不在来判断）。
    /// </summary>
    public static class NameCultureOverride
    {
        public const string MixedId = "mixed";

        private static Window owner;
        private static string cultureId;

        public static void Set(Window window, string id)
        {
            owner = window;
            cultureId = string.IsNullOrEmpty(id) ? null : id;
        }

        public static void Reset()
        {
            owner = null;
            cultureId = null;
        }

        /// <summary>当前有效的临时文化；null 表示没有，按全局设置走。</summary>
        public static string Current
        {
            get
            {
                if (owner == null || string.IsNullOrEmpty(cultureId)) return null;
                try
                {
                    if (Find.WindowStack == null || Find.WindowStack.Windows == null
                        || !Find.WindowStack.Windows.Contains(owner))
                    {
                        owner = null;
                        cultureId = null;
                        return null;
                    }
                }
                catch
                {
                    owner = null;
                    cultureId = null;
                    return null;
                }
                return cultureId;
            }
        }

        public static bool HasValue
        {
            get { return !string.IsNullOrEmpty(Current); }
        }

        public static string Label(string fallback)
        {
            string id = Current;
            if (string.IsNullOrEmpty(id)) return fallback;
            if (id == MixedId) return CultureCatalog.MixedLabel;
            return CultureCatalog.DisplayName(id, NameCultureDatabase.Get(id));
        }
    }
}
