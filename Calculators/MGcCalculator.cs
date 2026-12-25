// =====================================================================
// MGcCalculator.cs
// ---------------------------------------------------------------------
// MODEL: M/G/c
//   - M : arrivals are random (exponential inter-arrival times)
//   - G : service times follow ANY distribution ("General")
//   - c : there are c identical servers sharing ONE waiting line
//
// Because service times can be any distribution, we also need to know
// how "spread out" they are. That spread is the VARIANCE.
//
// WHAT YOU GIVE IT:
//   - meanArrival     : average time between two arrivals   (minutes)
//   - meanService     : average time to serve one customer  (minutes)
//   - serviceVariance : variance of the service time        (minutes squared)
//   - servers         : number of servers (c)               (whole number)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, P0, Lq, Wq, W, L ...
//
// METHOD USED (approximation):
//   1. First solve the queue as if it were M/M/c  (MMcCalculator)
//   2. Then correct the M/M/c waiting time using how "bumpy" the
//      arrivals and the service are:
//
//        Ca2 = 1                                (random arrivals = Poisson process)
//        Cs2 = serviceVariance / meanService^2
//
//        Wq(M/G/c)  =  Wq(M/M/c) * (Ca2 + Cs2) / 2
//
// This is an APPROXIMATION, so the answer is very close to - but not
// mathematically exact for - every possible M/G/c queue.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

public static class MGcCalculator
{
    public static QueueResult Calculate(double meanArrival, double meanService,
                                        double serviceVariance, int servers)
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
        result.ModelCode = "MGc";
        result.ModelName = "M/G/" + servers;   // for example "M/G/3"

        // ---------- STEP 2: squared coefficients of variation ----------
        // Arrivals are random (Poisson process), so Ca2 is always 1.
        double ca2 = 1;
        double cs2 = serviceVariance / (meanService * meanService);

        // ---------- STEP 3: average waiting time in the queue (Wq) ----------
        // Wq(M/G/c) = Wq(M/M/c) * (Ca2 + Cs2) / 2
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
