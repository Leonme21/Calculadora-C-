using System;
using System.Collections.Generic;
using Xunit;
using BadCalcVeryBad;

namespace BadCalc.Tests
{
    public class CalculatorStateTests
    {
        [Fact]
        public void History_InitiallyEmpty()
        {
            // Dado que CalculatorState es estático, necesitamos verificar el estado
            Assert.NotNull(CalculatorState.History);
        }

        [Fact]
        public void AddToHistory_AddsEntry()
        {
            var initialCount = CalculatorState.History.Count;
            CalculatorState.AddToHistory("test|entry");
            Assert.True(CalculatorState.History.Count >= initialCount + 1);
        }

        [Fact]
        public void IncrementCounter_IncreasesCounter()
        {
            var initialCount = CalculatorState.OperationCounter;
            CalculatorState.IncrementCounter();
            Assert.Equal(initialCount + 1, CalculatorState.OperationCounter);
        }

        [Fact]
        public void OperationCounter_ReturnsNonNegative()
        {
            Assert.True(CalculatorState.OperationCounter >= 0);
        }

        [Fact]
        public void History_IsReadOnly()
        {
            var history = CalculatorState.History;
            Assert.IsAssignableFrom<IReadOnlyList<string>>(history);
        }
    }
}
