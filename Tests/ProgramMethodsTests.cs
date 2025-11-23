using System;
using System.IO;
using Xunit;
using BadCalcVeryBad;

namespace BadCalc.Tests
{
    public class ProgramMethodsTests
    {
        [Theory]
        [InlineData("1", "+")]
        [InlineData("2", "-")]
        [InlineData("3", "*")]
        [InlineData("4", "/")]
        [InlineData("5", "^")]
        [InlineData("6", "%")]
        [InlineData("7", "sqrt")]
        [InlineData("invalid", "")]
        public void GetOperationSymbol_ReturnsCorrectOperator(string input, string expected)
        {
            // Usar reflexión para llamar al método privado
            var method = typeof(Program).GetMethod("GetOperationSymbol", 
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            
            var result = (string)method.Invoke(null, new object[] { input });
            
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("5", 5)]
        [InlineData("10.5", 10.5)]
        [InlineData("5,5", 5.5)]
        [InlineData("invalid", 0)]
        [InlineData("", 0)]
        [InlineData(null, 0)]
        public void ParseInput_ParsesCorrectly(string input, double expected)
        {
            var method = typeof(Program).GetMethod("ParseInput",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            
            var result = (double)method.Invoke(null, new object[] { input });
            
            Assert.Equal(expected, result, 4);
        }

        [Fact]
        public void SaveToHistory_AddsToCalculatorState()
        {
            var initialCount = CalculatorState.History.Count;
            
            var method = typeof(Program).GetMethod("SaveToHistory",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            
            method.Invoke(null, new object[] { "10", "5", "+", 15.0 });
            
            Assert.True(CalculatorState.History.Count > initialCount);
        }

        [Fact]
        public void SaveHistoryToFile_CreatesFile()
        {
            var tempFile = "leftover.tmp";
            
            // Asegurar que el archivo no existe
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }

            var method = typeof(Program).GetMethod("SaveHistoryToFile",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            
            method.Invoke(null, null);
            
            Assert.True(File.Exists(tempFile));
            
            // Limpiar
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }
}
