// =====================================================================
// SimulationResult.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   A "box" that carries EVERYTHING the simulator produced back to the
//   Simulator page:
//     - the CP lookup table               (table 1)
//     - the customers                     (table 1 and table 2)
//     - one Gantt chart for every server
//     - the performance measures          (averages, utilization ...)
//
//   All times are in MINUTES.
// =====================================================================

namespace QueueingSimulation.Models;

public class SimulationResult
{
    // ---------- Was the simulation successful? ----------
    public bool IsValid = true;
    public string ErrorMessage = "";

    // Extra information shown under the results (empty = nothing to show)
    public string Note = "";

    // ---------- Copy of the settings (used for headings on the page) ----------
    public SimulationSettings Settings = new SimulationSettings();

    // ---------- Tables ----------
    public List<CpRow> CpTable = new List<CpRow>();
    public List<SimCustomer> Customers = new List<SimCustomer>();

    // GanttCharts[0] = boxes of server 1, GanttCharts[1] = boxes of server 2 ...
    public List<List<GanttBlock>> GanttCharts = new List<List<GanttBlock>>();

    // ---------- Performance measures ----------
    public int CustomerCount = 0;               // number of customers simulated

    public double TotalInterArrival = 0;        // sum of inter-arrival times
    public double AvgInterArrival = 0;          // TotalInterArrival / CustomerCount

    public double TotalService = 0;             // sum of service times
    public double AvgService = 0;               // TotalService / CustomerCount

    public double TotalTime = 0;                // end of the last service (length of the simulation)

    // ServerBusyTime[0] = service time given by server 1, and so on
    public List<double> ServerBusyTime = new List<double>();
    public List<double> ServerUtilization = new List<double>();   // busy time / TotalService
    public double SystemUtilization = 0;        // TotalService / (servers * TotalTime)

    // ---------- Graphs (Figure 19.6 of the hand solution) ----------
    public TimeGraph QueueGraph = new TimeGraph();         // queue length over time

    // One utilization graph per server: ServerGraphs[0] = server 1, and so on.
    // Each one is 1 while that server is busy and 0 while it is idle.
    public List<TimeGraph> ServerGraphs = new List<TimeGraph>();

    public double TotalTurnaround = 0;
    public double AvgTurnaround = 0;
    public double TotalWaiting = 0;
    public double AvgWaiting = 0;
    public double TotalResponse = 0;
    public double AvgResponse = 0;

    // ---------- Priority wise (queue discipline "Priority" only) ----------
    // Index = priority: [1] = priority 1, [2] = priority 2, [3] = priority 3 ([0] is not used)
    public int[] PriorityCount = new int[4];              // number of customers with that priority
    public double[] PriorityTurnaround = new double[4];   // sum of their turnaround times
    public double[] PriorityWaiting = new double[4];      // sum of their waiting times
    public double[] PriorityResponse = new double[4];     // sum of their response times

    // ---------- Small "question" methods used by the page ----------
    // They look at the settings that MADE this result, so the tables stay
    // correct even if the user changes a dropdown after clicking Simulate.

    // Was this result made with the Priority queue discipline?
    public bool IsPriority()
    {
        return Settings.Discipline == "Priority";
    }

    // Was this result made with more than one server?
    public bool IsMultiServer()
    {
        return Settings.Servers > 1;
    }
}
