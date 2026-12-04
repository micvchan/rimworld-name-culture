using System;
using System.Collections.Generic;
using System.Text;
using MicvChanChineseNames;

namespace TranslitTest
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string modRoot = args != null && args.Length > 0 ? args[0] : @"E:\RimWorld\ModsDev\MicvChanChineseNames";

            string[] real =
            {
                "Francesco 'Frankie' Caruana",
                "Ayaka Velasquez",
                "Samantha 'Sam' Haxton",
                "Spring Plum Purple",
                "Mayumi Jacobson",
                "Christophe Paulet",
                "Eve Paulet"
            };

            string[] english =
            {
                "James Smith", "Michael Brown", "Christopher Nolan", "Elizabeth Warren",
                "Katherine Johnson", "Jonathan Reed", "Victoria Campbell", "Alexander Hamilton",
                "Emily Dickinson", "Benjamin Franklin", "Scarlett Johansson", "Leonardo DiCaprio"
            };

            string[] japanese =
            {
                "Ayaka", "Mayumi", "Haruka", "Sakura", "Yuki", "Hiroshi", "Kenji", "Naoko",
                "Takumi", "Akira", "Yumi", "Sora", "Hana", "Mio", "Rin", "Yui",
                "Kaito", "Ren", "Daisuke", "Ryota", "Shota", "Yuto", "Haruto", "Saki"
            };

            string[] others =
            {
                "Sven Larsson", "Klaus Schmidt", "Luca Rossi", "Carlos Mendoza",
                "Dmitri Volkov", "Ahmed Hassan", "Marie Dubois", "Giulia Bianchi"
            };

            // 词典里没有的名字：检查规则层兜底是否可读、是否误判成日式
            string[] fallback =
            {
                "Thaddeus Whitlock", "Bartholomew Quigley", "Rosalind Ashford",
                "Percival Dunmore", "Winifred Blake", "Montgomery Fox",
                "Cordelia Nash", "Ezekiel Thorne", "Seraphina Vale",
                "Guinevere Holt", "Alistair Croft", "Beatrix Lowell",
                "Kaspar Marsh", "Ottoline Pryce", "Rutherford Sinclair",
                "Ambrose Underhill", "Clementine Vance", "Desmond Whitmore",
                "Evadne Yardley", "Lorcan Zeller"
            };

            // 词典未收录的日文罗马字名：应当仍是汉字，读音贴近
            string[] fallbackJa =
            {
                "Natsuki", "Ryohei", "Shun", "Daiki", "Yosuke", "Ayane",
                "Chisato", "Fuyuko", "Kazumi", "Nobuko", "Sachie", "Tomoya",
                "Yasuo", "Yuichi", "Kaede", "Mitsuki"
            };

            Console.WriteLine("=== 1. 存档里出现过的名字 ===");
            Dump(real);
            Console.WriteLine();
            Console.WriteLine("=== 2. 常见英文名 ===");
            Dump(english);
            Console.WriteLine();
            Console.WriteLine("=== 3. 日文罗马字名 ===");
            Dump(japanese);
            Console.WriteLine();
            Console.WriteLine("=== 4. 其他语种 ===");
            Dump(others);
            Console.WriteLine();
            Console.WriteLine("=== 5. 规则层兜底（西文）===");
            Dump(fallback);
            Console.WriteLine();
            Console.WriteLine("=== 6. 规则层兜底（日文）===");
            Dump(fallbackJa);

            int cultureFail = CultureTest.Run(modRoot);
            return cultureFail == 0 ? 0 : 1;
        }

        private static void Dump(string[] names)
        {
            foreach (string n in names)
            {
                string[] parts = n.Split(' ');
                List<string> outParts = new List<string>();
                List<string> tags = new List<string>();
                foreach (string raw in parts)
                {
                    string p = raw.Replace("'", "").Replace(".", "");
                    if (p.Length == 0) continue;
                    NameScript script;
                    string han = Transliterator.TranslateWord(p, out script);
                    outParts.Add(han);
                    tags.Add(script == NameScript.Japanese ? "日" : "西");
                }
                Console.WriteLine(string.Format("{0,-32} -> {1,-34} [{2}]",
                    n, string.Join(" ", outParts), string.Join("/", tags)));
            }
        }
    }
}
