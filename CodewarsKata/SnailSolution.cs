using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace CodewarsKata
{
    public class SnailSolution
    {
        public static int[] Snail(int[][] array)
        {
            if (array[0].Length == 0) { return new int[0]; }

            List<int> result = new List<int>();
            int size = array.Length;

            int elemPos = 0;
            int arrayPos = 0;
            int arrMin = 0;
            int arrMax = size - 1;
            int elemMin = 0;
            int elemMax = size - 1;

            for (int counter = 0; counter <= size; counter++)
            {
                // Верхний
                for (int i = elemMin; i <= elemMax; i++)
                {
                    result.Add(array[arrayPos][i]);
                }
                arrMin++;
                arrayPos = arrMin;
                elemPos = elemMax;

                // Правый
                for (int i = elemPos; arrayPos <= arrMax; arrayPos++)
                {
                    result.Add(array[arrayPos][elemMax]);
                }
                elemMax--;

                // Нижний

                for(int i = elemMax; i >= elemMin; i--)
                {
                    result.Add(array[arrMax][i]);
                }
                elemPos = elemMin;
                arrMax--;

                // Лево
                for (int i = arrMax; i >= arrMin; i--)
                {
                    result.Add(array[i][elemPos]);
                }
                elemMin++;
                elemPos = elemMin;
                arrayPos = elemMin;

            }
            return result.ToArray();
        }
    }
}
