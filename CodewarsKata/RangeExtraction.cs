using System;
using System.Collections.Generic;
using System.Text;

namespace CodewarsKata
{
    public static class RangeExtraction
    {
        /// <summary>
        /// Мой ебанистически огромный алгоритм который я пилил около часа
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static string Extract(int[] args)
        {
            args.Sort();

            List<string> strings = new List<string>();

            string result = string.Empty;

            for(int a = 0,b,c = 0; c < args.Length; c++){

                b = args[a];

                if (a < args.Length - 2 && args[a] + 1 == args[a + 1] && args[a]+2 == args[a+2] )
                {
                    a += 2;
                    bool tr = true;
                    while (a < args.Length - 1 && tr)
                    {
                        if (args[a] + 1 == args[a + 1])
                        {
                            a++;
                            continue;
                        }
                        tr = false;
                    }

                    strings.Add($"{b}-{args[a]}");
                    c = a;
                    a++;
                }
                else
                {
                    strings.Add(args[a].ToString());
                    a++;
                }
            }

            return result = string.Join(',', strings);  //TODO
        }

        /// <summary>
        ///  Неплохой метод с сайта
        /// </summary>
        /// <param name="args"></param>
        /// <param name="p"></param>
        /// <returns></returns>
        public static string Extract(int[] args, int p)
        {
            var result = new StringBuilder();
            for (int i = 0; i < args.Length; i++)
            {
                var startAt = args[i];
                while (i + 1 < args.Length && args[i + 1] - args[i] == 1) ++i;
                var endAt = args[i];

                if (endAt == startAt)
                {
                    result.Append(startAt + ",");
                }
                else if (endAt - startAt == 1)
                {
                    result.Append($"{startAt},{endAt},");
                }
                else
                {
                    result.Append($"{startAt}-{endAt},");
                }
            }
            return result.ToString().TrimEnd(',');
        }
    }
}
