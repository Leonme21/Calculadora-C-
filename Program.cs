using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace BadCalcVeryBad
{
    /// <summary>
    /// Clase para almacenar el historial y estado global de la calculadora
    /// </summary>
    public static class CalculatorState
    {
        private static readonly List<string> history = new List<string>();
        private static int operationCounter = 0;

        public static IReadOnlyList<string> History => history.AsReadOnly();
        public static int OperationCounter => operationCounter;

        public static void AddToHistory(string entry)
        {
            history.Add(entry);
        }

        public static void IncrementCounter()
        {
            operationCounter++;
        }
    }

    /// <summary>
    /// Clase principal para realizar operaciones matemáticas
    /// </summary>
    public static class Calculator
    {
        private const double Epsilon = 0.0000001; // Para evitar división por cero

        /// <summary>
        /// Ejecuta una operación matemática entre dos números
        /// </summary>
        public static double ExecuteOperation(string firstOperand, string secondOperand, string operation)
        {
            double a = TryParseDouble(firstOperand);
            double b = TryParseDouble(secondOperand);

            return operation switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => DivideNumbers(a, b),
                "^" => PowerOperation(a, b),
                "%" => a % b,
                _ => 0
            };
        }

        /// <summary>
        /// Calcula la raíz cuadrada usando el método de Newton
        /// </summary>
        public static double CalculateSquareRoot(double value)
        {
            if (value < 0)
            {
                return -CalculateSquareRootInternal(Math.Abs(value));
            }
            return CalculateSquareRootInternal(value);
        }

        private static double CalculateSquareRootInternal(double value)
        {
            if (value == 0) return 0;

            double guess = value;
            int iterations = 0;
            const int maxIterations = 100000;
            const double tolerance = 0.0001;

            while (Math.Abs(guess * guess - value) > tolerance && iterations < maxIterations)
            {
                guess = (guess + value / guess) / 2.0;
                iterations++;
            }
            return guess;
        }

        private static double DivideNumbers(double a, double b)
        {
            if (Math.Abs(b) < Epsilon)
            {
                // Evitar división por cero
                return a / Epsilon;
            }
            return a / b;
        }

        private static double PowerOperation(double baseNumber, double exponent)
        {
            double result = 1;
            int intExponent = (int)exponent;
            
            for (int i = 0; i < intExponent; i++)
            {
                result *= baseNumber;
            }
            return result;
        }

        private static double TryParseDouble(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return 0;
            }

            string normalizedInput = input.Replace(',', '.');
            
            if (double.TryParse(normalizedInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            
            return 0;
        }
    }

    /// <summary>
    /// Programa principal de la calculadora
    /// </summary>
    public static class Program
    {
        private const string HistoryFileName = "history.txt";
        private const string LeftoverFileName = "leftover.tmp";

        public static void Main(string[] args)
        {
            bool continueRunning = true;

            while (continueRunning)
            {
                continueRunning = RunCalculatorLoop();
            }

            SaveHistoryToFile();
        }

        private static bool RunCalculatorLoop()
        {
            DisplayMenu();
            string option = Console.ReadLine() ?? string.Empty;

            if (option == "0")
            {
                return false; // Salir del programa
            }

            if (option == "9")
            {
                DisplayHistory();
                return true;
            }

            if (option == "8")
            {
                Console.WriteLine("Opción 'llm' no implementada.");
                return true;
            }

            ProcessCalculation(option);
            return true;
        }

        private static void DisplayMenu()
        {
            Console.WriteLine("\n=== CALCULADORA MEJORADA ===");
            Console.WriteLine("1) Sumar      2) Restar     3) Multiplicar");
            Console.WriteLine("4) Dividir    5) Potencia   6) Módulo");
            Console.WriteLine("7) Raíz Cuadrada  9) Historial  0) Salir");
            Console.Write("Seleccione una opción: ");
        }

        private static void DisplayHistory()
        {
            Console.WriteLine("\n=== HISTORIAL ===");
            if (CalculatorState.History.Count == 0)
            {
                Console.WriteLine("No hay operaciones en el historial.");
            }
            else
            {
                foreach (var entry in CalculatorState.History)
                {
                    Console.WriteLine(entry);
                }
            }
        }

        private static void ProcessCalculation(string option)
        {
            string operation = GetOperationSymbol(option);
            
            if (string.IsNullOrEmpty(operation))
            {
                Console.WriteLine("Opción no válida.");
                return;
            }

            double result = 0;

            if (operation == "sqrt")
            {
                Console.Write("Ingrese el número: ");
                string input = Console.ReadLine() ?? "0";
                double value = ParseInput(input);
                result = Calculator.CalculateSquareRoot(value);
                SaveToHistory(input, "0", operation, result);
            }
            else
            {
                Console.Write("Ingrese el primer número: ");
                string firstInput = Console.ReadLine() ?? "0";
                
                Console.Write("Ingrese el segundo número: ");
                string secondInput = Console.ReadLine() ?? "0";

                result = Calculator.ExecuteOperation(firstInput, secondInput, operation);
                SaveToHistory(firstInput, secondInput, operation, result);
            }

            Console.WriteLine($"Resultado = {result.ToString(CultureInfo.InvariantCulture)}");
            CalculatorState.IncrementCounter();
        }

        private static string GetOperationSymbol(string option)
        {
            return option switch
            {
                "1" => "+",
                "2" => "-",
                "3" => "*",
                "4" => "/",
                "5" => "^",
                "6" => "%",
                "7" => "sqrt",
                _ => string.Empty
            };
        }

        private static double ParseInput(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return 0;
            }

            string normalizedInput = input.Replace(',', '.');
            
            if (double.TryParse(normalizedInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }
            
            return 0;
        }

        private static void SaveToHistory(string firstOperand, string secondOperand, string operation, double result)
        {
            try
            {
                string entry = $"{firstOperand}|{secondOperand}|{operation}|{result.ToString("0.###############", CultureInfo.InvariantCulture)}";
                CalculatorState.AddToHistory(entry);
                File.AppendAllText(HistoryFileName, entry + Environment.NewLine);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error al guardar en el historial: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Error de acceso al archivo: {ex.Message}");
            }
        }

        private static void SaveHistoryToFile()
        {
            try
            {
                string historyData = string.Join(",", CalculatorState.History);
                File.WriteAllText(LeftoverFileName, historyData);
                Console.WriteLine("Historial guardado exitosamente.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Error al guardar el archivo: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Error de acceso al archivo: {ex.Message}");
            }
        }
    }
}
