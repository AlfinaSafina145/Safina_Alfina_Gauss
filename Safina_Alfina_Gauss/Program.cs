using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using System.Text;

namespace GaussMethod
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string[] files = Directory.GetFiles("input", "*.txt");

            if (files.Length == 0)
            {
                Console.WriteLine("В папке input нет ни одного файла!");
                return;
            }
            string filePath = files[0];


            string[] lines = File.ReadAllLines(filePath);
            List<double[]> validRows = new List<double[]>();

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                string[] numbers = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                double[] rowValues = new double[numbers.Length];
                for (int i = 0; i < numbers.Length; i++)
                {
                    rowValues[i] = double.Parse(numbers[i], CultureInfo.InvariantCulture);
                }
                validRows.Add(rowValues);
            }

            int n = validRows.Count;
            if (n == 0) { Console.WriteLine("Файл пуст!"); return; }

            for (int i = 0; i < n; i++)
            {
                if (validRows[i].Length != n + 1)
                {
                    Console.WriteLine("Ошибка: матрица должна быть расширенной (n строк, n+1 столбцов).");
                    return;
                }
            }

            double[,] matrix = new double[n, n + 1];
            double[,] original = new double[n, n + 1];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j <= n; j++)
                {
                    matrix[i, j] = validRows[i][j];
                    original[i, j] = validRows[i][j];
                }
            }

            List<string> outputLog = new List<string>();
            outputLog.Add("Исходная матрица:");
            PrintMatrix(matrix, n, outputLog);

            int row = 0;
            for (int col = 0; col < n && row < n; col++)
            {
                int maxRow = row;
                for (int k = row + 1; k < n; k++)
                {
                    if (Math.Abs(matrix[k, col]) > Math.Abs(matrix[maxRow, col]))
                        maxRow = k;
                }

                if (Math.Abs(matrix[maxRow, col]) < 1e-9) continue;

                if (maxRow != row)
                {
                    for (int j = 0; j <= n; j++)
                    {
                        double temp = matrix[row, j];
                        matrix[row, j] = matrix[maxRow, j];
                        matrix[maxRow, j] = temp;
                    }
                    outputLog.Add($"Перестановка строк {row + 1} и {maxRow + 1}");
                    PrintMatrix(matrix, n, outputLog);
                }

                for (int k = row + 1; k < n; k++)
                {
                    double factor = matrix[k, col] / matrix[row, col];
                    if (Math.Abs(factor) < 1e-9) continue;

                    for (int j = col; j <= n; j++)
                    {
                        matrix[k, j] -= factor * matrix[row, j];
                    }
                    outputLog.Add($"Строка {k + 1} - ({factor:F2}) * Строка {row + 1}");
                    PrintMatrix(matrix, n, outputLog);
                }
                row++;
            }

            bool noSolution = false;
            bool infiniteSolutions = false;

            for (int r = row; r < n; r++)
            {
                if (Math.Abs(matrix[r, n]) > 1e-9)
                    noSolution = true;
                else
                    infiniteSolutions = true;
            }

            if (noSolution)
            {
                outputLog.Add("\nСистема несовместна: решений нет.");
            }
            else if (infiniteSolutions)
            {
                outputLog.Add("\nСистема имеет бесконечно много решений (есть свободные переменные).");
            }
            else
            {
                double[] x = new double[n];
                for (int i = n - 1; i >= 0; i--)
                {
                    double sum = 0;
                    for (int j = i + 1; j < n; j++)
                    {
                        sum += matrix[i, j] * x[j];
                    }
                    x[i] = (matrix[i, n] - sum) / matrix[i, i];
                }

                outputLog.Add("\nКорни системы:");
                for (int i = 0; i < n; i++)
                {
                    outputLog.Add($"x{i + 1} = {x[i]:F4}");
                }

                outputLog.Add("\nПроверка (Ax - b):");
                for (int i = 0; i < n; i++)
                {
                    double ax = 0;
                    for (int j = 0; j < n; j++)
                    {
                        ax += original[i, j] * x[j];
                    }
                    double diff = ax - original[i, n];
                    outputLog.Add($"Строка {i + 1}: {diff:E2}");
                }
            }

            File.WriteAllLines("output.txt", outputLog);
            foreach (string s in outputLog) Console.WriteLine(s);

            Console.WriteLine("\nРезультат сохранен в output.txt");
            Console.ReadLine();
        }

        static void PrintMatrix(double[,] mat, int n, List<string> log)
        {
            for (int i = 0; i < n; i++)
            {
                string rowStr = "";
                for (int j = 0; j <= n; j++)
                {
                    rowStr += $"{mat[i, j],8:F2} ";
                }
                log.Add(rowStr);
            }
            log.Add("-------------------------");
        }
    }
}
