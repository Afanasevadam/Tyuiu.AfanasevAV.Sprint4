using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using Tyuiu.AfanasevAV.Sprint4.Task5.V22.Lib;

namespace Tyuiu.AfanasevAV.Sprint4.Task5.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] mas2 = new int[5, 5] { { -8,  1,  2,  3,  4 },
                                          {  5, -6,  7,  8,  9 },
                                          {  0, -1, -2,  3,  4 },
                                          {  5,  6, -7,  8,  9 },
                                          {  1,  2,  3, -4,  5 } };

            int res = ds.Calculate(mas2);
            int wait = 6;

            Assert.AreEqual(wait, res);
        }
    }
}
