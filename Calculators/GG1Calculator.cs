// =====================================================================
// GG1Calculator.cs
// ---------------------------------------------------------------------
// MODEL: G/G/1
//   - G (first)  : arrivals follow ANY distribution
//   - G (second) : service times follow ANY distribution
//   - 1          : there is one server
//
// Here BOTH arrivals and service can be "any shape", so we need the
// mean AND the variance of both of them.
//
// WHAT YOU GIVE IT:
//   - meanArrival     : average time between two arrivals    (minutes)
//   - arrivalVariance : variance of the arrival times        (minutes squared)
//   - meanService     : average time to serve one customer   (minutes)
//   - serviceVariance : variance of the service times        (minutes squared)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, Ca2, Cs2, Lq, Wq, W, L ...
//
// FORMULA USED FOR Lq  (Marchal's approximation):
//
//   Ca2 = arrivalVariance / meanArrival^2     (how "bumpy" the arrivals are)
//   Cs2 = serviceVariance / meanService^2     (how "bumpy" the service is)
//
//                 rho^2 * (1 + Cs2) * (Ca2 + rho^2 * Cs2)
//   Lq = ---------------------------------------------------
//                 2 * (1 - rho) * (1 + rho^2 * Cs2)
//
// This is an APPROXIMATION, so the answer is very close to - but not
// mathematically exact for - every possible G/G/1 queue.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

public static class GG1Calculator
{
    public static QueueResult Calculate(double meanArrival, double arrivalVariance,
                                        double meanService, double serviceVariance)
    {
        // Create an empty result box. We will fill it step by step.
        QueueResult result = new QueueResult();
        result.ModelCode = "GG1";
        result.ModelName = "G/G/1 (Marchal's Approximation)";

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

        // ---------- STEP 4: squared coefficients of variation ----------
        // These measure how irregular the arrivals / service times are,
        // compared to their average.
        double ca2 = arrivalVariance / (meanArrival * meanArrival);
        double cs2 = serviceVariance / (meanService * meanService);

        // ---------- STEP 5: average number waiting in the queue (Lq) ----------
        double rhoSquared = rho * rho;   // we need rho^2 a few times, so store it once

        // Upper part of the fraction:  rho^2 * (1 + Cs2) * (Ca2 + rho^2 * Cs2)
        double top = rhoSquared * (1 + cs2) * (ca2 + rhoSquared * cs2);

        // Lower part of the fraction:  2 * (1 - rho) * (1 + rho^2 * Cs2)
        double bottom = 2 * (1 - rho) * (1 + rhoSquared * cs2);

        double lq = top / bottom;

        // ---------- STEP 6: remaining answers (Little's Law) ----------
        double wq = lq / lambda;     // average waiting time in the queue
        double w = wq + meanService; // time in system = waiting + being served
        double l = lambda * w;       // average number of customers in the system

        // ---------- STEP 7: put everything in the result box ----------
        result.MeanArrival = meanArrival;
        result.MeanService = meanService;
        result.ArrivalVariance = arrivalVariance;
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
