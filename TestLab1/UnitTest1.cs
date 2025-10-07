using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using CalcClassBr;   

namespace TestLab1
{
    [TestClass]
    public class UnitTest1
    {
        public TestContext TestContext { get; set; }

        [DataSource(
            "System.Data.SqlClient",
            @"Server=ZEERO\SQLEXPRESS;Database=Test_Lab;Integrated Security=True;",
            "AbsTestData",
            DataAccessMethod.Sequential)]
        [TestMethod]

        public void Calc_Abs_FromDB()
        {
            long input = (long)TestContext.DataRow["InputValue"];
            object expectedObj = TestContext.DataRow["ExpectedValue"];
            bool isExpectedNull = Convert.IsDBNull(expectedObj);

            try
            {
                int actual = CalcClass.ABS(input);

                Assert.IsFalse(isExpectedNull, "Очікувався виняток (ExpectedValue=NULL), але метод повернув значення.");

                int expected = Convert.ToInt32(expectedObj);

                Assert.AreEqual(expected, actual);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Assert.IsTrue(isExpectedNull, "Неочікуваний виняток. Очікувалося числове значення.");
                Assert.IsTrue(ex.Message.Contains("Error 06"));
            }
        }
    }
}