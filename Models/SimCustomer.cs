// =====================================================================
// SimCustomer.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   ONE customer in the simulation.
//
//   CustomerGenerator fills in the first part (arrival, service, priority).
//   ServerScheduler fills in the second part (server, start, end, ...).
//
//   All times are in MINUTES.
// =====================================================================

namespace QueueingSimulation.Models;

public class SimCustomer
{
    // ---------- Filled in by CustomerGenerator ----------
    public int Number = 0;              // customer number: 1, 2, 3 ...
    public double ArrivalRandom = 0;    // random number looked up in the CP table (4 decimals)
    public double InterArrival = 0;     // minutes since the previous customer arrived
    public double Arrival = 0;          // arrival time (running total of inter-arrival times)
    public double ServiceTime = 0;      // how long this customer needs to be served
    public int Priority = 0;            // 1, 2 or 3 (1 = highest). Stays 0 with FIFO

    // ---------- Filled in by ServerScheduler ----------
    public bool IsServed = false;       // has a server picked this customer yet?
    public int Server = 0;              // which server served this customer (1, 2, 3 ...)
    public double ServiceStart = 0;     // when service started
    public double ServiceEnd = 0;       // when service finished = start + service time
    public double Turnaround = 0;       // time in system = end - arrival
    public double Waiting = 0;          // time in queue  = start - arrival
    public double Response = 0;         // time until first served = start - arrival
}
