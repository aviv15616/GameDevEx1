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
		long C = long.Parse(Console.ReadLine());

		List<long> budgets = new List<long>();
		long totalBudget = 0;

		for (int i = 0; i < N; i++)
		{
			long B = long.Parse(Console.ReadLine());
			budgets.Add(B);
			totalBudget += B;
		}

		if (totalBudget < C)
		{
			Console.WriteLine("IMPOSSIBLE");
			return;
		}

		budgets.Sort();
		List<long> contributions = new List<long>();
		long remainingCost = C;
		int remainingParticipants = N;

		for (int i = 0; i < N; i++)
		{
			long currentBudget = budgets[i];
			long idealAverage = remainingCost / remainingParticipants;

			if (currentBudget <= idealAverage)
			{
				contributions.Add(currentBudget);
				remainingCost -= currentBudget;
				remainingParticipants--;
			}
			else
			{
				long baseContribution = remainingCost / remainingParticipants;
				long remainder = remainingCost % remainingParticipants;

				for (int j = 0; j < remainingParticipants; j++)
				{
					long contribution = baseContribution;
		
					if (j >= remainingParticipants - remainder)
					{
						contribution++;
					}
					contributions.Add(contribution);
				remainingCost = 0;
				break;
			}
		}

		contributions.Sort();

		foreach (long contribution in contributions)
		{
			Console.WriteLine(contribution);
		}
	}
}