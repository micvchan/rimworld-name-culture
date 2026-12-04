using System;
using System.Collections.Generic;
using System.Text;

namespace MicvChanChineseNames
{
    /// <summary>
    /// 把一条名字按“当前游戏语言”渲染出来。
    /// 规则：名字用哪个文化池是结构决定的（姓与名永远同池），这里只决定用哪套文字写出来。
    /// </summary>
    public static class NameRenderer
    {
        public static string Render(NameEntry e, NameCulture culture, string langFolder)
        {
            if (string.IsNullOrEmpty(e.Native)) return "";
            string lang = langFolder ?? "English";

            if (lang.StartsWith("Chinese", StringComparison.OrdinalIgnoreCase))
                return ToChinese(e, culture);

            if (lang.StartsWith("Japanese", StringComparison.OrdinalIgnoreCase))
                return ToJapanese(e, culture);

            if (lang.StartsWith("Korean", StringComparison.OrdinalIgnoreCase))
                return ToKorean(e, culture);

            // 其他语言（含英语、法语、德语、俄语…）：能读写法就用写法，否则用罗马字
            return string.IsNullOrEmpty(e.Roman) ? e.Native : e.Roman;
        }

        private static string ToChinese(NameEntry e, NameCulture c)
        {
            // 本来就是汉字/假名：中文读者能读，原样保留
            if (IsHanOrKana(e.Native)) return e.Native;
            // 拉丁名字：走现有读音音译（Frankie → 弗兰基）
            if (Transliterator.HasLatinLetter(e.Native)) return Transliterator.Translate(e.Native);
            if (Transliterator.HasLatinLetter(e.Roman)) return Transliterator.Translate(e.Roman);
            return e.Native;
        }

        private static string ToJapanese(NameEntry e, NameCulture c)
        {
            if (c.Script == NameScriptKind.Japanese || c.Script == NameScriptKind.Han) return e.Native;
            if (IsHanOrKana(e.Native)) return e.Native;
            string src = Transliterator.HasLatinLetter(e.Roman) ? e.Roman : (Transliterator.HasLatinLetter(e.Native) ? e.Native : null);
            if (string.IsNullOrEmpty(src)) return e.Native;
            return RomanToKatakana(src);
        }

        private static string ToKorean(NameEntry e, NameCulture c)
        {
            if (c.Script == NameScriptKind.Hangul) return e.Native;
            if (IsHangul(e.Native)) return e.Native;
            string src = Transliterator.HasLatinLetter(e.Roman) ? e.Roman : (Transliterator.HasLatinLetter(e.Native) ? e.Native : null);
            if (string.IsNullOrEmpty(src)) return e.Native;
            return RomanToHangul(src);
        }

        public static bool IsHangul(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            bool any = false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (char.IsWhiteSpace(ch) || ch == '\'' || ch == '·' || ch == '-') continue;
                if (ch < '\uAC00' || ch > '\uD7A3') return false;
                any = true;
            }
            return any;
        }

