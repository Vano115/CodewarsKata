
using CodewarsKata;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;

// RangeExtraction извлечение диапазона массива
Console.WriteLine("\nRangeExtraction --------------\n");
Console.WriteLine(RangeExtraction.Extract(new int[] { -35, -33, -31, -29, -27, -25, -23, -22, -20, -18, -16, -14,-12, -10, -8, -7, -6, -4 }));
Console.WriteLine("\nRangeExtraction --------------\n");




// HumanReadableDurationFormat переводим INT секунды в удобочитаемый формат STRING 
// 101956166 ----->  3 years, 85 days, 1 hour, 9 minutes and 26 seconds
Console.WriteLine("\nRangeExtraction --------------\n");
Console.WriteLine(HumanReadableDurationFormat.formatDuration(101956166));
Console.WriteLine(HumanTimeFormat.formatDuration(101956166));
Console.WriteLine("\nRangeExtraction --------------\n");




// SnailSolution дан многомерный массив N*N нужно сделать из этого массив одномерный,
// но чтобы числа были расположены по часовой стрелке
// { [1, 2, 3],
//   [4, 5, 6],
//   [7, 8, 9] } ----->  { 1, 2, 3, 6, 9, 8, 7, 4, 5 }
/*  [1, 2, 3, 9]
    [4, 5, 6, 4]
    [7, 8, 9, 1]
    [1, 2, 3, 4]*/
Console.WriteLine("\nSnailSolution --------------\n");

foreach (var i in SnailSolution.Snail(new int[][] { [1, 2, 3], [4, 5, 6], [7, 8, 9] }))
{
    Console.Write(i + " ");
}
foreach (var i in SnailSolution.Snail(new int[][] { [1, 2, 3, 9], [4, 5, 6, 4], [7, 8, 9, 1], [1, 2, 3, 4]}))
{
    Console.Write(i + " ");
}

Console.WriteLine("\n\nSnailSolution --------------\n");

Console.WriteLine("\nGrazingDonkey --------------\n");

Console.WriteLine(GrazingDonkey.GetRopeLength(38733, 0.3050632425631862));

Console.WriteLine("\n\nGrazingDonkey --------------\n");

Console.WriteLine("\nHyperSequince --------------\n");

Console.WriteLine(Seq.Se1(3));
Console.WriteLine(Seq.Se1(4));
Console.WriteLine(Seq.Se1(5));
Console.WriteLine(Seq.Se1(155));
Console.WriteLine(Seq.Se1(1698));
/*
Console.WriteLine(Seq.Sequince(3));
Console.WriteLine(Seq.Sequince(4));
Console.WriteLine(Seq.Sequince(5));
Console.WriteLine(Seq.Sequince(23));

Console.WriteLine(Seq.Seqq(3) + "New Method");
Console.WriteLine(Seq.Seqq(4));
Console.WriteLine(Seq.Seqq(5));
/*
Console.WriteLine(Seq.Seq2(3) + "Кодварс метод");
Console.WriteLine(Seq.Seq2(4));
Console.WriteLine(Seq.Seq2(5));
*/
Console.WriteLine("\nHyperSequince ------Тест--------\n");

Console.WriteLine("\n\nHyperSequince --------------\n");