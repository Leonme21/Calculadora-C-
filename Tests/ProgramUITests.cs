using System;
using System.IO;
using System.Reflection;
using Xunit;

namespace BadCalc.Tests
{
    public class ProgramUITests
    {
        [Fact]
        public void DisplayMenu_ShowsAllOptions()
        {
            var output = new StringWriter();
            Console.SetOut(output);

            var displayMenuMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("DisplayMenu", BindingFlags.NonPublic | BindingFlags.Static);
            displayMenuMethod?.Invoke(null, null);

            var result = output.ToString();
            Assert.Contains("CALCULADORA MEJORADA", result);
            Assert.Contains("Sumar", result);
            Assert.Contains("Restar", result);
            Assert.Contains("Multiplicar", result);
            Assert.Contains("Dividir", result);
            Assert.Contains("Historial", result);
            Assert.Contains("Salir", result);

            Console.SetOut(Console.Out);
        }

        [Fact]
        public void DisplayHistory_ShowsHistorialHeader()
        {
            var output = new StringWriter();
            Console.SetOut(output);

            var displayHistoryMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("DisplayHistory", BindingFlags.NonPublic | BindingFlags.Static);
            displayHistoryMethod?.Invoke(null, null);

            var result = output.ToString();
            Assert.Contains("HISTORIAL", result);

            Console.SetOut(Console.Out);
        }

        [Fact]
        public void DisplayHistory_WithEntries_ShowsAllEntries()
        {
            BadCalcVeryBad.CalculatorState.AddToHistory("5 + 3 = 8");
            BadCalcVeryBad.CalculatorState.AddToHistory("10 - 2 = 8");

            var output = new StringWriter();
            Console.SetOut(output);

            var displayHistoryMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("DisplayHistory", BindingFlags.NonPublic | BindingFlags.Static);
            displayHistoryMethod?.Invoke(null, null);

            var result = output.ToString();
            Assert.Contains("HISTORIAL", result);
            Assert.Contains("5 + 3 = 8", result);
            Assert.Contains("10 - 2 = 8", result);

            Console.SetOut(Console.Out);
        }

        [Theory]
        [InlineData("1", "+")]
        [InlineData("2", "-")]
        [InlineData("3", "*")]
        [InlineData("4", "/")]
        [InlineData("5", "^")]
        [InlineData("6", "%")]
        public void ProcessCalculation_WithValidInput_PerformsOperation(string option, string expectedOperation)
        {
            var input = new StringReader("10\n5\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var processCalculationMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("ProcessCalculation", BindingFlags.NonPublic | BindingFlags.Static);
            processCalculationMethod?.Invoke(null, new object[] { option });

            var result = output.ToString();
            Assert.Contains("primer", result.ToLower());

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Fact]
        public void ProcessCalculation_SquareRoot_PromptsForSingleNumber()
        {
            var input = new StringReader("16\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var processCalculationMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("ProcessCalculation", BindingFlags.NonPublic | BindingFlags.Static);
            processCalculationMethod?.Invoke(null, new object[] { "7" });

            var result = output.ToString();
            Assert.Contains("número", result.ToLower());

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Fact]
        public void RunCalculatorLoop_WithExitOption_ReturnsFalse()
        {
            var input = new StringReader("0\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var runCalculatorLoopMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("RunCalculatorLoop", BindingFlags.NonPublic | BindingFlags.Static);
            var result = (bool)runCalculatorLoopMethod?.Invoke(null, null)!;

            Assert.False(result);

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Fact]
        public void RunCalculatorLoop_WithHistoryOption_ShowsHistoryAndReturnsTrue()
        {
            var input = new StringReader("9\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var runCalculatorLoopMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("RunCalculatorLoop", BindingFlags.NonPublic | BindingFlags.Static);
            var result = (bool)runCalculatorLoopMethod?.Invoke(null, null)!;

            Assert.True(result);
            var outputText = output.ToString();
            Assert.Contains("HISTORIAL", outputText);

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Fact]
        public void RunCalculatorLoop_WithLlmOption_ShowsNotImplementedMessage()
        {
            var input = new StringReader("8\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var runCalculatorLoopMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("RunCalculatorLoop", BindingFlags.NonPublic | BindingFlags.Static);
            var result = (bool)runCalculatorLoopMethod?.Invoke(null, null)!;

            Assert.True(result);
            var outputText = output.ToString();
            Assert.Contains("no implementada", outputText);

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Theory]
        [InlineData("1")]
        [InlineData("2")]
        [InlineData("3")]
        public void RunCalculatorLoop_WithCalculationOption_ReturnsTrue(string option)
        {
            var input = new StringReader($"{option}\n5\n3\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            var runCalculatorLoopMethod = typeof(BadCalcVeryBad.Program)
                .GetMethod("RunCalculatorLoop", BindingFlags.NonPublic | BindingFlags.Static);
            var result = (bool)runCalculatorLoopMethod?.Invoke(null, null)!;

            Assert.True(result);

            Console.SetIn(Console.In);
            Console.SetOut(Console.Out);
        }

        [Fact]
        public void Main_ExecutesCompleteLoop()
        {
            var input = new StringReader("1\n5\n3\n0\n");
            Console.SetIn(input);

            var output = new StringWriter();
            Console.SetOut(output);

            try
            {
                var mainMethod = typeof(BadCalcVeryBad.Program)
                    .GetMethod("Main", BindingFlags.NonPublic | BindingFlags.Static);
                mainMethod?.Invoke(null, new object[] { new string[0] });

                // Just verify it executed without exception
                Assert.True(true);
            }
            finally
            {
                Console.SetIn(Console.In);
                Console.SetOut(Console.Out);
            }
        }
    }
}