        public static bool IsHanOrKana(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            bool any = false;
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                if (char.IsWhiteSpace(ch) || ch == '\'' || ch == '·') continue;
                bool han = (ch >= '\u4E00' && ch <= '\u9FFF') || (ch >= '\u3400' && ch <= '\u4DBF');
                bool kana = (ch >= '\u3040' && ch <= '\u30FF');
                if (!han && !kana) return false;
                any = true;
            }
            return any;
        }

        // ───────────── 罗马字 → 片假名 ─────────────

        private static readonly string[,] KanaTable =
        {
            {"kya","キャ"},{"kyu","キュ"},{"kyo","キョ"},{"gya","ギャ"},{"gyu","ギュ"},{"gyo","ギョ"},
            {"sha","シャ"},{"shu","シュ"},{"sho","ショ"},{"sya","シャ"},{"syu","シュ"},{"syo","ショ"},
            {"cha","チャ"},{"chu","チュ"},{"cho","チョ"},{"tya","チャ"},{"tyu","チュ"},{"tyo","チョ"},
            {"nya","ニャ"},{"nyu","ニュ"},{"nyo","ニョ"},{"hya","ヒャ"},{"hyu","ヒュ"},{"hyo","ヒョ"},
            {"bya","ビャ"},{"byu","ビュ"},{"byo","ビョ"},{"pya","ピャ"},{"pyu","ピュ"},{"pyo","ピョ"},
            {"mya","ミャ"},{"myu","ミュ"},{"myo","ミョ"},{"rya","リャ"},{"ryu","リュ"},{"ryo","リョ"},
            {"ja","ジャ"},{"ju","ジュ"},{"jo","ジョ"},{"je","ジェ"},{"ji","ジ"},
            {"shi","シ"},{"chi","チ"},{"tsu","ツ"},{"she","シェ"},{"che","チェ"},{"tsa","ツァ"},
            {"ka","カ"},{"ki","キ"},{"ku","ク"},{"ke","ケ"},{"ko","コ"},
            {"ga","ガ"},{"gi","ギ"},{"gu","グ"},{"ge","ゲ"},{"go","ゴ"},
            {"sa","サ"},{"si","シ"},{"su","ス"},{"se","セ"},{"so","ソ"},
            {"za","ザ"},{"zi","ジ"},{"zu","ズ"},{"ze","ゼ"},{"zo","ゾ"},
            {"ta","タ"},{"ti","チ"},{"tu","ツ"},{"te","テ"},{"to","ト"},
            {"da","ダ"},{"di","ディ"},{"du","ドゥ"},{"de","デ"},{"do","ド"},
            {"na","ナ"},{"ni","ニ"},{"nu","ヌ"},{"ne","ネ"},{"no","ノ"},
            {"ha","ハ"},{"hi","ヒ"},{"hu","フ"},{"he","ヘ"},{"ho","ホ"},
            {"fa","ファ"},{"fi","フィ"},{"fu","フ"},{"fe","フェ"},{"fo","フォ"},
            {"ba","バ"},{"bi","ビ"},{"bu","ブ"},{"be","ベ"},{"bo","ボ"},
            {"pa","パ"},{"pi","ピ"},{"pu","プ"},{"pe","ペ"},{"po","ポ"},
            {"ma","マ"},{"mi","ミ"},{"mu","ム"},{"me","メ"},{"mo","モ"},
            {"ya","ヤ"},{"yu","ユ"},{"yo","ヨ"},
            {"ra","ラ"},{"ri","リ"},{"ru","ル"},{"re","レ"},{"ro","ロ"},
            {"la","ラ"},{"li","リ"},{"lu","ル"},{"le","レ"},{"lo","ロ"},
            {"wa","ワ"},{"wi","ウィ"},{"we","ウェ"},{"wo","ヲ"},
            {"va","ヴァ"},{"vi","ヴィ"},{"vu","ヴ"},{"ve","ヴェ"},{"vo","ヴォ"},
            {"a","ア"},{"i","イ"},{"u","ウ"},{"e","エ"},{"o","オ"},
            {"n","ン"},{"m","ム"}
        };

        /// <summary>把拉丁拼写按读音转成片假名。质量够名字用，不做严格正字法。</summary>
        public static string RomanToKatakana(string roman)
        {
            if (string.IsNullOrEmpty(roman)) return roman;
            string s = roman.ToLowerInvariant();
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < s.Length)
            {
                char ch = s[i];
                if (!(ch >= 'a' && ch <= 'z'))
                {
                    if (ch == ' ' || ch == '-' || ch == '\'') { sb.Append('・'); i++; continue; }
                    i++;
                    continue;
                }
                // 促音：相同辅音连写（kk / tt / pp / ss）
                if (i + 1 < s.Length && s[i] == s[i + 1] && IsConsonant(s[i]) && s[i] != 'n')
                {
                    sb.Append('ッ');
                    i++;
                    continue;
                }
                bool matched = false;
                for (int len = 3; len >= 1; len--)
                {
                    if (i + len > s.Length) continue;
                    string key = s.Substring(i, len);
                    if (key == "n" && i + 1 < s.Length && IsConsonant(s[i + 1]) && s[i + 1] != 'y')
                    {
                        sb.Append('ン');
                        i += 1;
                        matched = true;
                        break;
                    }
                    string kana = Lookup(key);
                    if (kana != null)
                    {
                        sb.Append(kana);
                        i += len;
                        matched = true;
                        break;
                    }
                }
                if (!matched) i++;
            }
            return sb.ToString();
        }

        private static bool IsConsonant(char c)
        {
            return "bcdfghjklmnpqrstvwxyz".IndexOf(c) >= 0;
        }

        private static string Lookup(string key)
        {
            for (int i = 0; i < KanaTable.GetLength(0); i++)
                if (KanaTable[i, 0] == key) return KanaTable[i, 1];
            return null;
        }

        // ───────────── 罗马字 → 谚文（近似音译，按韩语外来语惯例简化） ─────────────

        private static readonly string[,] HangulInitial2 =
        {
            {"ch","ㅊ"},{"sh","ㅅ"},{"th","ㅅ"},{"ph","ㅍ"},{"wh","ㅎ"},
            {"gh","ㄱ"},{"ck","ㄱ"},{"qu","ㅋ"},{"kn","ㄴ"},{"wr","ㄹ"},{"ps","ㅅ"}
        };

        private static int Initial1(char c)
        {
            switch (c)
            {
                case 'b': return 7;
                case 'c': return 15;
                case 'd': return 3;
                case 'f': return 17;
                case 'g': return 0;
                case 'h': return 18;
                case 'j': return 12;
                case 'k': return 15;
                case 'l': return 5;
                case 'm': return 6;
                case 'n': return 2;
                case 'p': return 17;
                case 'q': return 15;
                case 'r': return 5;
                case 's': return 9;
                case 't': return 16;
                case 'v': return 7;
                case 'x': return 15;
                case 'z': return 12;
                default: return -1;
            }
        }

        private static int Initial2(string two)
        {
            for (int i = 0; i < HangulInitial2.GetLength(0); i++)
                if (HangulInitial2[i, 0] == two)
                {
                    switch (HangulInitial2[i, 1])
                    {
                        case "ㅊ": return 14;
                        case "ㅅ": return 9;
                        case "ㅍ": return 17;
                        case "ㅎ": return 18;
                        case "ㄱ": return 0;
                        case "ㅋ": return 15;
                        case "ㄴ": return 4;
                        case "ㄹ": return 5;
                    }
                }
            return -1;
        }

        private static int VowelIndex(string v)
        {
            switch (v)
            {
                case "yeo": return 6;
                case "yae": return 3;
                case "ya": return 2;
                case "ye": return 7;
                case "yo": return 12;
                case "yu": return 17;
                case "yi": return 20;
                case "ae": return 1;
                case "ai": return 1;
                case "ay": return 1;
                case "au": return 8;
                case "ee": return 20;
                case "ea": return 20;
                case "ei": return 5;
                case "eu": return 18;
                case "eo": return 4;
                case "ew": return 13;
                case "oa": return 8;
                case "oe": return 11;
                case "oi": return 11;
                case "oo": return 13;
                case "ou": return 13;
                case "ow": return 13;
                case "ua": return 9;
                case "ue": return 15;
                case "ui": return 19;
                case "uo": return 14;
                case "uu": return 13;
                case "wa": return 9;
                case "we": return 15;
                case "wi": return 16;
                case "wo": return 14;
                case "wu": return 13;
                case "a": return 0;
                case "e": return 5;
                case "i": return 20;
                case "o": return 8;
                case "u": return 13;
                case "y": return 20;
                default: return -1;
            }
        }

        private static int Coda(char c)
        {
            switch (c)
            {
                case 'b': case 'f': case 'p': case 'v': return 17;
                case 'c': case 's': case 'x': return 19;
                case 'd': case 't': return 7;
                case 'g': case 'k': case 'q': return 1;
                case 'h': return 27;
                case 'j': case 'z': return 22;
                case 'l': case 'r': return 8;
                case 'm': return 16;
                case 'n': return 4;
                default: return 0;
            }
        }

        private static bool IsVowelLetter(char c)
        {
            return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u' || c == 'y' || c == 'w';
        }

        private static char Compose(int initial, int medial, int coda)
        {
            if (initial < 0) initial = 11;
            if (medial < 0) medial = 0;
            if (coda < 0) coda = 0;
            int code = 0xAC00 + (initial * 21 + medial) * 28 + coda;
            return (char)code;
        }

        /// <summary>把拉丁拼写按读音近似转成谚文。够名字用，不做严格外来语正字法。</summary>
        public static string RomanToHangul(string roman)
        {
            if (string.IsNullOrEmpty(roman)) return roman;
            string s = roman.ToLowerInvariant();
            StringBuilder sb = new StringBuilder();
            int i = 0;

            while (i < s.Length)
            {
                char ch = s[i];
                if (ch == ' ' || ch == '-' || ch == '\'')
                {
                    if (ch == ' ' && sb.Length > 0 && sb[sb.Length - 1] != ' ') sb.Append(' ');
                    i++;
                    continue;
                }
                if (!(ch >= 'a' && ch <= 'z')) { i++; continue; }

                int initial = -1;
                int consume = 0;
                if (i + 1 < s.Length)
                {
                    int two = Initial2(s.Substring(i, 2));
                    if (two >= 0) { initial = two; consume = 2; }
                }
                if (initial < 0 && ch != 'w' && ch != 'y')
                {
                    int one = Initial1(ch);
                    if (one >= 0) { initial = one; consume = 1; }
                }
                if (initial < 0) { initial = 11; consume = 0; }
                else if (consume == 2 && i + 2 < s.Length && !IsVowelLetter(s[i + 2]))
                {
                    initial = Initial1(ch);
                    consume = 1;
                }

                int j = i + consume;
                int medial = -1;
                int vlen = 0;
                for (int len = 3; len >= 1; len--)
                {
                    if (j + len > s.Length) continue;
                    int m = VowelIndex(s.Substring(j, len));
                    if (m >= 0) { medial = m; vlen = len; break; }
                }
                if (medial < 0)
                {
                    i = i + (consume > 0 ? consume : 1);
                    continue;
                }
                j += vlen;

                int coda = 0;
                char codaChar = '\0';
                if (j < s.Length && IsConsonant(s[j]) && s[j] != 'w' && s[j] != 'y')
                {
                    bool vowelAfter = false;
                    for (int k = j + 1; k < s.Length && k <= j + 1; k++)
                    {
                        if (IsVowelLetter(s[k])) { vowelAfter = true; break; }
                        if (!IsConsonant(s[k])) break;
                    }
                    if (!vowelAfter)
                    {
                        coda = Coda(s[j]);
                        codaChar = s[j];
                        j++;
                    }
                }

                if (codaChar == 'r' && j >= s.Length && (medial == 5 || medial == 8 || medial == 0))
                {
                    medial = 4;
                    coda = 0;
                }

                sb.Append(Compose(initial, medial, coda));
                i = j;
            }

            return sb.ToString().Trim();
        }
    }
}
