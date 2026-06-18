using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.BogunovaEV.Sprint2.Task6.V12.Lib;
namespace Tyuiu.BogunovaEV.Sprint2.Task6.V12.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            var ds = new DataService();

            Assert.AreEqual("16.10.2025", ds.FindDateOfPreviousDay(2025, 10, 17));
        }
    }
}