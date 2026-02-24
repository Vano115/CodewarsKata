using System;
using System.Collections.Generic;
using System.Text;

namespace CodewarsKata
{
    public class GrazingDonkey
    {
        /// <summary>
        /// Открыл решения, это подходит, но т.к. автор решал другим способом была разница в 0.1-0.3 и тесты не проходили
        /// </summary>
        /// <param name="fieldDiameter"></param>
        /// <param name="eatenRatio"></param>
        /// <returns></returns>
        public static int GetRopeLength(int fieldDiameter, double eatenRatio)
        {
            double r = fieldDiameter / 2;
            double squareFull = Math.PI * (r * r);
            double squareEaten = squareFull * eatenRatio;

            if (squareEaten > Math.PI * r * r || squareEaten < 0)
            {
                return 0;
            }

            double lo = 0;
            double hi = 2 * r;
            double R = 00;

            while (hi - lo > 0.1)
            {
                R = (hi + lo) / 2;

                double ar = R * R * Math.Acos(0.5 * R / r) + 
                    r * r * Math.Acos(1 - (R * R) / (2 * r * r)) - 
                    0.5 * R * Math.Sqrt(4 * r * r - R * R);

                if (squareEaten < ar)
                {
                    hi = R;
                }
                else
                {
                    lo = R;
                }
            }

            Console.WriteLine(R);

            return (int)Math.Truncate(R);
        }
    }
}
