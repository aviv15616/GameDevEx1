using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        int N = int.Parse(Console.ReadLine());
        var jobs = new List<(long s, long e)>(N);
        for (int i = 0; i < N; i++)
        {
            string[] inputs = Console.ReadLine().Split(' ');
            int J = int.Parse(inputs[0]);
            int D = int.Parse(inputs[1]);
            jobs.Add((J, (long)J + D));
        }

        // Write an answer using Console.WriteLine()
        // To debug: Console.Error.WriteLine("Debug messages...");

        jobs.Sort((a, b) =>
        {
            int cmp = a.e.CompareTo(b.e);
            return cmp != 0 ? cmp : a.s.CompareTo(b.s);
        });
        long count = 0;
        long curEnd = long.MinValue;
        foreach (var job in jobs)
        {
            if (job.s >= curEnd)
            {
                count++;
                curEnd = job.e;
            }
        }
        Console.WriteLine(count);
    }
}
