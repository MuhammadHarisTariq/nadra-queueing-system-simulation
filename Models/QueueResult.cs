// =====================================================================
// QueueResult.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   This is just a "box" that holds the answers of one calculation.
//   Each calculator (MM1, MG1, GG1, MMc, MGc, GGc) creates one box, fills it in, and
//   hands it back to the page. The page then shows the values.
//
//   There is NO calculation in this file - only storage.
// =====================================================================

// A "namespace" is just a folder-like name used to keep code organised.
namespace QueueingSimulation.Models;

public class QueueResult
{
    // ---------- Did the calculation work? ----------

    // true  = calculation worked, the numbers below are valid
    // false = something was wrong, read ErrorMessage to see what
    public bool IsValid = true;

    // If IsValid is false, this explains the problem to the user.
    public string ErrorMessage = "";

    // ---------- Which model was used ----------

    // Short code: "MM1", "MG1", "GG1" (single server)
    //         or  "MMc", "MGc", "GGc" (multi server)
    public string ModelCode = "";

    // Friendly name shown in the results heading, e.g. "M/M/1"
    public string ModelName = "";

    // ---------- Inputs (after conversion) ----------
    // NOTE: all time values are in MINUTES.

    public double MeanArrival = 0;      // average time between two arrivals
    public double MeanService = 0;      // average time to serve one customer
    public double ArrivalVariance = 0;  // spread of arrival times (only used by G/G/1)
    public double ServiceVariance = 0;  // spread of service times (M/G/1, G/G/1, M/G/c and G/G/c)
    public int Servers = 1;             // number of servers (c). Single server models keep 1

    // ---------- Main answers ----------

    public double Lambda = 0;  // arrival rate (customers per minute)
    public double Mu = 0;      // service rate (customers per minute)
    public double Rho = 0;     // utilization = how busy the server is (0 to 1)
    public double IdleProbability = 0;  // single server: chance the server is idle = 1 - Rho
                                        // multi server : P0 = chance the system is empty

    public double L = 0;   // average number of customers in the whole system
    public double Lq = 0;  // average number of customers waiting in the queue
    public double W = 0;   // average time a customer spends in the system (minutes)
    public double Wq = 0;  // average time a customer waits in the queue (minutes)
}
