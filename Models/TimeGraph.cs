// =====================================================================
// TimeGraph.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   A "step" graph of something that changes with simulation time T,
//   like the QUEUE LENGTH and FACILITY UTILIZATION graphs of the hand
//   solution (Figure 19.6).
//
//   The graph is stored as steps:
//       from Times[0] to Times[1] the height is Levels[0]
//       from Times[1] to Times[2] the height is Levels[1]   ... and so on
//   The last time in Times is the end of the simulation.

// =====================================================================

namespace QueueingSimulation.Models;

public class TimeGraph
{
    // Times where the height changes (first = 0, last = end of the simulation)
    public List<double> Times = new List<double>();

    // Height of every step (one less item than Times)
    public List<int> Levels = new List<int>();

    // The shaded blocks: A1, A2 ...
    public List<GraphArea> Areas = new List<GraphArea>();

    public double TotalArea = 0;   // A1 + A2 + ...
    public int MaxLevel = 0;       // highest point of the graph
}
