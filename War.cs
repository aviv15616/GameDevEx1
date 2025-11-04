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
		Queue<string> p1 = new Queue<string>();
		Queue<string> p2 = new Queue<string>();

		int n = int.Parse(Console.ReadLine());
		for (int i = 0; i < n; i++)
			p1.Enqueue(Console.ReadLine());

		int m = int.Parse(Console.ReadLine());
		for (int i = 0; i < m; i++)
			p2.Enqueue(Console.ReadLine());

		// Write an answer using Console.WriteLine()
		// To debug: Console.Error.WriteLine("Debug messages...");

		int rounds = 0;

		while (p1.Count > 0 && p2.Count > 0)
		{
			rounds++;

			List<string> warPile1 = new List<string>();
			List<string> warPile2 = new List<string>();

			string c1 = p1.Dequeue();
			string c2 = p2.Dequeue();
			warPile1.Add(c1);
			warPile2.Add(c2);

			bool war = true;

			while (war)
			{
				int v1 = GetValue(c1);
				int v2 = GetValue(c2);

				if (v1 > v2)
				{
					foreach (var card in warPile1) p1.Enqueue(card);
					foreach (var card in warPile2) p1.Enqueue(card);
					war = false;
				}
				else if (v1 < v2)
				{
					foreach (var card in warPile1) p2.Enqueue(card);
					foreach (var card in warPile2) p2.Enqueue(card);
					war = false;
				}
				else
				{
					if (p1.Count < 4 || p2.Count < 4)
					{
						Console.WriteLine("PAT");
						return;
					}

					for (int i = 0; i < 3; i++)
					{
						warPile1.Add(p1.Dequeue());
						warPile2.Add(p2.Dequeue());
					}

					c1 = p1.Dequeue();
					c2 = p2.Dequeue();
					warPile1.Add(c1);
					warPile2.Add(c2);
				}
			}
		}

		if (p1.Count == 0 && p2.Count == 0)
			Console.WriteLine("PAT");
		else if (p1.Count == 0)
			Console.WriteLine($"2 {rounds}");
		else
			Console.WriteLine($"1 {rounds}");
	}

	static int GetValue(string card)
	{
		var rankValues = new Dictionary<string, int>
		{
			{ "2", 2 }, { "3", 3 }, { "4", 4 }, { "5", 5 },
			{ "6", 6 }, { "7", 7 }, { "8", 8 }, { "9", 9 },
			{ "10", 10 }, { "J", 11 }, { "Q", 12 }, { "K", 13 }, { "A", 14 }
		};

		string rank = card.Substring(0, card.Length - 1);
		return rankValues[rank];
	}
}
