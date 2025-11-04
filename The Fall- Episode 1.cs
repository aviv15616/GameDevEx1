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
		int W = int.Parse(inputs[0]); // number of columns.
		int H = int.Parse(inputs[1]); // number of rows.
		int[,] grid = new int[H, W];
		for (int i = 0; i < H; i++)
		{
			string LINE = Console.ReadLine(); // represents a line in the grid and contains W integers. Each integer represents one room of a given type.
			var parts = LINE.Split(' ');
			for (int j = 0; j < W; j++) grid[i, j] = int.Parse(parts[j]);
		}
		int EX = int.Parse(Console.ReadLine()); // the coordinate along the X axis of the exit (not useful for this first mission, but must be read).

		var S = new Dictionary<int, Dictionary<string, string>>
		{
			{1, new Dictionary<string, string>{{"LEFT","DOWN"},{"RIGHT","DOWN"},{"TOP","DOWN"}}},
			{2, new Dictionary<string, string>{{"LEFT","RIGHT"},{"RIGHT","LEFT"}}},
			{3, new Dictionary<string, string>{{"TOP","DOWN"}}},
			{4, new Dictionary<string, string>{{"TOP","LEFT"},{"RIGHT","DOWN"}}},
			{5, new Dictionary<string, string>{{"TOP","RIGHT"},{"LEFT","DOWN"}}},
			{6, new Dictionary<string, string>{{"LEFT","RIGHT"},{"RIGHT","LEFT"}}},
			{7, new Dictionary<string, string>{{"TOP","DOWN"},{"RIGHT","DOWN"}}},
			{8, new Dictionary<string, string>{{"RIGHT","DOWN"},{"LEFT","DOWN"}}},
			{9, new Dictionary<string, string>{{"TOP","DOWN"},{"LEFT","DOWN"}}},
			{10,new Dictionary<string, string>{{"TOP","LEFT"}}},
			{11,new Dictionary<string, string>{{"TOP","RIGHT"}}},
			{12,new Dictionary<string, string>{{"RIGHT","DOWN"}}},
			{13,new Dictionary<string, string>{{"LEFT","DOWN"}}},
		};

		// game loop
		while (true)
		{
			inputs = Console.ReadLine().Split(' ');
			int XI = int.Parse(inputs[0]);
			int YI = int.Parse(inputs[1]);
			string POS = inputs[2];

			int type = grid[YI, XI];
			string dir = S[type][POS];

			if (dir == "DOWN") YI += 1;
			else if (dir == "LEFT") XI -= 1;
			else if (dir == "RIGHT") XI += 1;

			// Write an action using Console.WriteLine()
			// To debug: Console.Error.WriteLine("Debug messages...");


			// One line containing the X Y coordinates of the room in which you believe Indy will be on the next turn.
			Console.WriteLine(XI + " " + YI);
		}
	}
}
