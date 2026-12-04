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
            // 其他文化暂用罗马字（谚文音译尚未覆盖）
            return string.IsNullOrEmpty(e.Roman) ? e.Native : e.Roman;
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
    }
}
