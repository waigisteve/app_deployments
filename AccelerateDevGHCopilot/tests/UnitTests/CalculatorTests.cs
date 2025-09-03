using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace UnitTests
{
    [TestClass]
    public class CalculatorTests
    {
        [TestMethod]
        public void Add_ReturnsCorrectSum()
        {
            var calc = new Calculator();
            Assert.AreEqual(5, calc.Add(2, 3));
            Assert.AreEqual(-1, calc.Add(-2, 1));
        }

        [TestMethod]
        public void Subtract_ReturnsCorrectDifference()
        {
            var calc = new Calculator();
            Assert.AreEqual(1, calc.Subtract(3, 2));
            Assert.AreEqual(-3, calc.Subtract(-2, 1));
        }

        [TestMethod]
        public void Multiply_ReturnsCorrectProduct()
        {
            var calc = new Calculator();
            Assert.AreEqual(6, calc.Multiply(2, 3));
            Assert.AreEqual(-2, calc.Multiply(-2, 1));
        }

        [TestMethod]
        public void Divide_ReturnsCorrectQuotient()
        {
            var calc = new Calculator();
            Assert.AreEqual(2, calc.Divide(6, 3));
            Assert.AreEqual(-2, calc.Divide(-6, 3));
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsException()
        {
            var calc = new Calculator();
            Assert.ThrowsExactly<System.DivideByZeroException>(() => calc.Divide(1, 0));
        }

        [TestMethod]
        public void Factorial_ReturnsCorrectResult()
        {
            var calc = new Calculator();
            Assert.AreEqual(120, calc.Factorial(5));
            Assert.AreEqual(1, calc.Factorial(0));
        }

        [TestMethod]
        public void Factorial_Negative_ThrowsException()
        {
            var calc = new Calculator();
            Assert.ThrowsExactly<System.ArgumentException>(() => calc.Factorial(-1));
        }

    }

    internal class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
        public int Divide(int a, int b)
        {
            if (b == 0)
                throw new System.DivideByZeroException();
            return a / b;
        }
        public int Factorial(int n)
        {
            if (n < 0)
                throw new System.ArgumentException("Negative input not allowed.");
            int result = 1;
            for (int i = 1; i <= n; i++)
                result *= i;
            return result;
        }
    }
}
