using System;
using System.Collections.Generic;
using System.Text;
using MicvChanChineseNames;

namespace TranslitTest
{
    /// <summary>文化名字库自测：不启动游戏，直接跑数据与渲染规则。</summary>
    internal static class CultureTest
    {
        private static readonly Random Rng = new Random(20261204);

        public static int Run(string modRoot)
        {
            Console.OutputEncoding = Encoding.UTF8;
            NameCultureDatabase.Log = Console.WriteLine;
            NameCultureDatabase.EnsureLoaded(modRoot);

            Console.WriteLine();
            Console.WriteLine("=== 文化库载入 ===");
            Console.WriteLine("文化数 = " + NameCultureDatabase.All.Count);
            int fail = 0;

            foreach (NameCulture c in NameCultureDatabase.All)
            {
                bool ok = c.IsUsable;
                Console.WriteLine(string.Format("  {0,-10} {1,-10} script={2,-11} 姓{3,3} 男{4,3} 女{5,3} {6}",
                    c.Id, c.DisplayName, c.Script, c.Last.Count, c.FirstMale.Count, c.FirstFemale.Count, ok ? "OK" : "缺失"));
                if (!ok) fail++;
            }
            if (NameCultureDatabase.All.Count < 20) fail++;

            string[] langs = { "ChineseSimplified", "ChineseTraditional", "Japanese", "Korean", "English" };
            foreach (string lang in langs)
            {
                Console.WriteLine();
                Console.WriteLine("=== 语言 " + lang + " ===");
                for (int i = 0; i < 6; i++)
                {
                    NameCulture c = NameCultureDatabase.All[Rng.Next(NameCultureDatabase.All.Count)];
                    bool female = i % 2 == 1;
                    List<NameEntry> pool = female && c.FirstFemale.Count > 0 ? c.FirstFemale : c.FirstMale;
                    NameEntry f = pool[Rng.Next(pool.Count)];
                    NameEntry l = c.Last[Rng.Next(c.Last.Count)];
                    string fn = NameRenderer.Render(f, c, lang);
                    string ln = NameRenderer.Render(l, c, lang);
                    string full = c.GivenFirst ? fn + " " + ln : ln + " " + fn;
                    Console.WriteLine(string.Format("  {0,-10} {1}", c.Id, full));

                    string bad = Check(lang, c, fn, ln);
                    if (bad != null) { Console.WriteLine("    !! " + bad); fail++; }
                }
            }

            Console.WriteLine();
            Console.WriteLine("=== 韩文音译样本 ===");
            foreach (string n in new[] { "Daniel", "Wilson", "Jennifer", "Christina", "Maximilian", "Weber", "Nguyen", "Ibrahim", "Yusuf", "Sofia", "Anders", "Dmitry", "Ren", "Sato" })
                Console.WriteLine("  " + n.PadRight(12) + " -> " + NameRenderer.RomanToHangul(n));

            Console.WriteLine();
            Console.WriteLine(fail == 0 ? "自测通过" : "自测失败 " + fail + " 项");
            return fail == 0 ? 0 : 1;
        }

        /// <summary>检查输出文字是否和所选语言一致。</summary>
        private static string Check(string lang, NameCulture c, string first, string last)
        {
            if (string.IsNullOrEmpty(first) || string.IsNullOrEmpty(last)) return "有空名字";

            if (lang.StartsWith("Chinese"))
            {
                if (HasLatin(first) || HasLatin(last)) return "中文界面出现拉丁字母";
            }
            else if (lang == "Japanese")
            {
                // 日文界面：日/中文化应是汉字，其他文化应是片假名（至少含一个假名）
                if (c.Script != NameScriptKind.Han && c.Script != NameScriptKind.Japanese)
                {
                    if (!HasKana(first) && !HasKana(last)) return "日文界面外国名没有假名: " + first + " " + last;
                }
                if (HasLatin(first) || HasLatin(last)) return "日文界面出现拉丁字母";
            }
            else if (lang == "English")
            {
                if (HasHanOrKana(first) || HasHanOrKana(last)) return "英文界面出现汉字/假名";
            }
            else if (lang == "Korean")
            {
                if (c.Script != NameScriptKind.Hangul && !HasHangul(first) && !HasHangul(last))
                    return "韩文界面外国名没有谚文: " + first + " " + last;
            }
            return null;
        }

        private static bool HasHangul(string s)
        {
            foreach (char ch in s) if (ch >= '\uAC00' && ch <= '\uD7A3') return true;
            return false;
        }

        private static bool HasLatin(string s)
        {
            foreach (char ch in s) if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z')) return true;
            return false;
        }

        private static bool HasKana(string s)
        {
            foreach (char ch in s) if (ch >= '\u3040' && ch <= '\u30FF') return true;
            return false;
        }

        private static bool HasHanOrKana(string s)
        {
            foreach (char ch in s)
                if ((ch >= '\u4E00' && ch <= '\u9FFF') || (ch >= '\u3040' && ch <= '\u30FF')) return true;
            return false;
        }
    }
}
