using System;
using System.Linq;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;

/**
 * Auto-generated code below aims at helping you parse
 * the standard input according to the problem statement.
 **/
class Solution
{
    static void Main(string[] args)
    {
        string[] inputs = Console.ReadLine().Split(' ');
        int L = int.Parse(inputs[0]);
        int H = int.Parse(inputs[1]);
        var glyphLines = new List<string>();
        for (int i = 0; i < H; i++)
        {
            string numeral = Console.ReadLine();
            glyphLines.Add(numeral);
        }
        int S1 = int.Parse(Console.ReadLine());
        var num1All = new List<string>();
        for (int i = 0; i < S1; i++)
        {
            string num1Line = Console.ReadLine();
            num1All.Add(num1Line);
        }
        int S2 = int.Parse(Console.ReadLine());
        var num2All = new List<string>();
        for (int i = 0; i < S2; i++)
        {
            string num2Line = Console.ReadLine();
            num2All.Add(num2Line);
        }
        string operation = Console.ReadLine();

        var valueToGlyph = new Dictionary<int, string[]>();
        var glyphToValue = new Dictionary<string, int>();
        for (int v = 0; v < 20; v++)
        {
            var block = new string[H];
            for (int r = 0; r < H; r++)
            {
                block[r] = glyphLines[r].Substring(v * L, L);
            }
            valueToGlyph[v] = block;
            var key = string.Join("\n", block);
            glyphToValue[key] = v;
        }

        Func<List<string>, BigInteger> parseNumber = lines =>
        {
            int digits = lines.Count / H;
            BigInteger result = 0;
            for (int d = 0; d < digits; d++)
            {
                var block = new string[H];
                for (int r = 0; r < H; r++)
                {
                    block[r] = lines[d * H + r];
                }
                var key = string.Join("\n", block);
                int val = glyphToValue[key];
                result = result * 20 + val;
            }
            return result;
        };

        BigInteger a = parseNumber(num1All);
        BigInteger b = parseNumber(num2All);

        BigInteger res = 0;
        if (operation == "+") res = a + b;
        else if (operation == "-") res = a - b;
        else if (operation == "*") res = a * b;
        else if (operation == "/") res = a / b;

        var outDigits = new List<int>();
        if (res == 0)
        {
            outDigits.Add(0);
        }
        else
        {
            if (res < 0) res = 0;
            var stack = new Stack<int>();
            while (res > 0)
            {
                BigInteger q = res / 20;
                int rem = (int)(res - q * 20);
                stack.Push(rem);
                res = q;
            }
            while (stack.Count > 0) outDigits.Add(stack.Pop());
        }

        foreach (int v in outDigits)
        {
            var block = valueToGlyph[v];
            for (int r = 0; r < H; r++) Console.WriteLine(block[r]);
        }
    }
}
