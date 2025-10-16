using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ClassLibrary1;

namespace test
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestMethod1()
        {
            IFigure[] fig = { new Triangle(1.0, 1.0, 1.0), new Triangle(3.0, 4.0, 5.0), new Circle(1.0), new Circle(2.0) };
            double[] results = {0.4330127019, 6, Math.PI, Math.PI * 4};
            for (int i=0; i<fig.Length;i++)
            {
                Assert.AreEqual(fig[i].S(), results[i], 0.01, "Тест площади не пройден");
                if (fig[i].GetType() == typeof(Triangle)) Assert.AreEqual(((Triangle)fig[i]).IsRightAngled(), i%2==1 , "Тест прямоты не пройден");
            }
        }
    }
}
