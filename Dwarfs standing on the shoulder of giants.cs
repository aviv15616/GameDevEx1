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
	static Dictionary<int, List<int>> graph = new Dictionary<int, List<int>>();
	static Dictionary<int, int> memo = new Dictionary<int, int>();
	static HashSet<int> participants = new HashSet<int>();
	static int FindLongestChain(int person)
	{
		if (memo.ContainsKey(person))
		{
			return memo[person];
		}
		if (!graph.ContainsKey(person) || graph[person].Count == 0)
		{
			memo[person] = 1;
			return 1;
		}
		int maxLen = 0;
		foreach (int influencee in graph[person])
		{
			maxLen = Math.Max(maxLen, FindLongestChain(influencee));
		}
		int result = 1 + maxLen;
		memo[person] = result;
		return result;
	}
	static void Main(string[] args)
	{
		int n = int.Parse(Console.ReadLine()); // the number of relationships of influence
		for (int i = 0; i < n; i++)
		{
			string[] inputs = Console.ReadLine().Split(' ');
			int x = int.Parse(inputs[0]); // a relationship of influence between two people (x influences y)
			int y = int.Parse(inputs[1]);

			if (!graph.ContainsKey(x))
			{
				graph[x] = new List<int>();
			}
			graph[x].Add(y);

			participants.Add(x);
			participants.Add(y);
		}
		int overallMaxChainLength = 0;
		foreach (int person in participants)
		{
			overallMaxChainLength = Math.Max(overallMaxChainLength, FindLongestChain(person));
		}
		// Write an answer using Console.WriteLine()
		// To debug: Console.Error.WriteLine("Debug messages...");

		// The number of people involved in the longest succession of influences
		Console.WriteLine(overallMaxChainLength);
	}
}