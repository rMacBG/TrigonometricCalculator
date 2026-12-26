using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trigonometric_functions_claculator.Core
{
    public static class ConsoleGraphRenderer
    {

        public static void Draw(List<GraphSample> samples, double minY = -3.0, double maxY = 3.0, int rows = 15, double? highlightDeg = null)
        {
            int cols = samples.Count;

            char[,] grid = new char[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    grid[i, j] = ' ';
                }
                continue;
            }
            int zeroRow = (int)Math.Round((maxY - 0.0) / (maxY - minY) * (rows - 1));
            if (zeroRow >= 0 && zeroRow < rows)
            {
                for (int i = 0; i < cols; i++)
                {
                    grid[zeroRow, i] = '-';
                }
            }

            for (int i = 0; i < cols; i++)
            {
                if (Math.Abs(samples[i].degrees) < 1e-9)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        grid[j, i] = grid[j, i] == '-' ? '+' : '|';
                    }
                }
            }

            for (int i = 0; i < cols; i++)
            {
                if (samples[i].isAsymptote)
                {
                    for (int j = 0; j < rows; j++)
                    {
                        grid[j, i] = ':';
                    }
                    continue;
                }

                if (samples[i].Value is double y && y >= minY && y <= maxY)
                {
                    int row = (int)Math.Round((maxY - y) / (maxY - minY) * (rows - 1));
                    grid[row, i] = '*';

                }
            }

            int highlightCol = -1;
            if (highlightDeg is double targetDeg && cols > 0)
            {
                double bestDistance = double.MaxValue;
                for (int i = 0; i < cols; i++)
                {
                    double distance = Math.Abs(samples[i].degrees - targetDeg);
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        highlightCol = i;
                    }
                }

                GraphSample marked = samples[highlightCol];
                if (!marked.isAsymptote && marked.Value is double y && y >= minY && y <= maxY)
                {
                    int row = (int)Math.Round((maxY - y) / (maxY - minY) * (rows - 1));
                    grid[row, highlightCol] = 'O';

                    if (highlightCol > 0 && grid[row, highlightCol - 1] == '*')
                    {
                        grid[row, highlightCol - 1] = ' ';
                    }

                    if (highlightCol < cols - 1 && grid[row, highlightCol + 1] == '*')
                    {
                        grid[row, highlightCol + 1] = ' ';
                    }

                }
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Console.Write(grid[r, c]);
                }
                Console.WriteLine();
            }

            if (highlightDeg is double deg && highlightCol >= 0)
            {
                GraphSample marked = samples[highlightCol];
                string label = marked.isAsymptote
                    ? "undefined (vertical asymptote)"
                    : $"{marked.Value:F4}";
                Console.WriteLine($"Marked near {deg}° (column {marked.degrees}°): {label}");
            }
        }

    }
}

