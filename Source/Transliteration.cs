using System;
using System.Collections.Generic;
using System.Text;

namespace MicvChanChineseNames
{
    /// <summary>名字原本的命名风格。决定用哪张汉字表去写它的读音。</summary>
    public enum NameScript
    {
        Latin,
        Japanese
    }

    /// <summary>
    /// 把拉丁字母的人名按「原本的读音」写成汉字，保留原族裔风格：
    /// 英文/西文名走西文音译（Frankie → 弗兰基），日文罗马字名走日式汉字（Ayaka → 绫香）。
    /// 只做读音转写，不改姓氏制度、不套百家姓。
    /// </summary>
    public static class Transliterator
    {
        public static bool HasLatinLetter(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) return true;
            }
            return false;
        }

        /// <summary>整段音译。按空格分段，每段各自判断语种。已含汉字/无拉丁字母的段原样保留。</summary>
        public static string Translate(string latinName)
        {
            if (string.IsNullOrWhiteSpace(latinName)) return latinName;

            string cleaned = Clean(latinName);
            if (cleaned.Length == 0) return latinName;

            string whole;
            if (TryWhole(cleaned, out whole)) return whole;

            string[] parts = cleaned.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return latinName;

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < parts.Length; i++)
            {
                if (i > 0) sb.Append(' ');
                sb.Append(TranslateWord(parts[i]));
            }
            return sb.ToString();
        }

        /// <summary>单个名字词的音译，并回传使用的风格（日志用）。</summary>
        public static string TranslateWord(string word, out NameScript script)
        {
            string s = Clean(word).Replace(" ", "").ToLowerInvariant();
            if (s.Length == 0) { script = NameScript.Latin; return word; }

            string v;
            if (JapaneseWhole.TryGetValue(s, out v)) { script = NameScript.Japanese; return v; }
            if (LatinWhole.TryGetValue(s, out v)) { script = NameScript.Latin; return v; }

            if (LooksJapanese(s))
            {
                script = NameScript.Japanese;
                return Render(s, JapaneseSyllables);
            }

            script = NameScript.Latin;
            return Render(s, LatinSyllables);
        }

        private static string TranslateWord(string word)
        {
            NameScript unused;
            return TranslateWord(word, out unused);
        }

        private static bool TryWhole(string s, out string han)
        {
            string key = s.Replace(" ", "").ToLowerInvariant();
            if (JapaneseWhole.TryGetValue(key, out han)) return true;
            if (LatinWhole.TryGetValue(key, out han)) return true;
            // 多段名字整体也查一次（"Spring Plum Purple" 这种）
            han = null;
            return false;
        }

        /// <summary>去掉撇号/句点，连字符当作分隔；压缩空白。</summary>
        private static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            StringBuilder sb = new StringBuilder(s.Length);
            bool lastSpace = true;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\'' || c == '\u2019' || c == '.' || c == ',') continue;
                if (c == '-' || c == '\u2010' || c == '\u2011')
                {
                    if (!lastSpace) { sb.Append(' '); lastSpace = true; }
                    continue;
                }
                if (char.IsWhiteSpace(c))
                {
                    if (!lastSpace) { sb.Append(' '); lastSpace = true; }
                    continue;
                }
                sb.Append(c);
                lastSpace = false;
            }
            return sb.ToString().Trim();
        }

        // ───────────── 日文罗马字：合法性判定 ─────────────

        private static readonly HashSet<string> JaDetect = new HashSet<string>(StringComparer.Ordinal)
        {
            "a","i","u","e","o",
            "ka","ki","ku","ke","ko","kya","kyu","kyo",
            "ga","gi","gu","ge","go","gya","gyu","gyo",
            "sa","shi","su","se","so","sha","shu","sho",
            "za","ji","zu","ze","zo","ja","ju","jo",
            "ta","chi","tsu","te","to","cha","chu","cho","che",
            "da","de","do",
            "na","ni","nu","ne","no","n",
            "ha","hi","fu","he","ho","hya","hyu","hyo",
            "ba","bi","bu","be","bo","bya","byu","byo",
            "pa","pi","pu","pe","po","pya","pyu","pyo",
            "ma","mi","mu","me","mo","mya","myu","myo",
            "ya","yu","yo",
            "ra","ri","ru","re","ro","rya","ryu","ryo",
            "wa","wo"
        };

        /// <summary>能否被日语罗马字音节完整切分。能，就当作日式名字用日式汉字写。</summary>
        public static bool LooksJapanese(string w)
        {
            if (w == null) return false;
            string s = w.ToLowerInvariant();
            if (s.Length < 2 || s.Length > 11) return false;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == 'l' || c == 'v' || c == 'x' || c == 'q') return false;
            }
            int n = s.Length;
            bool[] ok = new bool[n + 1];
            ok[0] = true;
            int syllables = 0;
            int[] count = new int[n + 1];
            for (int i = 0; i < n; i++)
            {
                if (!ok[i]) continue;
                // 故意不支持促音（kk/tt/pp/ss）：名字里极少见，
                // 放开反而会把 Johansson、Hassan 这类西文名错判成日文。
                for (int len = 3; len >= 1; len--)
                {
                    if (i + len > n) continue;
                    if (!JaDetect.Contains(s.Substring(i, len))) continue;
                    if (!ok[i + len] || count[i + len] > count[i] + 1)
                    {
                        ok[i + len] = true;
                        count[i + len] = count[i] + 1;
                    }
                }
            }
            syllables = count[n];
            return ok[n] && syllables >= 2 && syllables <= 6;
        }

        // ───────────── 渲染：最长匹配 ─────────────

        private static string Render(string word, Dictionary<string, string> table)
        {
            StringBuilder sb = new StringBuilder();
            int i = 0;
            while (i < word.Length)
            {
                string hit = null;
                int max = Math.Min(4, word.Length - i);
                for (int len = max; len >= 1; len--)
                {
                    string key = word.Substring(i, len);
                    if (table.ContainsKey(key)) { hit = key; break; }
                }
                if (hit != null)
                {
                    sb.Append(table[hit]);
                    i += hit.Length;
                }
                else
                {
                    i++; // 无法映射的字符（罕见外来符号）直接跳过，宁可少一个音也不要乱码
                }
            }
            return sb.Length == 0 ? word : sb.ToString();
        }

        // ───────────── 日式汉字表 ─────────────

        private static readonly Dictionary<string, string> JapaneseWhole =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // 常见日本名（整名优先，保证字形自然）
            {"ayaka","绫香"},{"ayano","绫乃"},{"ayumi","步美"},{"akira","明"},{"akiko","明子"},
            {"atsuko","敦子"},{"atsushi","敦"},{"chihiro","千寻"},{"chiyo","千代"},{"daisuke","大辅"},
            {"emi","惠美"},{"erika","绘里香"},{"eri","绘里"},{"fumiko","文子"},{"haruka","春香"},
            {"haruko","春子"},{"haruto","阳斗"},{"hana","花"},{"hideko","秀子"},{"hikari","光"},
            {"hiroko","弘子"},{"hiroshi","宏史"},{"hiroki","弘树"},{"hisa","久"},{"ichiro","一郎"},
            {"ikuko","郁子"},{"itsuki","树"},{"jun","淳"},{"kaori","香织"},{"kaito","海斗"},
            {"kazuya","和也"},{"kazuki","一树"},{"keiko","惠子"},{"keisuke","圭介"},{"kenji","健二"},
            {"kenta","健太"},{"kohei","航平"},{"kyoko","京子"},{"makoto","诚"},
            {"mami","真美"},{"masato","雅人"},{"masako","雅子"},{"mayu","真由"},{"mayumi","真由美"},
            {"megumi","惠"},{"michiko","美智子"},{"midori","绿"},{"mihoko","美穗子"},{"mika","美香"},
            {"miki","美纪"},{"mio","澪"},{"miho","美穗"},{"misaki","美咲"},{"mitsuko","光子"},
            {"momoko","桃子"},{"naoko","直子"},{"naomi","直美"},{"nanami","七海"},{"nana","奈奈"},
            {"nao","直"},{"noriko","法子"},{"nozomi","望"},{"rei","玲"},{"reiko","玲子"},
            {"ren","莲"},{"riku","陆"},{"rina","里奈"},{"rin","凛"},{"ryo","凉"},
            {"ryosuke","凉介"},{"ryota","凉太"},{"sachiko","幸子"},{"saki","咲"},{"sakura","樱"},
            {"sanae","早苗"},{"satomi","里美"},{"sayuri","小百合"},{"setsuko","节子"},{"shin","真"},
            {"shizuka","静香"},{"shota","翔太"},{"sora","空"},{"takumi","拓海"},{"tatsuya","达也"},
            {"toshiko","俊子"},{"tomoko","朋子"},{"tomo","朋"},{"tomomi","友美"},{"tsubasa","翼"},
            {"yoko","洋子"},{"yuka","由香"},{"yuki","雪"},{"yuko","优子"},{"yumi","由美"},
            {"yuri","百合"},{"yusuke","雄介"},{"yuto","悠斗"},{"yui","结衣"},{"yamato","大和"},
            {"aoi","葵"},{"asuka","明日香"},{"kenjiro","健二郎"},{"shinji","真司"},{"takashi","隆"},
            {"takeshi","武"},{"mamoru","卫"},{"satoshi","智"},{"susumu","进"},{"tsutomu","勉"},
            {"wataru","涉"},{"yohei","洋平"},{"yoshiko","良子"},
            // 常见日本姓氏（随机生成的日式名字经常是「名 + 姓」两段）
            {"yamada","山田"},{"tanaka","田中"},{"suzuki","铃木"},{"sato","佐藤"},{"takahashi","高桥"},
            {"watanabe","渡边"},{"ito","伊藤"},{"yamamoto","山本"},{"nakamura","中村"},{"kobayashi","小林"},
            {"kato","加藤"},{"yoshida","吉田"},{"yamaguchi","山口"},{"matsumoto","松本"},{"inoue","井上"},
            {"kimura","木村"},{"hayashi","林"},{"shimizu","清水"},{"yamazaki","山崎"},{"mori","森"},
            {"abe","安倍"},{"ikeda","池田"},{"hashimoto","桥本"},{"ishikawa","石川"},{"ogawa","小川"},
            {"goto","后藤"},{"okada","冈田"},{"hasegawa","长谷川"},{"murakami","村上"},{"kondo","近藤"},
            {"ishii","石井"},{"saito","斋藤"},{"sakamoto","坂本"},{"endo","远藤"},{"aoki","青木"},
            {"fujita","藤田"},{"ota","太田"},{"nakajima","中岛"},{"maeda","前田"},{"fujiwara","藤原"},
            {"okamoto","冈本"},{"matsuda","松田"},{"nakagawa","中川"},{"nakano","中野"},{"harada","原田"},
            {"ono","小野"},{"tamura","田村"},{"takeuchi","竹内"},{"kaneko","金子"},{"wada","和田"},
            {"nakayama","中山"},{"ishida","石田"},{"ueda","上田"},{"morita","森田"},{"hara","原"},
            {"shibata","柴田"},{"sakai","酒井"},{"kudo","工藤"},{"yokoyama","横山"},{"miyazaki","宫崎"},
            {"miyamoto","宫本"},{"kuroda","黑田"},{"iwasaki","岩崎"},{"sugawara","菅原"},{"kikuchi","菊池"},
            {"oshima","大岛"},{"hoshino","星野"},{"aizawa","相泽"},{"kuroki","黑木"},{"minami","南"},
            {"nishimura","西村"},{"kitamura","北村"},{"okumura","奥村"},{"matsui","松井"},{"inagaki","稻垣"},
            // 常见日本名（词典未收时会落到规则层，读音容易走样）
            {"ryohei","凉平"},{"shun","俊"},{"daiki","大辉"},{"yosuke","洋介"},{"chisato","千里"},
            {"kaede","枫"},{"yuichi","雄一"},{"yasuo","康夫"},{"natsuki","夏希"},{"shinichi","真一"},
            {"koichi","光一"},{"hiroaki","宏明"},{"masaaki","正明"},{"takahiro","贵宏"},{"yoshihiro","义宏"},
            {"tetsuya","哲也"},{"kazuhiro","和宏"},{"tomohiro","智宏"},{"shigeru","茂"},{"osamu","修"},
            {"kiyoshi","清"},{"tadashi","正"},{"ayane","绫音"},{"fuyuko","冬子"}
        };

        private static readonly Dictionary<string, string> JapaneseSyllables =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // 长组合（读起来像名字里的常用字）
            {"sakura","樱"},{"haru","春"},{"hiro","宏"},{"taku","拓"},{"nao","直"},
            {"masa","正"},{"yoshi","吉"},{"taka","高"},{"kazu","一"},{"toshi","俊"},
            {"yasu","康"},{"katsu","胜"},{"nobu","信"},{"tomo","朋"},{"aki","昭"},
            {"fumi","文"},{"hide","秀"},{"tada","忠"},{"sada","贞"},{"michi","道"},
            {"yori","赖"},{"aya","绫"},{"ayu","鲇"},{"moto","元"},{"shige","重"},
            {"yuka","由香"},{"yuki","雪"},{"hana","花"},{"sora","空"},{"mio","澪"},
            {"rin","凛"},{"yui","结衣"},{"aoi","葵"},{"momo","桃"},{"koto","琴"},
            // 拗音
            {"kya","京"},{"kyu","久"},{"kyo","杏"},{"gya","行"},{"gyu","牛"},{"gyo","晓"},
            {"sha","沙"},{"shu","朱"},{"sho","晶"},{"ja","雀"},{"ju","珠"},{"jo","让"},
            {"cha","茶"},{"chu","中"},{"cho","朝"},{"che","千绘"},
            {"nya","丹"},{"nyu","入"},{"nyo","如"},{"hya","百"},{"hyu","冰"},{"hyo","表"},
            {"bya","白"},{"byu","武"},{"byo","猫"},{"pya","平"},{"pyu","彪"},{"pyo","豹"},
            {"mya","宫"},{"myu","未"},{"myo","妙"},{"rya","良"},{"ryu","龙"},{"ryo","凉"},
            // 清音
            {"ka","香"},{"ki","希"},{"ku","久"},{"ke","圭"},{"ko","子"},
            {"ga","雅"},{"gi","义"},{"gu","具"},{"ge","华"},{"go","悟"},
            {"sa","纱"},{"shi","志"},{"su","铃"},{"se","世"},{"so","奏"},
            {"za","座"},{"ji","慈"},{"zu","图"},{"ze","世"},{"zo","藏"},
            {"ta","太"},{"chi","千"},{"tsu","津"},{"te","哲"},{"to","斗"},
            {"da","田"},{"de","出"},{"do","度"},
            {"na","奈"},{"ni","仁"},{"nu","奴"},{"ne","音"},{"no","乃"},
            {"ha","叶"},{"hi","日"},{"fu","风"},{"he","部"},{"ho","穗"},
            {"ba","羽"},{"bi","美"},{"bu","武"},{"be","边"},{"bo","步"},
            {"pa","波"},{"pi","比"},{"pu","普"},{"pe","平"},{"po","步"},
            {"ma","真"},{"mi","美"},{"mu","武"},{"me","女"},{"mo","望"},
            {"ya","也"},{"yu","由"},{"yo","代"},
            {"ra","良"},{"ri","里"},{"ru","流"},{"re","玲"},{"ro","吕"},
            {"wa","和"},{"wo","绪"},{"n","音"},
            // 单韵母
            {"a","爱"},{"i","衣"},{"u","宇"},{"e","惠"},{"o","樱"}
        };

        // ───────────── 西文音译表 ─────────────

        private static readonly Dictionary<string, string> LatinWhole =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // 男名
            {"james","詹姆斯"},{"john","约翰"},{"robert","罗伯特"},{"michael","迈克尔"},{"william","威廉"},
            {"david","戴维"},{"richard","理查德"},{"joseph","约瑟夫"},{"thomas","托马斯"},{"charles","查尔斯"},
            {"christopher","克里斯托弗"},{"christophe","克里斯托夫"},{"christian","克里斯蒂安"},{"daniel","丹尼尔"},
            {"matthew","马修"},{"anthony","安东尼"},{"mark","马克"},{"donald","唐纳德"},{"steven","史蒂文"},
            {"stephen","斯蒂芬"},{"paul","保罗"},{"andrew","安德鲁"},{"joshua","乔舒亚"},{"kenneth","肯尼思"},
            {"kevin","凯文"},{"brian","布赖恩"},{"george","乔治"},{"edward","爱德华"},{"ronald","罗纳德"},
            {"timothy","蒂莫西"},{"jason","杰森"},{"jeffrey","杰弗里"},{"ryan","瑞安"},{"jacob","雅各布"},
            {"gary","加里"},{"nicholas","尼古拉斯"},{"eric","埃里克"},{"jonathan","乔纳森"},{"larry","拉里"},
            {"justin","贾斯汀"},{"scott","斯科特"},{"brandon","布兰登"},{"benjamin","本杰明"},{"samuel","塞缪尔"},
            {"gregory","格雷戈里"},{"alexander","亚历山大"},{"patrick","帕特里克"},{"frank","弗兰克"},
            {"frankie","弗兰基"},{"francesco","弗朗切斯科"},{"raymond","雷蒙德"},{"jack","杰克"},{"dennis","丹尼斯"},
            {"jerry","杰里"},{"tyler","泰勒"},{"aaron","亚伦"},{"jose","何塞"},{"adam","亚当"},
            {"henry","亨利"},{"nathan","内森"},{"douglas","道格拉斯"},{"zachary","扎卡里"},{"peter","彼得"},
            {"kyle","凯尔"},{"walter","沃尔特"},{"ethan","伊桑"},{"jeremy","杰里米"},{"harold","哈罗德"},
            {"keith","基思"},{"roger","罗杰"},{"noah","诺厄"},{"gerald","杰拉尔德"},{"carl","卡尔"},
            {"terry","特里"},{"sean","肖恩"},{"austin","奥斯汀"},{"arthur","阿瑟"},{"lawrence","劳伦斯"},
            {"jesse","杰西"},{"dylan","迪伦"},{"jordan","乔丹"},{"billy","比利"},{"bruce","布鲁斯"},
            {"albert","阿尔伯特"},{"willie","威利"},{"gabriel","加布里埃尔"},{"logan","洛根"},{"alan","艾伦"},
            {"juan","胡安"},{"wayne","韦恩"},{"roy","罗伊"},{"ralph","拉尔夫"},{"randy","兰迪"},
            {"eugene","尤金"},{"vincent","文森特"},{"russell","拉塞尔"},{"elijah","伊莱贾"},{"louis","路易斯"},
            {"bobby","博比"},{"philip","菲利普"},{"johnny","约翰尼"},{"sam","萨姆"},{"joe","乔"},
            {"derek","德里克"},{"marcus","马库斯"},{"victor","维克托"},
            {"leon","莱昂"},{"oscar","奥斯卡"},{"felix","费利克斯"},{"hugo","雨果"},{"max","马克斯"},
            {"leo","莱奥"},{"ivan","伊万"},{"nikolai","尼古拉"},{"dmitri","德米特里"},{"sergei","谢尔盖"},
            {"alexei","阿列克谢"},{"boris","鲍里斯"},{"yuri","尤里"},{"pavel","巴维尔"},{"andrei","安德烈"},
            {"sven","斯文"},{"lars","拉尔斯"},{"olaf","奥拉夫"},{"erik","埃里克"},{"hans","汉斯"},
            {"kurt","库尔特"},{"klaus","克劳斯"},{"wolfgang","沃尔夫冈"},{"jürgen","尤尔根"},{"johan","约翰"},
            {"pieter","彼得"},{"jan","扬"},{"luca","卢卡"},{"marco","马尔科"},{"matteo","马泰奥"},
            {"giovanni","乔瓦尼"},{"alessandro","亚历山德罗"},{"lorenzo","洛伦佐"},{"giuseppe","朱塞佩"},
            {"carlos","卡洛斯"},{"miguel","米格尔"},{"javier","哈维尔"},{"pedro","佩德罗"},{"diego","迭戈"},
            {"rafael","拉斐尔"},{"antonio","安东尼奥"},{"francisco","弗朗西斯科"},{"manuel","曼努埃尔"},
            {"ali","阿里"},{"omar","奥马尔"},{"khalid","哈立德"},{"hassan","哈桑"},{"yusuf","优素福"},
            {"ahmed","艾哈迈德"},{"mustafa","穆斯塔法"},{"ibrahim","易卜拉欣"},{"tariq","塔里克"},
            // 女名
            {"mary","玛丽"},{"patricia","帕特里夏"},{"jennifer","珍妮弗"},{"linda","琳达"},{"elizabeth","伊丽莎白"},
            {"barbara","芭芭拉"},{"susan","苏珊"},{"jessica","杰西卡"},{"sarah","萨拉"},{"sara","萨拉"},
            {"karen","卡伦"},{"nancy","南希"},{"lisa","莉萨"},{"betty","贝蒂"},{"margaret","玛格丽特"},
            {"sandra","桑德拉"},{"ashley","阿什莉"},{"kimberly","金伯利"},{"emily","艾米莉"},{"donna","唐娜"},
            {"michelle","米歇尔"},{"carol","卡罗尔"},{"amanda","阿曼达"},{"dorothy","多萝西"},{"melissa","梅利莎"},
            {"deborah","黛博拉"},{"stephanie","斯蒂芬妮"},{"rebecca","丽贝卡"},{"sharon","莎伦"},{"laura","劳拉"},
            {"cynthia","辛西娅"},{"kathleen","凯瑟琳"},{"amy","艾米"},{"angela","安杰拉"},{"shirley","雪莉"},
            {"anna","安娜"},{"brenda","布伦达"},{"pamela","帕梅拉"},{"emma","艾玛"},{"nicole","妮科尔"},
            {"helen","海伦"},{"ruth","鲁思"},{"maria","玛丽亚"},{"diane","黛安"},{"virginia","弗吉尼娅"},
            {"julie","朱莉"},{"joyce","乔伊斯"},{"victoria","维多利亚"},{"janet","珍妮特"},{"kelly","凯利"},
            {"christina","克里斯蒂娜"},{"joan","琼"},{"evelyn","伊芙琳"},{"lauren","劳伦"},{"judith","朱迪思"},
            {"olivia","奥利维娅"},{"frances","弗朗西丝"},{"martha","玛莎"},{"cheryl","谢丽尔"},{"megan","梅根"},
            {"andrea","安德烈娅"},{"hannah","汉娜"},{"jacqueline","杰奎琳"},{"ann","安"},{"jean","琼"},
            {"alice","爱丽丝"},{"kathryn","凯瑟琳"},{"gloria","格洛丽亚"},{"teresa","特蕾莎"},{"theresa","特蕾莎"},
            {"doris","多丽丝"},{"janice","贾妮丝"},{"julia","朱莉娅"},{"marie","玛丽"},{"madison","麦迪逊"},
            {"grace","格蕾丝"},{"judy","朱迪"},{"sophia","索菲娅"},{"beverly","贝弗利"},{"denise","丹妮丝"},
            {"marilyn","玛丽莲"},{"amber","安伯"},{"danielle","丹妮尔"},{"rose","罗斯"},{"brittany","布列塔尼"},
            {"diana","黛安娜"},{"abigail","阿比盖尔"},{"natalie","娜塔莉"},{"jane","简"},{"lori","洛丽"},
            {"alexis","亚历克西斯"},{"samantha","萨曼莎"},{"eve","伊芙"},{"eva","伊娃"},{"mia","米娅"},
            {"lily","莉莉"},{"chloe","克洛伊"},{"zoe","佐伊"},{"ella","埃拉"},{"nora","诺拉"},
            {"clara","克拉拉"},{"irene","伊雷妮"},{"ingrid","英格丽德"},{"astrid","阿斯特丽德"},{"helga","赫尔加"},
            {"greta","格蕾塔"},{"lena","莱娜"},{"katrin","卡特琳"},{"sonia","索尼娅"},{"olga","奥尔加"},
            {"natasha","娜塔莎"},{"svetlana","斯韦特兰娜"},{"irina","伊琳娜"},{"tatiana","塔季扬娜"},{"anastasia","阿纳斯塔西娅"},
            {"chiara","基娅拉"},{"giulia","朱莉娅"},{"francesca","弗朗切斯卡"},{"valentina","瓦莲京娜"},{"bianca","比安卡"},
            {"carmen","卡门"},{"lucia","露西娅"},{"isabel","伊莎贝尔"},{"paula","保拉"},{"elena","埃莱娜"},
            {"fatima","法蒂玛"},{"aisha","阿伊莎"},{"layla","莱拉"},{"zahra","扎赫拉"},{"amira","阿米拉"},
            // 姓（存档里出现过的）
            {"paulet","波莱"},{"velasquez","贝拉斯克斯"},{"caruana","卡鲁阿纳"},{"jacobson","雅各布森"},
            {"haxton","哈克斯顿"},{"spring","斯普林"},{"plum","普拉姆"},{"purple","珀普尔"},
            {"smith","史密斯"},{"johnson","约翰逊"},{"williams","威廉姆斯"},{"brown","布朗"},{"jones","琼斯"},
            {"miller","米勒"},{"davis","戴维斯"},{"wilson","威尔逊"},{"moore","摩尔"},{"taylor","泰勒"},
            {"white","怀特"},{"harris","哈里斯"},{"martin","马丁"},{"thompson","汤普森"},
            {"garcia","加西亚"},{"martinez","马丁内斯"},{"robinson","鲁滨逊"},{"clark","克拉克"},{"rodriguez","罗德里格斯"},
            {"lewis","刘易斯"},{"lee","李"},{"walker","沃克"},{"hall","霍尔"},{"allen","艾伦"},
            {"young","扬"},{"king","金"},{"wright","赖特"},{"torres","托雷斯"},
            {"nguyen","阮"},{"hill","希尔"},{"flores","弗洛雷斯"},{"green","格林"},{"adams","亚当斯"},
            {"nelson","纳尔逊"},{"baker","贝克"},{"carter","卡特"},{"mitchell","米切尔"},{"roberts","罗伯茨"},
            {"turner","特纳"},{"phillips","菲利普斯"},{"campbell","坎贝尔"},{"parker","帕克"},{"evans","埃文斯"},
            {"edwards","爱德华兹"},{"collins","柯林斯"},{"stewart","斯图尔特"},{"morris","莫里斯"},{"murphy","墨菲"},
            {"cook","库克"},{"rogers","罗杰斯"},{"morgan","摩根"},{"peterson","彼得森"},{"cooper","库珀"},
            {"reed","里德"},{"bailey","贝利"},{"bell","贝尔"},{"howard","霍华德"},
            {"ward","沃德"},{"cox","考克斯"},{"diaz","迪亚斯"},{"richardson","理查森"},{"wood","伍德"},
            {"watson","沃森"},{"brooks","布鲁克斯"},{"bennett","贝内特"},{"gray","格雷"},
            {"reyes","雷耶斯"},{"cruz","克鲁斯"},{"hughes","休斯"},{"price","普赖斯"},{"myers","迈尔斯"},
            {"long","朗"},{"foster","福斯特"},{"sanders","桑德斯"},{"ross","罗斯"},{"powell","鲍威尔"},
            {"sullivan","沙利文"},{"barnes","巴恩斯"},{"fisher","费希尔"},{"henderson","亨德森"},
            {"coleman","科尔曼"},{"simmons","西蒙斯"},{"porter","波特"},{"hunter","亨特"},{"hicks","希克斯"},
            {"crawford","克劳福德"},{"boyd","博伊德"},{"mason","梅森"},{"morales","莫拉莱斯"},
            {"kennedy","肯尼迪"},{"warren","沃伦"},{"dixon","狄克逊"},{"ramos","拉莫斯"},{"reynolds","雷诺兹"},
            {"burns","伯恩斯"},{"gordon","戈登"},{"shaw","肖"},{"holmes","霍姆斯"},{"rice","赖斯"},
            {"robertson","罗伯逊"},{"hunt","亨特"},{"black","布莱克"},{"daniels","丹尼尔斯"},{"palmer","帕尔默"},
            {"mills","米尔斯"},{"nichols","尼科尔斯"},{"grant","格兰特"},{"knight","奈特"},{"ferguson","弗格森"},
            {"stone","斯通"},{"hawkins","霍金斯"},{"dunn","邓恩"},{"perkins","珀金斯"},{"hudson","赫德森"},
            // 常见西方名 / 姓的补充（避免落到规则层）
            {"nolan","诺兰"},{"katherine","凯瑟琳"},{"catherine","凯瑟琳"},{"hamilton","汉密尔顿"},
            {"dickinson","迪金森"},{"franklin","富兰克林"},{"scarlett","斯嘉丽"},{"johansson","约翰逊"},{"leonardo","莱昂纳多"},
            {"dicaprio","迪卡普里奥"},{"larsson","拉尔森"},{"schmidt","施密特"},{"rossi","罗西"},{"mendoza","门多萨"},
            {"dubois","杜布瓦"},{"bianchi","比安奇"},{"hayes","海斯"},{"webb","韦布"},
            {"holland","霍兰"},{"bates","贝茨"},{"dale","戴尔"},{"patel","帕特尔"},{"singh","辛格"},
            {"khan","汗"},{"lopez","洛佩斯"},{"gonzalez","冈萨雷斯"},{"perez","佩雷斯"},{"sanchez","桑切斯"},
            {"ramirez","拉米雷斯"},{"rivera","里维拉"},{"castillo","卡斯蒂略"},{"vargas","巴尔加斯"},{"romero","罗梅罗"},
            {"alvarez","阿尔瓦雷斯"},{"gutierrez","古铁雷斯"},{"ortiz","奥尔蒂斯"},{"chavez","查韦斯"},{"ruiz","鲁伊斯"},
            {"jimenez","希门尼斯"},{"moreno","莫雷诺"},{"munoz","穆尼奥斯"},{"alonso","阿隆索"},{"hernandez","埃尔南德斯"},
            {"walsh","沃尔什"},{"byrne","伯恩"},{"murray","默里"},{"doyle","多伊尔"},{"gallagher","加拉格尔"},
            {"donovan","多诺万"},{"quinn","奎因"},{"brennan","布伦南"},{"nikolaev","尼古拉耶夫"},{"petrov","彼得罗夫"},
            {"sokolov","索科洛夫"},{"popov","波波夫"},{"lebedev","列别杰夫"},{"kozlov","科兹洛夫"},{"novak","诺瓦克"},
            {"kowalski","科瓦尔斯基"},{"nowak","诺瓦克"},{"larsen","拉森"},{"hansen","汉森"},{"andersen","安德森"},
            {"jensen","延森"},{"nielsen","尼尔森"},{"pedersen","佩德森"},{"schneider","施奈德"},{"fischer","菲舍尔"},
            {"weber","韦伯"},{"meyer","迈耶"},{"wagner","瓦格纳"},{"becker","贝克"},{"hoffmann","霍夫曼"},
            {"schulz","舒尔茨"},{"keller","凯勒"},{"richter","里希特"},{"romano","罗马诺"},{"colombo","科隆博"},
            {"ricci","里奇"},{"marino","马里诺"},{"greco","格雷科"},{"bruno","布鲁诺"},{"gallo","加洛"},
            {"conti","孔蒂"},{"costa","科斯塔"},
            // 纯元音结构的短名（不补就会落进日式判定）
            {"mona","蒙娜"},{"rosa","罗莎"},{"tina","蒂娜"},{"nina","妮娜"},
            {"gina","吉娜"},{"maya","玛雅"},{"ruby","鲁比"},{"daisy","黛西"},{"holly","霍莉"},
            {"molly","莫莉"},{"sally","萨莉"},{"kate","凯特"},{"katie","凯蒂"},{"lucy","露西"},
            {"luna","卢娜"},{"cora","科拉"},{"dora","多拉"},{"flora","弗洛拉"},{"ivy","艾薇"},
            {"iris","艾里斯"},{"ava","阿娃"},{"bella","贝拉"},{"stella","斯特拉"},
            {"hanna","汉娜"},{"mila","米拉"},{"lila","莉拉"},{"elsa","埃尔莎"},{"yvonne","伊冯娜"},
            // 生僻但常见的西文名
            {"thaddeus","萨迪厄斯"},{"bartholomew","巴塞洛缪"},{"percival","珀西瓦尔"},{"winifred","温妮弗雷德"},
            {"montgomery","蒙哥马利"},{"cordelia","科迪莉亚"},{"ezekiel","伊齐基尔"},{"seraphina","塞拉菲娜"},
            {"guinevere","吉尼维尔"},{"alistair","阿利斯泰尔"},{"beatrix","比阿特丽克斯"},{"caspian","卡斯皮安"},
            {"evangeline","伊万杰琳"},{"gwendolyn","格温多琳"},{"horatio","霍雷肖"},{"isolde","伊索尔德"},
            {"jocelyn","乔斯林"},{"kingsley","金斯利"},{"lysander","莱桑德"},{"millicent","米利森特"},
            {"ophelia","奥菲莉亚"},{"peregrine","佩雷格林"},{"quinton","昆顿"},{"rowena","罗伊娜"},
            {"silas","赛拉斯"},{"tabitha","塔比莎"},{"ulysses","尤利西斯"},{"wilhelmina","威廉敏娜"},
            {"zachariah","扎卡里亚"},
            {"blake","布莱克"},{"sinclair","辛克莱"},{"lowell","洛厄尔"},{"thorne","索恩"},{"vance","万斯"},
            {"marsh","马什"},{"holt","霍尔特"},{"nash","纳什"},{"vale","韦尔"},{"croft","克罗夫特"},
            {"rosalind","罗莎琳德"},{"pryce","普赖斯"},{"whitlock","惠特洛克"},{"underhill","安德希尔"},{"yardley","亚德利"}
        };

        private static readonly Dictionary<string, string> LatinSyllables =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // 常见词尾
            {"ville","维尔"},{"berg","伯格"},{"stein","斯坦"},{"mann","曼"},{"manny","曼尼"},
            {"ski","斯基"},{"ova","奥娃"},{"eva","埃娃"},{"ez","埃斯"},{"ich","伊奇"},
            {"sch","施"},{"tz","茨"},{"ck","克"},{"ph","夫"},{"sh","什"},
            {"th","斯"},{"ch","奇"},{"wh","沃"},{"gh","格"},{"qu","夸"},
            {"ing","英"},{"ton","顿"},{"son","森"},{"ley","利"},{"man","曼"},
            {"land","兰"},{"ford","福德"},{"well","韦尔"},{"field","菲尔德"},{"worth","沃思"},
            {"more","莫尔"},{"wood","伍德"},{"house","豪斯"},{"stone","斯通"},{"bridge","布里奇"},
            // 塞音/流音 + 元音（Bla/Cla/Tra 这类，避免读成「布-阿」）
            {"bla","布拉"},{"ble","布莱"},{"bli","布里"},{"blo","布洛"},{"blu","布鲁"},
            {"bra","布拉"},{"bre","布雷"},{"bri","布里"},{"bro","布罗"},{"bru","布鲁"},
            {"cla","克拉"},{"cle","克莱"},{"cli","克利"},{"clo","克洛"},{"clu","克卢"},
            {"cra","克拉"},{"cre","克雷"},{"cri","克里"},{"cro","克罗"},{"cru","克鲁"},
            {"dra","德拉"},{"dre","德雷"},{"dri","德里"},{"dro","德罗"},{"dru","德鲁"},
            {"fla","弗拉"},{"fle","弗莱"},{"fli","弗利"},{"flo","弗洛"},{"flu","弗卢"},
            {"fra","弗拉"},{"fre","弗雷"},{"fri","弗里"},{"fro","弗罗"},{"fru","弗鲁"},
            {"gla","格拉"},{"gle","格莱"},{"gli","格利"},{"glo","格洛"},{"glu","格卢"},
            {"gra","格拉"},{"gre","格雷"},{"gri","格里"},{"gro","格罗"},{"gru","格鲁"},
            {"pla","普拉"},{"ple","普莱"},{"pli","普利"},{"plo","普洛"},{"plu","普鲁"},
            {"pra","普拉"},{"pre","普雷"},{"pri","普里"},{"pro","普罗"},{"pru","普鲁"},
            {"sla","斯拉"},{"sle","斯莱"},{"sli","斯利"},{"slo","斯洛"},{"slu","斯卢"},
            {"spa","斯帕"},{"spe","斯佩"},{"spi","斯皮"},{"spo","斯波"},{"spu","斯普"},
            {"sta","斯塔"},{"ste","斯特"},{"sti","斯蒂"},{"sto","斯托"},{"stu","斯图"},
            
            {"stra","斯特拉"},{"stre","斯特雷"},{"stri","斯特里"},{"stro","斯特罗"},{"stru","斯特鲁"},
            // 常见词尾
            {"hill","希尔"},{"lock","洛克"},{"ake","埃克"},{"ock","奥克"},{"ill","伊尔"},
            {"ell","埃尔"},{"all","奥尔"},{"ett","埃特"},{"ick","伊克"},{"ack","阿克"},
            // 三字母辅音簇
            {"str","斯特"},{"spr","斯普"},{"scr","斯克"},{"spl","斯普尔"},{"sph","斯夫"},
            {"chr","克"},{"thr","斯罗"},{"shr","什"},{"tch","奇"},
            // 两字母辅音簇
            {"bl","布"},{"br","布"},{"cl","克"},{"cr","克"},{"dr","德"},
            {"fl","弗"},{"fr","弗"},{"gl","格"},{"gr","格"},{"pl","普"},
            {"pr","普"},{"sl","斯"},{"sm","斯姆"},{"sn","斯纳"},{"sp","斯普"},
            {"st","斯特"},{"sw","斯沃"},{"tr","特"},{"tw","特"},{"sc","斯"},
            {"sk","斯克"},
            // 长元音组合
            {"eau","奥"},{"eux","厄"},{"ault","奥"},{"eaux","奥"},
            {"aa","阿"},{"ae","伊"},{"ai","艾"},{"au","奥"},{"ay","艾"},
            {"ea","伊"},{"ee","伊"},{"ei","艾"},{"ey","艾"},{"ie","伊"},
            {"oa","奥"},{"oe","奥"},{"oi","奥伊"},{"oo","乌"},{"ou","奥"},
            {"ow","奥"},{"ue","尤"},{"ui","乌伊"},{"uy","艾"},{"yo","约"},
            // 辅音 + 元音
            {"ba","巴"},{"be","贝"},{"bi","比"},{"bo","博"},{"bu","布"},{"by","比"},
            {"ca","卡"},{"ce","塞"},{"ci","西"},{"co","科"},{"cu","库"},{"cy","西"},
            {"cha","查"},{"che","切"},{"chi","奇"},{"cho","乔"},{"chu","楚"},
            {"da","达"},{"de","德"},{"di","迪"},{"do","多"},{"du","杜"},{"dy","迪"},
            {"fa","法"},{"fe","费"},{"fi","菲"},{"fo","福"},{"fu","富"},
            {"ga","加"},{"ge","杰"},{"gi","吉"},{"go","戈"},{"gu","古"},
            {"ha","哈"},{"he","赫"},{"hi","希"},{"ho","霍"},{"hu","胡"},
            {"ja","贾"},{"je","杰"},{"ji","吉"},{"jo","乔"},{"ju","朱"},
            {"ka","卡"},{"ke","凯"},{"ki","基"},{"ko","科"},{"ku","库"},
            {"la","拉"},{"le","莱"},{"li","利"},{"lo","洛"},{"lu","卢"},{"ly","利"},
            {"ma","马"},{"me","梅"},{"mi","米"},{"mo","莫"},{"mu","穆"},
            {"na","纳"},{"ne","内"},{"ni","尼"},{"no","诺"},{"nu","努"},{"ny","尼"},
            {"pa","帕"},{"pe","佩"},{"pi","皮"},{"po","波"},{"pu","普"},
            {"ra","拉"},{"re","雷"},{"ri","里"},{"ro","罗"},{"ru","鲁"},{"ry","里"},
            {"sa","萨"},{"se","塞"},{"si","西"},{"so","索"},{"su","苏"},{"sy","西"},
            {"sha","沙"},{"she","谢"},{"shi","希"},{"sho","肖"},{"shu","舒"},
            {"ta","塔"},{"te","特"},{"ti","蒂"},{"to","托"},{"tu","图"},
            {"tha","塔"},{"the","瑟"},{"thi","西"},{"tho","索"},{"thu","苏"},
            
            {"va","瓦"},{"ve","维"},{"vi","维"},{"vo","沃"},{"vu","武"},
            {"wa","瓦"},{"we","韦"},{"wi","威"},{"wo","沃"},
            {"ya","亚"},{"ye","耶"},{"yi","伊"},{"yu","尤"},
            {"za","扎"},{"ze","泽"},{"zi","齐"},{"zo","佐"},{"zu","祖"},
            // 词尾辅音
            {"b","布"},{"c","克"},{"d","德"},{"f","夫"},{"g","格"},
            {"k","克"},{"l","尔"},{"m","姆"},{"n","恩"},{"p","普"},
            {"r","尔"},{"s","斯"},{"t","特"},{"v","夫"},{"x","克斯"},{"z","兹"},
            // 单韵母
            {"a","阿"},{"e","埃"},{"i","伊"},{"o","奥"},{"u","乌"},{"y","伊"}
        };
    }
}
