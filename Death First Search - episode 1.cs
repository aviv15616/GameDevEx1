using System;
using System.Collections.Generic;

class Player
{
	static void Main(string[] args)
	{
		string[] inputs = Console.ReadLine().Split(' ');
		int N = int.Parse(inputs[0]); // total number of nodes
		int L = int.Parse(inputs[1]); // number of links
		int E = int.Parse(inputs[2]); // number of gateways

		Dictionary<int, List<int>> graph = new Dictionary<int, List<int>>();
		HashSet<int> gateways = new HashSet<int>();

		// Build graph
		for (int i = 0; i < L; i++)
		{
			inputs = Console.ReadLine().Split(' ');
			int N1 = int.Parse(inputs[0]);
			int N2 = int.Parse(inputs[1]);
			if (!graph.ContainsKey(N1)) graph[N1] = new List<int>();
			if (!graph.ContainsKey(N2)) graph[N2] = new List<int>();
			graph[N1].Add(N2);
			graph[N2].Add(N1);
		}

		// Read gateways
		for (int i = 0; i < E; i++)
		{
			int EI = int.Parse(Console.ReadLine());
			gateways.Add(EI);
		}

		// Game loop
		while (true)
		{
			int SI = int.Parse(Console.ReadLine()); // Agent position
			bool cutLink = false;

			// If agent directly next to a gateway, sever that link immediately
			foreach (int gate in gateways)
			{
				if (graph.ContainsKey(SI) && graph[SI].Contains(gate))
				{
					Console.WriteLine($"{SI} {gate}");
					graph[SI].Remove(gate);
					graph[gate].Remove(SI);
					cutLink = true;
					break;
				}
			}

			// Otherwise choose search algorithm
			if (!cutLink)
			{
				//----------------------------
				//  BFS VERSION(default)
				// ----------------------------
				List<int> path = BFS(graph, SI, gateways);
				if (path != null && path.Count >= 2)
				{
					int a = path[path.Count - 2]; // node before gateway
					int b = path[path.Count - 1]; // gateway
					Console.WriteLine($"{a} {b}");
					graph[a].Remove(b);
					graph[b].Remove(a);
				}

				// ----------------------------
				//  DFS VERSION (2nd option)
				// ----------------------------
				//HashSet<int> visited = new HashSet<int>();
				//List<int> path = new List<int>();

				//DFS(graph, SI, visited, path, gateways);
				//if (path.Count >= 2)
				//{
				//	int a = path[path.Count - 2];
				//	int b = path[path.Count - 1];
				//	Console.WriteLine($"{a} {b}");
				//	graph[a].Remove(b);
				//	graph[b].Remove(a);
				//}
			}
		}
	}

	 //----------------------------
	 // Breadth-First Search(BFS)
	 //----------------------------
	 static List<int> BFS(Dictionary<int, List<int>> graph, int start, HashSet<int> gateways)
	{
		Queue<int> queue = new Queue<int>();
		Dictionary<int, int> prev = new Dictionary<int, int>();
		HashSet<int> visited = new HashSet<int>();
		queue.Enqueue(start);
		visited.Add(start);

		int foundGateway = -1;

		while (queue.Count > 0)
		{
			int node = queue.Dequeue();

			if (gateways.Contains(node))
			{
				foundGateway = node;
				break;
			}

			foreach (int neighbor in graph[node])
			{
				if (!visited.Contains(neighbor))
				{
					visited.Add(neighbor);
					prev[neighbor] = node;
					queue.Enqueue(neighbor);
				}
			}
		}

		if (foundGateway == -1)
			return null;

		// reconstruct path
		List<int> path = new List<int>();
		int cur = foundGateway;
		while (true)
		{
			path.Add(cur);
			if (cur == start) break;
			cur = prev[cur];
		}
		path.Reverse();
		return path;
	}

	// ----------------------------
	// Depth-First Search (DFS)
	// ----------------------------
	//static bool DFS(Dictionary<int, List<int>> graph, int current, HashSet<int> visited, List<int> path, HashSet<int> gateways)
	//{
	//	visited.Add(current);
	//	path.Add(current);

	//	// stop if we reached a gateway
	//	if (gateways.Contains(current))
	//		return true;

	//	foreach (int neighbor in graph[current])
	//	{
	//		if (!visited.Contains(neighbor))
	//		{
	//			if (DFS(graph, neighbor, visited, path, gateways))
	//				return true;
	//		}
	//	}

	//	// backtrack
	//	path.RemoveAt(path.Count - 1);
	//	return false;
	//}


}
