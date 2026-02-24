using System;
using System.Collections.Generic;
using System.Text;

namespace CodewarsKata
{
    /// <summary>
    /// Перевод строки времени в читаемый человеком формат, входные данные - секунды
    /// </summary>
    public class HumanReadableDurationFormat
    {
        public static string formatDuration(int seconds)
        {
            string result = string.Empty;

            List<string> list = new List<string>();

            int year = 0;
            int day = 0;
            int hour = 0;
            int minute = 0;

            SecondConvert(seconds, 31536000, out year, out seconds);
            SecondConvert(seconds, 86400, out day, out seconds);
            SecondConvert(seconds, 3600, out hour, out seconds);
            SecondConvert(seconds, 60, out minute, out seconds);

            if (year == 0 && day == 0 && hour == 0 && minute == 0 && seconds == 0)
            {
                return "now";
            }

            list.Add(year != 0 ? year == 1 ? $"{year} year" : $"{year} years" : string.Empty);
            list.Add(day != 0 ? day == 1 ? $"{day} day" : $"{day} days" : string.Empty);
            list.Add(hour != 0 ? hour == 1 ? $"{hour} hour" : $"{hour} hours" : string.Empty);
            list.Add(minute != 0 ? minute == 1 ? $"{minute} minute" : $"{minute} minutes" : string.Empty);
            list.Add(seconds != 0 ? seconds == 1 ? $"{seconds} second" : $"{seconds} seconds" : string.Empty);
            list.RemoveAll(s => s == string.Empty);

            for (int i = 0; i < list.Count; i++)
            {

                if (list.Count == 1 || i == 0)
                {
                    result += list[i];
                    continue;
                }
                if (i + 1 == list.Count)
                {
                    result += $" and {list[i]}";
                    continue;
                }
                if (i < list.Count)
                {
                    result += $", {list[i]}";
                    continue;
                }

            }

            return result;
        }

        public static void SecondConvert(int seconds, int divider, out int value, out int second)
        {
            value = seconds / divider;
            second = seconds % divider;
        }


    }

    /// <summary>
    /// Интересное решение с сайта, остальные как мои
    /// </summary>
    public class HumanTimeFormat
    {
        public static string formatDuration(int seconds)
        {
            if (seconds == 0)
                return "now";

            var dict = new Dictionary<string, int>();
            dict.Add("year", seconds / 31536000);
            dict.Add("day", seconds / 86400 % 365);
            dict.Add("hour", seconds / 3600 % 24);
            dict.Add("minute", seconds / 60 % 60);
            dict.Add("second", seconds % 60);

            // Тут он выбирает из словаря все значения больше 0
            var strs = dict.Where(kv => kv.Value > 0)
                                    // А тут он ко всем значениям не равным 1 добавляет букву s (day - days) хитро
                                    .Select(kv => kv.Value + " " + kv.Key + (kv.Value > 1 ? "s" : ""));


            //  Take<TSource>(IEnumerable<TSource>, Int32) -
            //  Возвращает указанное число подряд идущих элементов с начала последовательности.
            // в данном случае все кроме strs.Count() - 1 - последнего
            // strs.Last() - последний элемент
            if (strs.Count() > 1)
                return string.Join(", ", strs.Take(strs.Count() - 1)) + " and " + strs.Last();

            // А если элемент 1, то возвращаем его
            return strs.First();
        }
    }
}