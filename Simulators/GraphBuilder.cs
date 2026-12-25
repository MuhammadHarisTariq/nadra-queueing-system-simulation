// =====================================================================
// GraphBuilder.cs
// ---------------------------------------------------------------------
// STEP 6 OF THE SIMULATION: the graphs drawn under the Gantt charts
// (queue length Q(t) and server utilization B(t)).
//
//   QUEUE LENGTH GRAPH
//     height = number of customers waiting in the queue at time T
//     a customer is in the queue from his ARRIVAL until his SERVICE START
//
//   SERVER UTILIZATION GRAPHS  (one for every server)
//     height = 1 while the server is busy, 0 while it is idle
//     a server is busy from a SERVICE START until that SERVICE END
//
//   Every block where a graph is above 0 is one shaded area:
//     queue graph    : A1, A2, ...
//     server graphs  : numbering carries on (A3, A4, ... in the hand solution),
//                      server 1 first, then server 2 ...
//   (The area under the queue graph is also the sum of all waiting times.)
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class GraphBuilder
{
    public static void Build(SimulationResult result)
    {
        double endTime = result.TotalTime;   // simulated period: 0 to the last departure

        // ---------- STEP 1: queue length graph ----------
        // +1 when a customer joins the queue, -1 when he leaves it to start service.
        // Customers who start service the moment they arrive never join the queue.
        List<double> queueTimes = new List<double>();
        List<int> queueChanges = new List<int>();

        foreach (SimCustomer c in result.Customers)
        {
            if (c.ServiceStart > c.Arrival)
            {
                queueTimes.Add(c.Arrival);
                queueChanges.Add(+1);
                queueTimes.Add(c.ServiceStart);
                queueChanges.Add(-1);
            }
        }

        result.QueueGraph = MakeGraph(queueTimes, queueChanges, endTime, 1);

        // ---------- STEP 2: one utilization graph for every server ----------
        // For each server: +1 when it starts serving a customer, -1 when it finishes.
        // A server serves one customer at a time, so its graph is only 0 or 1.
        int nextLabel = result.QueueGraph.Areas.Count + 1;   // labels carry on after the queue graph

        for (int s = 1; s <= result.Settings.Servers; s++)
        {
            List<double> busyTimes = new List<double>();
            List<int> busyChanges = new List<int>();

            foreach (SimCustomer c in result.Customers)
            {
                if (c.Server == s)
                {
                    busyTimes.Add(c.ServiceStart);
                    busyChanges.Add(+1);
                    busyTimes.Add(c.ServiceEnd);
                    busyChanges.Add(-1);
                }
            }

            TimeGraph serverGraph = MakeGraph(busyTimes, busyChanges, endTime, nextLabel);
            result.ServerGraphs.Add(serverGraph);

            nextLabel = nextLabel + serverGraph.Areas.Count;
        }

    }

    // Turns "+1 / -1 at time t" changes into a step graph with its shaded areas.
    // firstLabel = number of the first area (1 gives "A1")
    private static TimeGraph MakeGraph(List<double> changeTimes, List<int> changes, double endTime, int firstLabel)
    {
        TimeGraph graph = new TimeGraph();

        // ---------- every time where something happens, in order ----------
        // (0 and the end time are always included, each time only once)
        List<double> times = new List<double>();
        times.Add(0);
        times.Add(endTime);

        foreach (double t in changeTimes)
        {
            if (times.Contains(t) == false)
            {
                times.Add(t);
            }
        }

        times.Sort();
        graph.Times = times;

        // ---------- height of every step ----------
        // The height just after time "start" = all the +1 / -1 that happened up to "start".
        for (int i = 0; i < times.Count - 1; i++)
        {
            double start = times[i];
            int level = 0;

            for (int j = 0; j < changeTimes.Count; j++)
            {
                if (changeTimes[j] <= start)
                {
                    level = level + changes[j];
                }
            }

            graph.Levels.Add(level);

            if (level > graph.MaxLevel)
            {
                graph.MaxLevel = level;
            }
        }

        // ---------- shaded areas (one block for every time the graph is above 0) ----------
        GraphArea open = null;   // the block we are inside right now (null = none)

        for (int i = 0; i < graph.Levels.Count; i++)
        {
            int level = graph.Levels[i];
            double width = times[i + 1] - times[i];

            if (level > 0)
            {
                // graph goes above 0: start a new block
                if (open == null)
                {
                    open = new GraphArea();
                    open.Label = "A" + (firstLabel + graph.Areas.Count);
                    open.Start = times[i];
                    graph.Areas.Add(open);
                }

                // add the area of this step: height x width
                open.Area = open.Area + level * width;
                open.End = times[i + 1];
                graph.TotalArea = graph.TotalArea + level * width;
            }
            else
            {
                // graph is back at 0: the block is finished
                open = null;
            }
        }

        return graph;
    }
}
