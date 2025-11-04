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
class Player
{
	static void Main(string[] args)
	{
		string[] inputs;
		inputs = Console.ReadLine().Split(' ');
		int W = int.Parse(inputs[0]); // width of the building.
		int H = int.Parse(inputs[1]); // height of the building.
		int N = int.Parse(Console.ReadLine()); // maximum number of turns before game over.
		inputs = Console.ReadLine().Split(' ');
		int X0 = int.Parse(inputs[0]);
		int Y0 = int.Parse(inputs[1]);
		int minX = 0, maxX = W - 1;
		int minY = 0, maxY = H - 1;
		// game loop
		while (true)
		{
			string bombDir = Console.ReadLine();
			if (bombDir.Contains("U")) maxY = Y0 - 1;
			else if (bombDir.Contains("D")) minY = Y0 + 1;
			if (bombDir.Contains("L")) maxX = X0 - 1;
			else if (bombDir.Contains("R")) minX = X0 + 1;
			X0 = (minX + maxX) / 2;
			Y0 = (minY + maxY) / 2;
			Console.WriteLine($"{X0} {Y0}");
		}
	}
}