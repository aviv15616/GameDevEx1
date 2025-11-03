using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Don't let the machines win. You are humanity's last hope...
 **/
class Player
{
    static void Main(string[] args)
    {
        int width = int.Parse(Console.ReadLine());  // X axis
        int height = int.Parse(Console.ReadLine()); // Y axis
        List<string> grid = new List<string>();

        for (int i = 0; i < height; i++)
        {
             grid.Add(Console.ReadLine());
        }

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                if (grid[i][j] == '0')
                {
                    // print this node's coordinates
                    Console.Write($"{j} {i}");

                    // find right neighbor
                    int l = j + 1;
                    while (l < width && grid[i][l] != '0')
                        l++;
                    if (l < width)
                        Console.Write($" {l} {i}");
                    else
                        Console.Write(" -1 -1");

                    // find bottom neighbor 
                    int k = i + 1;
                    while (k < height && grid[k][j] != '0')
                        k++;
                    if (k < height)
                        Console.WriteLine($" {j} {k}");
                    else
                        Console.WriteLine(" -1 -1");
                }
            }
        }
    }
}