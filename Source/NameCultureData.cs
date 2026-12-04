using System;
using System.Collections.Generic;
using System.IO;

namespace MicvChanChineseNames
{
    /// <summary>名字原本使用的文字系统。决定“换个语言显示时”怎么转写。</summary>
    public enum NameScriptKind
    {
        Han,        // 汉字（中/日共用）
        Japanese,   // 日文（汉字+假名混写，中文语言下直接显示汉字）
        Hangul,     // 谚文
        Latin,      // 拉丁字母
        Cyrillic,   // 西里尔
        Arabic,     // 阿拉伯字母
        Devanagari  // 天城文
    }

    /// <summary>一条名字，同时保留原生写法与罗马字。罗马字用于拉丁语言显示和转写输入。</summary>
    public struct NameEntry
    {
        public string Native;
        public string Roman;

        public NameEntry(string native, string roman)
        {
            Native = native;
            Roman = string.IsNullOrEmpty(roman) ? native : roman;
        }
    }

    /// <summary>一个文化/族裔的名字池。姓与名必须取自同一个池，保证不会日名配英姓。</summary>
    public class NameCulture
    {
        public string Id;
        public string DisplayName;
        public NameScriptKind Script = NameScriptKind.Latin;
        /// <summary>true = 名前在前（日/韩/西式），false = 姓在前（中/越式）。只影响拼装顺序。</summary>
        public bool GivenFirst = true;

        public readonly List<NameEntry> Last = new List<NameEntry>();
        public readonly List<NameEntry> FirstMale = new List<NameEntry>();
        public readonly List<NameEntry> FirstFemale = new List<NameEntry>();
        public readonly List<NameEntry> FirstUnisex = new List<NameEntry>();

        public bool IsUsable
        {
            get { return Last.Count > 0 && (FirstMale.Count > 0 || FirstFemale.Count > 0 || FirstUnisex.Count > 0); }
        }
    }

    /// <summary>
    /// 从模组目录 NameCultures/*.txt 读文化定义。
    /// 每行 key=value，值里可用 | 分隔“原生写法|罗马字”。
    /// </summary>
    public static class NameCultureDatabase
    {
        public const string FolderName = "NameCultures";

        /// <summary>日志出口；游戏里指向 Bootstrap.Trace，单元测试里写控制台。</summary>
        public static Action<string> Log;

        public static void Trace(string msg)
        {
            Action<string> log = Log;
            if (log != null) { try { log(msg); } catch { } }
        }

        public static readonly List<NameCulture> All = new List<NameCulture>();
        private static readonly Dictionary<string, NameCulture> byId = new Dictionary<string, NameCulture>(StringComparer.OrdinalIgnoreCase);
        private static bool loaded;

        public static NameCulture Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            NameCulture c;
            return byId.TryGetValue(id, out c) ? c : null;
        }

        public static void EnsureLoaded(string modRoot)
        {
            if (loaded) return;
            loaded = true;
            try
            {
                if (string.IsNullOrEmpty(modRoot)) return;
                string dir = Path.Combine(modRoot, FolderName);
                if (!Directory.Exists(dir))
                {
                    Trace("名字文化目录不存在: " + dir);
                    return;
                }
                string[] files = Directory.GetFiles(dir, "*.txt", SearchOption.TopDirectoryOnly);
                Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                foreach (string file in files)
                {
                    try { ParseFile(file); }
                    catch (Exception e) { Trace("解析文化文件失败 " + Path.GetFileName(file) + ": " + e.Message); }
                }
                Trace("名字文化载入 " + All.Count + " 个（" + string.Join(",", All.ConvertAll(c => c.Id).ToArray()) + "）");
            }
            catch (Exception e) { Trace("载入名字文化异常: " + e); }
        }

        private static void ParseFile(string path)
        {
            NameCulture cur = null;
            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim().TrimStart('\uFEFF');
                if (line.Length == 0 || line[0] == '#') continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                string val = line.Substring(eq + 1).Trim();
                if (val.Length == 0) continue;

                if (key == "id")
                {
                    cur = new NameCulture { Id = val };
                    NameCulture exist;
                    if (byId.TryGetValue(val, out exist)) { cur = exist; continue; }
                    byId[val] = cur;
                    All.Add(cur);
                    continue;
                }
                if (cur == null) continue;

                switch (key)
                {
                    case "name": cur.DisplayName = val; break;
                    case "script": cur.Script = ParseScript(val); break;
                    case "order": cur.GivenFirst = !val.Equals("family-first", StringComparison.OrdinalIgnoreCase); break;
                    case "last": cur.Last.Add(ParseEntry(val)); break;
                    case "firstmale": case "male": cur.FirstMale.Add(ParseEntry(val)); break;
                    case "firstfemale": case "female": cur.FirstFemale.Add(ParseEntry(val)); break;
                    case "firstunisex": case "unisex": cur.FirstUnisex.Add(ParseEntry(val)); break;
                }
            }
        }

        private static NameEntry ParseEntry(string val)
        {
            int bar = val.IndexOf('|');
            if (bar < 0) return new NameEntry(val.Trim(), val.Trim());
            string native = val.Substring(0, bar).Trim();
            string roman = val.Substring(bar + 1).Trim();
            return new NameEntry(native, roman);
        }

        private static NameScriptKind ParseScript(string v)
        {
            switch (v.Trim().ToLowerInvariant())
            {
                case "han": return NameScriptKind.Han;
                case "japanese": case "kana": return NameScriptKind.Japanese;
                case "hangul": case "korean": return NameScriptKind.Hangul;
                case "cyrillic": return NameScriptKind.Cyrillic;
                case "arabic": return NameScriptKind.Arabic;
                case "devanagari": return NameScriptKind.Devanagari;
                default: return NameScriptKind.Latin;
            }
        }
    }
}
