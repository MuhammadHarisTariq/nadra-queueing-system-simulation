// =====================================================================
// MG1Calculator.cs
// ---------------------------------------------------------------------
// MODEL: M/G/1
//   - M : arrivals are random (exponential inter-arrival times)
//   - G : service times follow ANY distribution ("General")
//   - 1 : there is one server
//
// Because service times can be any distribution, we also need to know
// how "spread out" they are. That spread is the VARIANCE.
//
// WHAT YOU GIVE IT:
//   - meanArrival     : average time between two arrivals   (minutes)
//   - meanService     : average time to serve one customer  (minutes)
//   - serviceVariance : variance of the service time        (minutes squared)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, Lq, Wq, W, L ...
//
// FORMULA USED FOR Lq  (Pollaczek-Khinchine formula):
//        Lq = ( lambda^2 * variance + rho^2 ) / ( 2 * (1 - rho) )
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

public static class MG1Calculator
{
    public static QueueResult Calculate(double meanArrival, double meanService, double serviceVariance)
    {
        // Create an empty result box. We will fill it step by step.
        QueueResult result = new QueueResult();
        result.ModelCode = "MG1";
        result.ModelName = "M/G/1";

        // ---------- STEP 1: convert "mean time" into "rate" ----------
        double lambda = 1.0 / meanArrival;   // arrival rate
        double mu = 1.0 / meanService;       // service rate

        // ---------- STEP 2: utilization ----------
        double rho = lambda / mu;

        // ---------- STEP 3: is the system stable? ----------
        if (rho >= 1)
        {
            result.IsValid = false;
            result.ErrorMessage = "System is unstable: rho = " + rho.ToString("F4") +
                " is greater than or equal to 1. Arrivals are coming in faster than the " +
                "server can handle them (reduce the arrival rate, or improve the service rate).";
            return result;
        }

        // ---------- STEP 4: average number waiting in the queue (Lq) ----------
        // Pollaczek-Khinchine formula:
        //     Lq = ( lambda^2 * variance + rho^2 ) / ( 2 * (1 - rho) )
        double top = (lambda * lambda * serviceVariance) + (rho * rho);   // upper part of the fraction
        double bottom = 2 * (1 - rho);                                     // lower part of the fraction
        double lq = top / bottom;

        // ---------- STEP 5: remaining answers (Little's Law) ----------
        double wq = lq / lambda;     // average waiting time in the queue
        double w = wq + meanService; // time in system = waiting + being served
        double l = lambda * w;       // average number of customers in the system

        // ---------- STEP 6: put everything in the result box ----------
        result.MeanArrival = meanArrival;
        result.MeanService = meanService;
        result.ServiceVariance = serviceVariance;
        result.Lambda = lambda;
        result.Mu = mu;
        result.Rho = rho;
        result.IdleProbability = 1 - rho;
        result.Lq = lq;
        result.Wq = wq;
        result.W = w;
        result.L = l;

        return result;
    }
}
