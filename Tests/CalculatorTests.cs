using System;
using Xunit;
using BadCalcVeryBad;

namespace BadCalc.Tests
{
    public class CalculatorTests
    {
        [Theory]
        [InlineData("5", "3", "+", 8)]
        [InlineData("10", "4", "+", 14)]
        [InlineData("0", "0", "+", 0)]
        [InlineData("-5", "3", "+", -2)]
        [InlineData("2.5", "3.5", "+", 6)]
        public void ExecuteOperation_Addition_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData("10", "3", "-", 7)]
        [InlineData("5", "5", "-", 0)]
        [InlineData("0", "5", "-", -5)]
        [InlineData("-5", "3", "-", -8)]
        public void ExecuteOperation_Subtraction_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData("5", "3", "*", 15)]
        [InlineData("10", "4", "*", 40)]
        [InlineData("0", "5", "*", 0)]
        [InlineData("-5", "3", "*", -15)]
        [InlineData("2.5", "2", "*", 5)]
        public void ExecuteOperation_Multiplication_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData("10", "2", "/", 5)]
        [InlineData("15", "3", "/", 5)]
        [InlineData("7", "2", "/", 3.5)]
        [InlineData("-10", "2", "/", -5)]
        public void ExecuteOperation_Division_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Fact]
        public void ExecuteOperation_DivisionByZero_ReturnsLargeNumber()
        {
            var result = Calculator.ExecuteOperation("10", "0", "/");
            Assert.True(result > 1000000);
        }

        [Theory]
        [InlineData("2", "3", "^", 8)]
        [InlineData("5", "2", "^", 25)]
        [InlineData("10", "0", "^", 1)]
        [InlineData("3", "4", "^", 81)]
        [InlineData("2", "10", "^", 1024)]
        public void ExecuteOperation_Power_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData("10", "3", "%", 1)]
        [InlineData("15", "4", "%", 3)]
        [InlineData("20", "5", "%", 0)]
        public void ExecuteOperation_Modulo_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData("5", "3", "invalid")]
        [InlineData("10", "2", "?")]
        [InlineData("7", "8", "xyz")]
        public void ExecuteOperation_InvalidOperation_ReturnsZero(string a, string b, string op)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(0, result);
        }

        [Theory]
        [InlineData(9)]
        [InlineData(16)]
        [InlineData(25)]
        [InlineData(0)]
        [InlineData(1)]
        [InlineData(100)]
        [InlineData(144)]
        public void CalculateSquareRoot_PositiveNumbers_ReturnsCorrectResult(double input)
        {
            var result = Calculator.CalculateSquareRoot(input);
            var expected = Math.Sqrt(input);
            Assert.Equal(expected, result, 4);
        }

        [Theory]
        [InlineData(-9)]
        [InlineData(-16)]
        [InlineData(-25)]
        public void CalculateSquareRoot_NegativeNumbers_ReturnsNegativeRoot(double input)
        {
            var result = Calculator.CalculateSquareRoot(input);
            Assert.True(result < 0);
        }

        [Theory]
        [InlineData("5,5", "2,5", "+", 8)]
        [InlineData("10.5", "4.5", "+", 15)]
        [InlineData("3,14", "2,86", "+", 6)]
        public void ExecuteOperation_WithCommaDecimalSeparator_ReturnsCorrectResult(string a, string b, string op, double expected)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.Equal(expected, result, 2);
        }

        [Theory]
        [InlineData("invalid", "5", "+")]
        [InlineData("10", "invalid", "-")]
        [InlineData("", "5", "*")]
        [InlineData("   ", "10", "/")]
        [InlineData(null, "5", "+")]
        public void ExecuteOperation_WithInvalidInput_HandlesGracefully(string a, string b, string op)
        {
            var result = Calculator.ExecuteOperation(a, b, op);
            Assert.True(result >= 0 || result < 0); // Just verify it doesn't throw
        }
    }
}
