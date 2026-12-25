// =====================================================================
// CustomerGenerator.cs
// ---------------------------------------------------------------------
// STEP 2 OF THE SIMULATION: create the customers.
//
// This is done in two parts:
//
// PART A - MakeCustomer: draws the random numbers of ONE customer
//   1. ARRIVAL RANDOM NUMBER R (4 decimals), kept for later
//   2. RANDOM SERVICE TIME  (R is a new random number between 0 and 1)
//        Exponential :  service = -mu * ln(R)
//        Gamma       :  service = -mean * ln(R),  where mean = k * theta
//        Uniform     :  service = a + (b - a) * R
//        The answer is rounded to whole minutes (like the hand solution),
//        and is never less than 1 minute.
//   3. RANDOM PRIORITY  :  a whole number 1, 2 or 3   (1 = highest)
//                          ONLY for queue discipline "Priority".
//                          With FIFO no priority is made (it stays 0).
//
// PART B - SetArrivals: once the CP table is ready, works out
//   4. RANDOM INTER-ARRIVAL TIME
//        customer 1 : 0 (the first customer arrives at time 0)
//        others     : look up the customer's arrival random number in
//                     the CP table  ->  "no. of minutes between arrivals"
//   5. RANDOM ARRIVAL TIME
//        running total:  arrival = previous arrival + inter-arrival time
//
// QueueSimulator makes one customer for every row of the CP table,
// then calls SetArrivals once for all of them.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class CustomerGenerator
{
    // PART A: makes ONE customer with its random numbers
    public static SimCustomer MakeCustomer(int number, SimulationSettings settings, Random random)
    {
        SimCustomer customer = new SimCustomer();
        customer.Number = number;

        // ---------- 1. arrival random number (used later in SetArrivals) ----------
        customer.ArrivalRandom = RandomNumber(random);

        // ---------- 2. random service time ----------
        customer.ServiceTime = RandomServiceTime(settings, random);

        // ---------- 3. random priority (1, 2 or 3) - Priority discipline only ----------
        // random.Next(1, 4) gives 1, 2 or 3  (the 4 itself is never given)
        if (settings.Discipline == "Priority")
        {
            customer.Priority = random.Next(1, 4);
        }

        return customer;
    }

    // PART B: works out the inter-arrival and arrival times of all customers
    public static void SetArrivals(List<SimCustomer> customers, List<CpRow> cpTable)
    {
        double previousArrival = 0;   // arrival time of the customer before

        foreach (SimCustomer customer in customers)
        {
            // ---------- 4. random inter-arrival time ----------
            if (customer.Number == 1)
            {
                customer.InterArrival = 0;   // the first customer arrives at time 0
            }
            else
            {
                customer.InterArrival = CpLookupBuilder.LookUp(cpTable, customer.ArrivalRandom);
            }

            // ---------- 5. random arrival time (running total) ----------
            customer.Arrival = previousArrival + customer.InterArrival;
            previousArrival = customer.Arrival;
        }
    }

    // A random number with 4 decimal places: 0.0000, 0.0001, ... , 0.9999
    // (same as reading a number from a random number table)
    public static double RandomNumber(Random random)
    {
        // random.NextDouble() gives a number from 0 up to (but not including) 1
        return Math.Floor(random.NextDouble() * 10000) / 10000;
    }

    // Makes one random service time, in whole minutes.
    public static double RandomServiceTime(SimulationSettings settings, Random random)
    {
        // R between 0 and 1. We use "1 - NextDouble()" so R is never 0,
        // because ln(0) cannot be worked out.
        double r = 1 - random.NextDouble();

        double service;

        if (settings.ServiceDistribution == "Uniform")
        {
            // Uniform: a + (b - a) * R
            service = settings.ServiceA + (settings.ServiceB - settings.ServiceA) * r;
        }
        else if (settings.ServiceDistribution == "Gamma")
        {
            // Gamma: same formula as exponential, with mean = k * theta
            double mean = settings.ServiceK * settings.ServiceTheta;
            service = -mean * Math.Log(r);
        }
        else
        {
            // Exponential: -mu * ln(R)
            service = -settings.ServiceMu * Math.Log(r);
        }

        // Round to whole minutes, like the hand solution
        service = Math.Round(service, MidpointRounding.AwayFromZero);

        // A customer always needs at least 1 minute of service
        if (service < 1)
        {
            service = 1;
        }

        return service;
    }
}
