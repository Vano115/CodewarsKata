using CodewarsKata;
using System;
using System.Collections.Generic;
using System.Text;

namespace Kata.Tests
{
    [TestClass]
    public class SnailSolutionTest
    {
        [TestMethod]
        public void SnailTest()

        {
            Assert.AreEqual(new int[] { 1, 2, 3, 6, 9, 8, 7, 4, 5 },SnailSolution.Snail(new int[][]{[1,2,3],[4,5,6],[7,8,9]}));
        }
    }
}
