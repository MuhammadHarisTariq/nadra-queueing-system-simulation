// =====================================================================
// SimulationSettings.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   A simple "box" that holds EVERYTHING the user typed on the
//   Simulator page. The page fills it in, and then hands the whole box
//   to QueueSimulator.Run(...).
//
//   All times are in MINUTES.
// =====================================================================

namespace QueueingSimulation.Models;

public class SimulationSettings
{
    // ---------- Arrival side ----------

    // "Poisson" or "Uniform"
    public string ArrivalDistribution = "Poisson";

    // Poisson: the lambda typed by the user
    public double ArrivalLambda = 0;

    // Uniform: the smallest (a) and largest (b) number of minutes between arrivals
    public int ArrivalA = 0;
    public int ArrivalB = 0;

    // ---------- Service side ----------

    // "Exponential", "Uniform" or "Gamma"
    public string ServiceDistribution = "Exponential";

    // Exponential: the mu (mean service time) typed by the user
    public double ServiceMu = 0;

    // Gamma: shape k and scale theta typed by the user (mean service time = k * theta)
    public double ServiceK = 0;
    public double ServiceTheta = 0;

    // Uniform: the smallest (a) and largest (b) service time
    public double ServiceA = 0;
    public double ServiceB = 0;

    // ---------- Simulation ----------

    // (The number of customers is NOT typed: there is one customer for
    //  every row of the CP table, which stops when the CP reaches 1.)

    // Number of servers (1 = single server, 2 or more = multi server)
    public int Servers = 1;

    // "FIFO"     = first come, first served
    // "Priority" = lowest priority number (1) is served first
    public string Discipline = "FIFO";
}
