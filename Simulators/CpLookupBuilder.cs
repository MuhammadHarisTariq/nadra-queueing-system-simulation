// =====================================================================
// CpLookupBuilder.cs
// ---------------------------------------------------------------------
// STEP 1 OF THE SIMULATION: build the CP lookup table for ARRIVALS.
//
// For every possible "number of minutes between arrivals" (x) we work
// out the CUMULATIVE PROBABILITY (CP) - the chance that the gap is x
// minutes or less. The formula depends on the arrival distribution:
//
//   POISSON      :  P(x) = e^(-lambda) * lambda^x / x!
//                   CP(x) = P(0) + P(1) + ... + P(x)
//                   (each P(x) is rounded to 4 decimals BEFORE adding,
//                    the same way it is done by hand)
//
//   UNIFORM      :  CP(x) = (x - a) / (b - a)       for x = a, a+1, ... , b
//
// CP LOOKUP (bottom of each row's range):
//   first row  : 0
//   other rows : CP of the row above + 0.0001
//
// So a random number R picks the row where   CP Lookup <= R <= CP
//
// All CP values are rounded to 4 decimal places (like the hand solution).
//
// HOW MANY ROWS?
//   Rows are added until the CP reaches 1 (1.0000 after rounding):
//     Poisson : keep adding x = 0, 1, 2 ... until CP = 1.0000
//     Uniform               : x = a, a+1, ... , b   (CP = 1 at x = b)
//   The simulation then makes ONE CUSTOMER PER ROW, so the number of rows
//   is also the number of customers.
// =====================================================================

using QueueingSimulation.Models;

namespace QueueingSimulation.Simulators;

public static class CpLookupBuilder
{
    // Safety limit: never build more rows than this
    public const int MaxRows = 1000;

    public static List<CpRow> Build(SimulationSettings settings)
    {
        List<CpRow> rows = new List<CpRow>();

        // ---------- STEP 1: work out the CP of every row ----------
        if (settings.ArrivalDistribution == "Uniform")
        {
            // Uniform: one row for every whole minute from a to b
            int a = settings.ArrivalA;
            int b = settings.ArrivalB;

            // one row for each x from a to b (CP reaches 1 at x = b)
            for (int x = a; x <= b; x++)
            {
                CpRow row = new CpRow();
                row.Minutes = x;
                row.CumulativeProbability = Math.Round((double)(x - a) / (b - a), 4);
                rows.Add(row);
            }
        }
        else
        {
            // Poisson: start at x = 0 and keep adding rows
            // until the CP reaches 1 (1.0000 after rounding).
            double lambda = settings.ArrivalLambda;

            double poissonTerm = 0;   // P(x) of the current row (not rounded)
            double poissonSum = 0;    // rounded P(0) + rounded P(1) + ... + rounded P(x)
            int x = 0;

            while (true)
            {
                // P(x) = e^(-lambda) * lambda^x / x!
                // We get each P(x) from the one before it, which keeps the
                // numbers small:   P(x) = P(x - 1) * lambda / x
                if (x == 0)
                {
                    poissonTerm = Math.Exp(-lambda);   // P(0) = e^(-lambda)
                }
                else
                {
                    poissonTerm = poissonTerm * lambda / x;
                }

                // Past the peak, P(x) can become so small that it rounds to
                // 0.0000. Then the CP can never grow any more (it may stay at
                // 0.9999), so the table is finished: stop without this row.
                if (x > lambda && Math.Round(poissonTerm, 4) == 0)
                {
                    break;
                }

                // Add P(x), rounded to 4 decimals like in the hand solution
                poissonSum = poissonSum + Math.Round(poissonTerm, 4);
                double cp = poissonSum;

                // Adding rounded numbers can go a tiny bit over 1 (e.g. 1.0001),
                // but a probability can never be more than 1
                if (cp > 1)
                {
                    cp = 1;
                }

                CpRow row = new CpRow();
                row.Minutes = x;
                row.CumulativeProbability = Math.Round(cp, 4);
                rows.Add(row);

                // Stop when the CP has reached 1,
                // or when the table is getting far too long (safety limit).
                if (row.CumulativeProbability >= 1 || rows.Count >= MaxRows)
                {
                    break;
                }

                x = x + 1;
            }
        }

        // ---------- STEP 2: work out the CP lookup of every row ----------
        for (int i = 0; i < rows.Count; i++)
        {
            if (i == 0)
            {
                rows[i].CpLookup = 0;   // first row starts at 0
            }
            else
            {
                // CP of the row above + 0.0001
                rows[i].CpLookup = Math.Round(rows[i - 1].CumulativeProbability + 0.0001, 4);
            }
        }

        return rows;
    }

    // Finds the "number of minutes between arrivals" for a random number.
    // It looks for the row where   CP Lookup <= randomNumber <= CP
    public static int LookUp(List<CpRow> rows, double randomNumber)
    {
        foreach (CpRow row in rows)
        {
            if (randomNumber >= row.CpLookup && randomNumber <= row.CumulativeProbability)
            {
                return row.Minutes;
            }
        }

        // The random number is above the last CP. This can only happen if the
        // table was cut by the safety limit, or if a Poisson CP stopped just
        // below 1 (e.g. 0.9998) because of rounding. Then we use the last row.
        return rows[rows.Count - 1].Minutes;
    }
}
