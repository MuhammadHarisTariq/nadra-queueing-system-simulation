// =====================================================================
// MM1Calculator.cs
// ---------------------------------------------------------------------
// MODEL: M/M/1
//   - M (first)  : arrivals are random (exponential inter-arrival times)
//   - M (second) : service times are exponential
//   - 1          : there is one server
//
// WHAT YOU GIVE IT:
//   - meanArrival : average time between two arrivals   (minutes)
//   - meanService : average time to serve one customer  (minutes)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, Lq, Wq, W, L ...
//
// FORMULA USED FOR Lq:
//        Lq = rho^2 / (1 - rho)
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

// "static" means you do NOT need to create an object of this class.
// You can simply write:  MM1Calculator.Calculate(10, 8)
public static class MM1Calculator
{
    public static QueueResult Calculate(double meanArrival, double meanService)
    {
        // Create an empty result box. We will fill it step by step.
        QueueResult result = new QueueResult();
        result.ModelCode = "MM1";
        result.ModelName = "M/M/1";

        // ---------- STEP 1: convert "mean time" into "rate" ----------
        // lambda = arrival rate = 1 / (mean time between arrivals)
        double lambda = 1.0 / meanArrival;

        // mu = service rate = 1 / (mean service time)
        double mu = 1.0 / meanService;

        // ---------- STEP 2: utilization (how busy the server is) ----------
        // rho = lambda / mu
        double rho = lambda / mu;

        // ---------- STEP 3: is the system stable? ----------
        // If rho is 1 or more, customers arrive as fast as (or faster than)
        // the server can serve them. The queue would grow forever and the
        // formulas below would give nonsense, so we stop here.
        if (rho >= 1)
        {
            result.IsValid = false;
            result.ErrorMessage = "System is unstable: rho = " + rho.ToString("F4") +
                " is greater than or equal to 1. Arrivals are coming in faster than the " +
                "server can handle them (reduce the arrival rate, or improve the service rate).";
            return result;   // stop and give the error back
        }

        // ---------- STEP 4: average number waiting in the queue (Lq) ----------
        // M/M/1 formula:  Lq = rho^2 / (1 - rho)
        double lq = (rho * rho) / (1 - rho);

        // ---------- STEP 5: remaining answers (Little's Law) ----------
        double wq = lq / lambda;     // average waiting time in the queue
        double w = wq + meanService; // time in system = waiting + being served
        double l = lambda * w;       // average number of customers in the system

        // ---------- STEP 6: put everything in the result box ----------
        result.MeanArrival = meanArrival;
        result.MeanService = meanService;
        result.Lambda = lambda;
        result.Mu = mu;
        result.Rho = rho;
        result.IdleProbability = 1 - rho;   // server is idle when it is not busy
        result.Lq = lq;
        result.Wq = wq;
        result.W = w;
        result.L = l;

        return result;
    }
}
