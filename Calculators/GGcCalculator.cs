// =====================================================================
// GGcCalculator.cs
// ---------------------------------------------------------------------
// MODEL: G/G/c
//   - G (first)  : arrivals follow ANY distribution
//   - G (second) : service times follow ANY distribution
//   - c          : there are c identical servers sharing ONE waiting line
//
// Here BOTH arrivals and service can be "any shape", so we need the
// mean AND the variance of both of them.
//
// WHAT YOU GIVE IT:
//   - meanArrival     : average time between two arrivals    (minutes)
//   - arrivalVariance : variance of the arrival times        (minutes squared)
//   - meanService     : average time to serve one customer   (minutes)
//   - serviceVariance : variance of the service times        (minutes squared)
//   - servers         : number of servers (c)                (whole number)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, P0, Lq, Wq, W, L ...
//
// METHOD USED (Allen-Cunneen approximation):
//   1. First solve the queue as if it were M/M/c  (MMcCalculator)
//   2. Then correct the M/M/c waiting time using how "bumpy" the
//      arrivals and the service are:
//
//        Ca2 = arrivalVariance / meanArrival^2  (how "bumpy" the arrivals are)
//        Cs2 = serviceVariance / meanService^2  (how "bumpy" the service is)
//
//        Wq(G/G/c)  =  Wq(M/M/c) * (Ca2 + Cs2) / 2
//
// This is an APPROXIMATION, so the answer is very close to - but not
// mathematically exact for - every possible G/G/c queue.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

public static class GGcCalculator
{
    public static QueueResult Calculate(double meanArrival, double arrivalVariance,
                                        double meanService, double serviceVariance,
                                        int servers)
    {
        // ---------- STEP 1: solve the same queue as M/M/c first ----------
        // This gives us lambda, mu, rho, P0 and the M/M/c waiting time.
        // It also checks if the system is stable (rho must be below 1).
        QueueResult mmc = MMcCalculator.Calculate(meanArrival, meanService, servers);

        // If M/M/c found a problem (unstable system), pass the error back.
        if (mmc.IsValid == false)
        {
            return mmc;
        }

        // Create an empty result box. We will fill it step by step.
        QueueResult result = new QueueResult();
        result.ModelCode = "GGc";
        result.ModelName = "G/G/" + servers + " (Allen-Cunneen Approximation)";

        // ---------- STEP 2: squared coefficients of variation ----------
        // These measure how irregular the arrivals / service times are,
        // compared to their average.
        double ca2 = arrivalVariance / (meanArrival * meanArrival);
        double cs2 = serviceVariance / (meanService * meanService);

        // ---------- STEP 3: average waiting time in the queue (Wq) ----------
        // Wq(G/G/c) = Wq(M/M/c) * (Ca2 + Cs2) / 2
        double wq = mmc.Wq * (ca2 + cs2) / 2;

        // ---------- STEP 4: remaining answers (Little's Law) ----------
        double lambda = mmc.Lambda;  // arrival rate (same as in M/M/c)
        double lq = wq * lambda;     // average number waiting in the queue
        double w = wq + meanService; // time in system = waiting + being served
        double l = lambda * w;       // average number of customers in the system

        // ---------- STEP 5: put everything in the result box ----------
        result.Servers = servers;
        result.MeanArrival = meanArrival;
        result.MeanService = meanService;
        result.ArrivalVariance = arrivalVariance;
        result.ServiceVariance = serviceVariance;
        result.Lambda = lambda;
        result.Mu = mmc.Mu;
        result.Rho = mmc.Rho;
        result.IdleProbability = mmc.IdleProbability;   // P0 from M/M/c
        result.Lq = lq;
        result.Wq = wq;
        result.W = w;
        result.L = l;

        return result;
    }
}
