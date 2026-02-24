using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace CodewarsKata
{
    /// <summary>
    /// Гиперсумма
    /// </summary>
    /// Не решена!
    public class Seq
    {
        const long MOD = 1_000_003;

        static long ModPow(long a, long e)
        {
            long r = 1;
            a %= MOD;
            while (e > 0)
            {
                if ((e & 1) != 0) r = (r * a) % MOD;
                a = (a * a) % MOD;
                e >>= 1;
            }
            return r;
        }

        static long Inv(long x)
        {
            // MOD ist prim
            return ModPow(x, MOD - 2);
        }

        static long A(long p, int n)
        {
            if (p == 1)
                return (long)n * (n + 1) / 2 % MOD;

            long pn = ModPow(p, n);
            long pn1 = pn * p % MOD;

            long g = (pn - 1 + MOD) % MOD * Inv((p - 1 + MOD) % MOD) % MOD;

            long num = (p - (long)n * pn % MOD + (long)(n - 1) * pn1 % MOD) % MOD;
            if (num < 0) num += MOD;

            long den = (1 - p) % MOD;
            if (den < 0) den += MOD;
            den = den * den % MOD;

            long s1 = num * Inv(den) % MOD;

            long res = ((long)n * g - s1) % MOD;
            if (res < 0) res += MOD;
            return res;
        }

        public static uint Seq2(ushort n)
        {
            int N = n;
            if (N == 1) return 1;

            long T = (long)N * (N + 1) / 2 % MOD;

            long p = 1; // p = n^(d-1)

            for (int d = 2; d <= N; d++)
            {
                p = p * N % MOD;
                long a = A(p, N);
                T = T * a % MOD;
            }

            return (uint)T;
        }
        public static long Sequince(ushort n)
        {
            ulong startSum = 0;
            uint result = 0;

            /// Получаем сумму 
            for (uint i = 0; i <= n; i++)
            {
                startSum += i;
            }

            /// Количество множителей, увеличивается с каждым шагом в N раз
            ulong numOfmultipliers = n;

            /// Промежуточное основание для расчёта суммы массива
            ulong intermediateBase = startSum;

            /// Промежуточная сумма шагов
            ulong intermediateSum = startSum;

            for (int i = 0; i < n - 1; i++)
            {

                for (int j = 0; j < n - 1; j++)
                {
                    // Счиитаем сумму получившихся массивов
                    // (Промежуточное_Онование * количество_множителей + основание) % MOD 
                    intermediateBase = (intermediateBase * numOfmultipliers + startSum) % 1000003;

                    // Увеличиваем промежуточную сумму на полученную промежуточную сумму
                    intermediateSum += intermediateBase;
                }

                // Основанием будет результат прошлого шага
                startSum = intermediateSum % 1000003;

                // Промежуточное основание = основанию
                intermediateBase = startSum;

                intermediateSum = startSum;

                // Увеличиваем количество множителей для следующего шага
                numOfmultipliers = numOfmultipliers % 1000003 * n;
            }


            if (startSum > 1000003)
            {
                result = (uint)(startSum % 1000003);
            }
            else
            {
                result = (uint)startSum;
            }

            return result;

        }

        public static uint Seqq(ushort n)
        {

            BigInteger startSum = 0;

            for (uint i = 0; i <= n; i++)
            {
                startSum += i;
            }

            uint result = 0;

            BigInteger resultBigMultiplier = 1;
            BigInteger startMultiplier = 1;
            BigInteger interMultiplier = 1;

            uint t = 1;

            for (ushort  i = 0; i < n - 1; i++)
            {
                startMultiplier = resultBigMultiplier;
                interMultiplier = startMultiplier;
                t = t * n;

                for (ushort j = 0; j < n - 1; j++)
                {
                    interMultiplier = (interMultiplier * t + startMultiplier) % 1000003;

                    resultBigMultiplier += interMultiplier;
                }
            }

            startSum = (resultBigMultiplier * startSum) % 1000003;

            if (startSum > 1000003)
            {
                result = (uint)(startSum % 1000003);
            }
            else
            {
                result = (uint)startSum;
            }

            return result;

        }

        public static uint Seq1(ushort n)
        {

            uint startSum = 0;

            for (uint i = 0; i <= n; i++)
            {
                startSum += i;
            }

            uint result = 0;

            double resultBigMultiplier = 0;

            double res = 0;

            double t = 0.1;

            for (ushort i = 0; i < n - 1; i++)
            {
                t = Math.Round(t * n, 8);

                for (ushort j = 0; j <= n - 1; j++)
                {
                    double z = Math.Pow(t, j);
                    double p = (n - j) * startSum * Math.Round(z, 8);
                    res += p;
                }
            }
            Console.WriteLine(res);
            BigInteger resultat = (BigInteger)(res * Math.Pow(10, n));

            if (startSum > 1000003)
            {
                result = (uint)(startSum % 1000003);
            }
            else
            {
                result = (uint)startSum;
            }

            return result;

        }

        public static uint Se1(ushort n) 
        {
            long startSum = n * (n + 1) / 2 % 1000003;
            uint result = 0;

            long resultBigMultiplier = 1;
            long startMultiplier = 1;
            long interMultiplier = 1;
            ulong it = 0;
            uint t = 1;

            for (ushort i = 0; i < n - 1; i++)
            {
                startMultiplier = resultBigMultiplier;
                interMultiplier = startMultiplier;
                t = (t * n) % 1000003;

                
                for (ushort j = 0; j < n - 1; j++)
                {
                    interMultiplier = (interMultiplier * t + startMultiplier) % 1000003;

                    //resultBigMultiplier += interMultiplier;
                    resultBigMultiplier = (resultBigMultiplier + interMultiplier) % 1000003;
                    it++;
                }
                it++;
            }

            startSum = resultBigMultiplier * startSum % 1000003;

            Console.WriteLine($"-----------------------------\n\n\n{t} T from new N= {n}   and start sum {startSum} and resBigMult {resultBigMultiplier}\niterations {it}\n\n-----------------------------");
            return (uint)startSum;
        }
    }
}
