// =====================================================================
// SimulationStatistics.cs
// ---------------------------------------------------------------------
// STEP 5 OF THE SIMULATION: work out the performance measures.
//
//   n = number of customers
//
//   Average inter-arrival time  = sum of inter-arrival times / n
//   Average service time        = sum of service times / n
//   Average turnaround time     = sum of turnaround times / n
//   Average waiting time        = sum of waiting times / n
//   Average response time       = sum of response times / n
//
//   PRIORITY WISE (queue discipline "Priority" only), for priority p = 1, 2, 3:
//     np                        = number of customers with priority p
//     Average turnaround time p = sum of their turnaround times / np
//     Average waiting time p    = sum of their waiting times / np
//     Average response time p   = sum of their response times / np
//
//   Server utilization          = service time given by that server / TOTAL service time
//   System utilization          = TOTAL service time / (servers * end of the last service)
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class SimulationStatistics
{
    public static void Calculate(SimulationResult result)
    {
        List<SimCustomer> customers = result.Customers;
        int n = customers.Count;
        int servers = result.Settings.Servers;

        result.CustomerCount = n;

        // ---------- STEP 1: add up the columns ----------
        // Also find the end of the last service.
        double[] busy = new double[servers];   // service time given by every server

        foreach (SimCustomer c in customers)
        {
            result.TotalInterArrival = result.TotalInterArrival + c.InterArrival;
            result.TotalService = result.TotalService + c.ServiceTime;
            result.TotalTurnaround = result.TotalTurnaround + c.Turnaround;
            result.TotalWaiting = result.TotalWaiting + c.Waiting;
            result.TotalResponse = result.TotalResponse + c.Response;

            if (c.ServiceEnd > result.TotalTime)
            {
                result.TotalTime = c.ServiceEnd;
            }

            // c.Server is 1, 2, 3 ...  but the array starts at 0
            busy[c.Server - 1] = busy[c.Server - 1] + c.ServiceTime;

            // Priority wise totals (priority is 1, 2 or 3; it stays 0 with FIFO)
            if (c.Priority >= 1 && c.Priority <= 3)
            {
                result.PriorityCount[c.Priority] = result.PriorityCount[c.Priority] + 1;
                result.PriorityTurnaround[c.Priority] = result.PriorityTurnaround[c.Priority] + c.Turnaround;
                result.PriorityWaiting[c.Priority] = result.PriorityWaiting[c.Priority] + c.Waiting;
                result.PriorityResponse[c.Priority] = result.PriorityResponse[c.Priority] + c.Response;
            }
        }

        // ---------- STEP 2: averages ----------
        result.AvgInterArrival = result.TotalInterArrival / n;
        result.AvgService = result.TotalService / n;
        result.AvgTurnaround = result.TotalTurnaround / n;
        result.AvgWaiting = result.TotalWaiting / n;
        result.AvgResponse = result.TotalResponse / n;

        // ---------- STEP 3: utilization ----------
        // Each server: its own service time / TOTAL service time of all servers
        for (int s = 0; s < servers; s++)
        {
            result.ServerBusyTime.Add(busy[s]);
            result.ServerUtilization.Add(busy[s] / result.TotalService);
        }

        // Whole system: TOTAL service time / (servers * end of the last service)
        result.SystemUtilization = result.TotalService / (servers * result.TotalTime);
    }
}
