// =====================================================================
// CpRow.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   ONE row of the Cumulative Probability (CP) lookup table.
//
//   Example (Poisson, lambda = 2.65):
//
//       No. of minutes   CP        CP Lookup
//       0                0.0706    0
//       1                0.2578    0.0707
//       2                0.5060    0.2579
//
//   A random number between "CP Lookup" and "CP" of a row gives that
//   row's "No. of minutes between arrivals".
// =====================================================================

namespace QueueingSimulation.Models;

public class CpRow
{
    public int Minutes = 0;                    // no. of minutes between arrivals (x)
    public double CumulativeProbability = 0;   // CP  (top of the range)
    public double CpLookup = 0;                // CP lookup (bottom of the range)
}
