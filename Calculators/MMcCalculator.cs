// =====================================================================
// MMcCalculator.cs
// ---------------------------------------------------------------------
// MODEL: M/M/c
//   - M (first)  : arrivals are random (exponential inter-arrival times)
//   - M (second) : service times are exponential
//   - c          : there are c identical servers sharing ONE waiting line
//
// WHAT YOU GIVE IT:
//   - meanArrival : average time between two arrivals   (minutes)
//   - meanService : average time to serve one customer  (minutes)
//   - servers     : number of servers (c)               (whole number)
//
// WHAT YOU GET BACK:
//   - A QueueResult filled with Lambda, Mu, Rho, P0, Lq, Wq, W, L ...
//
// FORMULAS USED:
//        a   = lambda / mu                 (traffic intensity)
//        rho = lambda / (mu * c)           (utilization of each server)
//
//                 c-1   a^n          a^c          1
//        P0 = [  SUM  -------  +  -------- * --------- ] ^ -1
//                 n=0    n!          c!       (1 - rho)
//
//                 P0 * a^c * rho
//        Lq = ----------------------
//               c! * (1 - rho)^2
//
// This file is ALSO used by MGcCalculator and GGcCalculator, because
// both of those start from the M/M/c waiting time (Wq).
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Calculators;

// "static" means you do NOT need to create an object of this class.
// You can simply write:  MMcCalculator.Calculate(5, 10, 3)
public static class MMcCalculator
{
    public static QueueResult Calculate(double meanArrival, double meanService, int servers)
    {
        // Create an empty result box. We will fill it step by step.
        QueueResult result = new QueueResult();
        result.ModelCode = "MMc";
        result.ModelName = "M/M/" + servers;   // for example "M/M/3"

        // ---------- STEP 1: convert "mean time" into "rate" ----------
        double lambda = 1.0 / meanArrival;   // arrival rate
        double mu = 1.0 / meanService;       // service rate (of ONE server)

        // ---------- STEP 2: traffic intensity and utilization ----------
        // a   = lambda / mu        (how many servers' worth of work arrives)
        // rho = lambda / (mu * c)  (how busy EACH server is)
        double a = lambda / mu;
        double rho = lambda / (mu * servers);

        // ---------- STEP 3: is the system stable? ----------
        // If rho is 1 or more, customers arrive as fast as (or faster than)
        // ALL the servers together can serve them. The queue would grow
        // forever, so we stop here.
        if (rho >= 1)
        {
            result.IsValid = false;
            result.ErrorMessage = "System is unstable: rho = " + rho.ToString("F4") +
                " is greater than or equal to 1. Arrivals are coming in faster than the " +
                servers + " server(s) together can handle them (reduce the arrival rate, " +
                "improve the service rate, or add more servers).";
            return result;   // stop and give the error back
        }

        // ---------- STEP 4: probability the system is empty (P0) ----------
        // We need a^n / n! for n = 0, 1, 2, ... , c.
        // Instead of working out a big power and a big factorial each time,
        // we get each term from the one before it:
        //
        //      a^(n+1) / (n+1)!  =  ( a^n / n! ) * a / (n+1)
        //
        // This keeps the numbers small, so it works for any number of servers.
        double term = 1;        // a^0 / 0! = 1  (the n = 0 term)
        double firstSum = 0;    // the SUM part of the P0 formula

        for (int n = 0; n < servers; n++)
        {
            firstSum = firstSum + term;   // add a^n / n!
            term = term * a / (n + 1);    // move on to the next term
        }

        // After the loop, "term" holds a^c / c!
        double aPowerCOverCFactorial = term;

        // Second part of the P0 formula:  a^c / c!  *  1 / (1 - rho)
        double secondTerm = aPowerCOverCFactorial * (1 / (1 - rho));

        // P0 = 1 / (first sum + second term)
        double p0 = 1 / (firstSum + secondTerm);

        // ---------- STEP 5: average number waiting in the queue (Lq) ----------
        // M/M/c formula:  Lq = P0 * a^c * rho / ( c! * (1 - rho)^2 )
        double lq = (p0 * aPowerCOverCFactorial * rho) / ((1 - rho) * (1 - rho));

        // ---------- STEP 6: remaining answers (Little's Law) ----------
        double wq = lq / lambda;     // average waiting time in the queue
        double w = wq + meanService; // time in system = waiting + being served
        double l = lambda * w;       // average number of customers in the system

        // ---------- STEP 7: put everything in the result box ----------
        result.Servers = servers;
        result.MeanArrival = meanArrival;
        result.MeanService = meanService;
        result.Lambda = lambda;
        result.Mu = mu;
        result.Rho = rho;
        result.IdleProbability = p0;   // for c servers this is P0 (system is empty)
        result.Lq = lq;
        result.Wq = wq;
        result.W = w;
        result.L = l;

        return result;
    }
}
