// =====================================================================
// ServerScheduler.cs
// ---------------------------------------------------------------------
// STEP 3 OF THE SIMULATION: decide WHO is served, by WHICH server, and WHEN.
//
// Works for 1 server or many servers, FIFO or Priority.
//
// HOW IT WORKS (repeated until every customer is served):
//   1. Find the time a server is next free.
//   2. If nobody is waiting at that time, jump ahead to the next arrival.
//      This moment is the "decision time".
//   3. From the customers who have ARRIVED by the decision time, choose:
//        FIFO     : the one who arrived first
//        Priority : the one with the smallest priority number (1 first);
//                   if two have the same priority, the one who arrived first
//   4. Give that customer to the first free server (Server 1 before Server 2 ...).
//      Service is NOT interrupted once started (non-preemptive).
//   5. Fill in:
//        service start = decision time
//        service end   = start + service time
//        turnaround    = end - arrival
//        waiting       = start - arrival
//        response      = start - arrival
//
// It also builds one Gantt chart per server. If a server sits with
// nobody to serve, an "Idle" box is added to its chart.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class ServerScheduler
{
    public static List<List<GanttBlock>> Schedule(List<SimCustomer> customers, int servers, string discipline)
    {
        // freeAt[0] = time server 1 becomes free, freeAt[1] = server 2, and so on.
        // At the start every server is free at time 0.
        double[] freeAt = new double[servers];

        // One empty Gantt chart for every server
        List<List<GanttBlock>> charts = new List<List<GanttBlock>>();
        for (int s = 0; s < servers; s++)
        {
            charts.Add(new List<GanttBlock>());
        }

        // Nobody has been served yet
        foreach (SimCustomer c in customers)
        {
            c.IsServed = false;
        }

        int servedCount = 0;

        while (servedCount < customers.Count)
        {
            // ---------- 1. when is a server next free? ----------
            double earliestFree = freeAt[0];
            for (int s = 1; s < servers; s++)
            {
                if (freeAt[s] < earliestFree)
                {
                    earliestFree = freeAt[s];
                }
            }

            // ---------- 2. when does the next waiting customer arrive? ----------
            double nextArrival = double.MaxValue;
            foreach (SimCustomer c in customers)
            {
                if (c.IsServed == false && c.Arrival < nextArrival)
                {
                    nextArrival = c.Arrival;
                }
            }

            // The decision is made when BOTH a server is free AND someone is there
            double decisionTime = Math.Max(earliestFree, nextArrival);

            // ---------- 3. choose the customer to serve ----------
            SimCustomer chosen = null;

            foreach (SimCustomer c in customers)
            {
                // skip customers already served, or not arrived yet
                if (c.IsServed || c.Arrival > decisionTime)
                {
                    continue;
                }

                if (chosen == null)
                {
                    chosen = c;   // first candidate we find
                }
                else if (discipline == "Priority" && c.Priority < chosen.Priority)
                {
                    chosen = c;   // smaller number = higher priority
                }
                else if (discipline == "Priority" && c.Priority == chosen.Priority && c.Arrival < chosen.Arrival)
                {
                    chosen = c;   // same priority: who arrived first
                }
                else if (discipline == "FIFO" && c.Arrival < chosen.Arrival)
                {
                    chosen = c;   // FIFO: who arrived first
                }
            }

            // ---------- 4. choose the server (first one that is free) ----------
            int server = 0;
            for (int s = 0; s < servers; s++)
            {
                if (freeAt[s] <= decisionTime)
                {
                    server = s;
                    break;
                }
            }

            // If this server waited with nobody to serve, draw an "Idle" box
            if (decisionTime > freeAt[server])
            {
                GanttBlock idle = new GanttBlock();
                idle.Label = "Idle";
                idle.Start = freeAt[server];
                idle.End = decisionTime;
                idle.IsIdle = true;
                charts[server].Add(idle);
            }

            // ---------- 5. serve the customer ----------
            chosen.IsServed = true;
            chosen.Server = server + 1;                  // shown as Server 1, 2, 3 ...
            chosen.ServiceStart = decisionTime;
            chosen.ServiceEnd = chosen.ServiceStart + chosen.ServiceTime;
            chosen.Turnaround = chosen.ServiceEnd - chosen.Arrival;
            chosen.Waiting = chosen.ServiceStart - chosen.Arrival;
            chosen.Response = chosen.ServiceStart - chosen.Arrival;

            // The customer's box on this server's Gantt chart
            GanttBlock block = new GanttBlock();
            block.Label = "C" + chosen.Number;
            block.Start = chosen.ServiceStart;
            block.End = chosen.ServiceEnd;
            charts[server].Add(block);

            // The server is busy until this customer is finished
            freeAt[server] = chosen.ServiceEnd;
            servedCount = servedCount + 1;
        }

        return charts;
    }
}
