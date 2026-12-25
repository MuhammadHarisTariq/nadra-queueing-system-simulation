// =====================================================================
// GraphArea.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   ONE shaded block under a time graph, like "A1 = 3.73" in the hand
//   solution. A block starts when the graph rises above 0 and ends when
//   it drops back to 0.
//
//        2 |            ____
//        1 |     _     |    |__
//        0 |____| |____|       |____
//               A1        A2
// =====================================================================

namespace QueueingSimulation.Models;

public class GraphArea
{
    public string Label = "";   // "A1", "A2" ...
    public double Start = 0;    // time the block starts
    public double End = 0;      // time the block ends
    public double Area = 0;     // area of the block = sum of (height * width) of its steps
}
