using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.AfanasevAV.Sprint4.Task2.V18.Lib;

namespace Tyuiu.AfanasevAV.Sprint4.Task2.V18.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] numsArray = { 2, 3, 4, 5, 6, 7, 8, 2, 3, 4, 5, 6 };
            int res = ds.Calculate(numsArray);
            int wait = 18432;

            Assert.AreEqual(wait, res);
        }
    }
}
