// =====================================================================
// QueueSimulator.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   Runs the WHOLE discrete event simulation, one step after another.
//   The Simulator page only needs to call:   QueueSimulator.Run(settings)
//
//   STEP 1  CpLookupBuilder                ->  CP lookup table (until CP reaches 1)
//   STEP 2  CustomerGenerator.MakeCustomer ->  ONE customer for every CP row:
//                                              random service time, priority,
//                                              arrival random number
//   STEP 3  CustomerGenerator.SetArrivals  ->  random inter-arrival and arrival times
//   STEP 4  ServerScheduler                ->  service start / end, waiting ... + Gantt charts
//   STEP 5  SimulationStatistics           ->  averages, utilization, probability of waiting
//   STEP 6  GraphBuilder                   ->  queue length + facility utilization graphs
//                                              and their averages (area / T)
//
// HOW MANY CUSTOMERS?
//   The user does not type it. It comes from lambda: the CP table keeps
//   growing until its CP reaches 1, and every row of it is one customer.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class QueueSimulator
{
    public static SimulationResult Run(SimulationSettings settings)
    {
        // Create an empty result box. We will fill it step by step.
        SimulationResult result = new SimulationResult();
        result.Settings = settings;

        // One random number generator for the whole simulation.
        // "new Random()" gives different numbers every time you click Simulate.
        Random random = new Random();

        // ---------- STEP 1: CP lookup table (stops when CP reaches 1) ----------
        result.CpTable = CpLookupBuilder.Build(settings);

        // ---------- STEP 2: one customer for every row of the CP table ----------
        List<SimCustomer> customers = new List<SimCustomer>();

        for (int number = 1; number <= result.CpTable.Count; number++)
        {
            customers.Add(CustomerGenerator.MakeCustomer(number, settings, random));
        }

        // ---------- STEP 3: inter-arrival and arrival times ----------
        CustomerGenerator.SetArrivals(customers, result.CpTable);
        result.Customers = customers;

        // ---------- STEP 4: servers, times and Gantt charts ----------
        result.GanttCharts = ServerScheduler.Schedule(result.Customers, settings.Servers, settings.Discipline);

        // ---------- STEP 5: performance measures ----------
        SimulationStatistics.Calculate(result);

        // ---------- STEP 6: graphs and their averages ----------
        // (needs TotalTime, which STEP 5 has just worked out)
        GraphBuilder.Build(result);

        // ---------- Note for the user ----------
        if (result.CpTable.Count >= CpLookupBuilder.MaxRows)
        {
            result.Note = "The CP table was stopped at " + CpLookupBuilder.MaxRows +
                " rows (and " + CpLookupBuilder.MaxRows + " customers) before the CP reached 1.";
        }

        return result;
    }
}
