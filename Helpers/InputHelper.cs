// =====================================================================
// InputHelper.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   Small helper methods that turn what the user types into a MEAN and
//   a VARIANCE (the two numbers the calculators need).
//
//   The user can choose one of three distributions:
//
//   1. UNIFORM  (user types a MINIMUM and a MAXIMUM)
//        every time between Min and Max is equally likely
//            mean     = (min + max) / 2
//            variance = (max - min)^2 / 12
//
//   2. NORMAL   (user types a mean or rate, plus a STANDARD DEVIATION)
//        the mean is whatever the user typed
//            variance = standard deviation ^ 2
//
//   3. GAMMA    (user types k and theta)
//        k     = "shape parameter"  (controls the SHAPE of the curve)
//        theta = "scale parameter"  (stretches the curve left/right;
//                                    it is NOT an angle)
//            mean     = k * theta
//            variance = k * theta^2
//
//   It also checks the NUMBER OF SERVERS typed for the multi server
//   models (M/M/c, M/G/c, G/G/c), and the ARRIVAL and SERVICE inputs of
//   the Simulator page.
//
//   Every "Check..." method returns "" when the input is fine, or an
//   error text when something is wrong.
// =====================================================================

using QueueingSimulation.Simulators;

namespace QueueingSimulation.Helpers;

public static class InputHelper
{
    // ================================================================
    // UNIFORM DISTRIBUTION  (Minimum and Maximum)
    // ================================================================

    // Mean of a uniform distribution = the middle point between min and max.
    public static double MeanFromMinMax(double min, double max)
    {
        return (min + max) / 2.0;
    }

    // Variance of a uniform distribution = (max - min) squared, divided by 12.
    public static double VarianceFromMinMax(double min, double max)
    {
        double difference = max - min;
        return (difference * difference) / 12.0;
    }

    // Checks that Min and Max are acceptable.
    //   - Returns ""            when everything is fine
    //   - Returns error text    when something is wrong
    //
    // "double?" (with a question mark) means "a number OR nothing".
    // It is needed because an empty text box has no number in it yet.
    //
    // "label" is only used to make the error message clearer,
    // e.g. "Inter-Arrival" or "Service".
    public static string CheckMinMax(double? min, double? max, string label)
    {
        // Both boxes must be filled in
        if (min == null || max == null)
        {
            return "Please enter both the Minimum and Maximum " + label + " Time.";
        }

        // Min cannot be negative
        if (min < 0)
        {
            return "The Minimum " + label + " Time cannot be negative.";
        }

        // Max must be bigger than Min
        if (max <= min)
        {
            return "The Maximum " + label + " Time must be greater than the Minimum.";
        }

        // Everything is fine
        return "";
    }

    // ================================================================
    // NORMAL DISTRIBUTION  (Standard Deviation)
    // The mean comes from the Rate/Mean box, so only the variance is
    // worked out here.
    // ================================================================

    // Variance of a normal distribution = standard deviation squared.
    public static double VarianceFromStdDev(double stdDev)
    {
        return stdDev * stdDev;
    }

    // Checks that the Standard Deviation is acceptable.
    public static string CheckStdDev(double? stdDev, string label)
    {
        // The box must be filled in, and cannot be negative
        if (stdDev == null || stdDev < 0)
        {
            return "Please enter a valid Standard Deviation of " + label + " Time (0 or greater).";
        }

        // Everything is fine
        return "";
    }

    // ================================================================
    // GAMMA DISTRIBUTION  (k and theta)
    // ================================================================

    // Mean of a gamma distribution = k x theta.
    public static double MeanFromGamma(double k, double theta)
    {
        return k * theta;
    }

    // Variance of a gamma distribution = k x theta x theta  (k * theta^2).
    public static double VarianceFromGamma(double k, double theta)
    {
        return k * theta * theta;
    }

    // Checks that k and theta are acceptable.
    // Both must be typed in and both must be greater than 0.
    public static string CheckGamma(double? k, double? theta, string label)
    {
        // Both boxes must be filled in
        if (k == null || theta == null)
        {
            return "Please enter both k (shape) and θ (scale) for the " + label + " Time.";
        }

        // k must be positive
        if (k <= 0)
        {
            return "k (shape) for the " + label + " Time must be greater than 0.";
        }

        // theta must be positive
        if (theta <= 0)
        {
            return "θ (scale) for the " + label + " Time must be greater than 0.";
        }

        // Everything is fine
        return "";
    }

    // ================================================================
    // NUMBER OF SERVERS  (multi server models only)
    // ================================================================

    // Checks that the Number of Servers is acceptable.
    // It must be typed in and must be a whole number of 1 or more.
    // (The box is linked to an "int?", so decimals like 2.5 are never accepted.)
    public static string CheckServers(int? servers)
    {
        // The box must be filled in, and must be at least 1
        if (servers == null || servers < 1)
        {
            return "Please enter a valid Number of Servers (a whole number, 1 or greater).";
        }

        // Everything is fine
        return "";
    }

    // ================================================================
    // SIMULATOR PAGE: ARRIVAL INPUTS
    // ================================================================

    // Poisson : lambda must be more than 0 and at most 500
    //           (e^(-lambda) becomes 0 for a bigger lambda, so no CP table can be made)
    // Uniform : a and b are whole numbers, a at least 0, b bigger than a,
    //           and b - a not more than the size limit of the CP table
    public static string CheckSimArrival(string distribution, double? lambda, int? a, int? b)
    {
        if (distribution == "Uniform")
        {
            if (a == null || b == null || a < 0 || b <= a)
            {
                return "Arrival (Uniform): please enter whole numbers a and b, with a at least 0 and b bigger than a.";
            }

            if (b - a > CpLookupBuilder.MaxRows)
            {
                return "Arrival (Uniform): b - a must not be more than " + CpLookupBuilder.MaxRows + ".";
            }
        }
        else
        {
            if (lambda == null || lambda <= 0)
            {
                return "Please enter a valid inter-arrival time λ (greater than 0).";
            }

            if (lambda > 500)
            {
                return "Poisson λ must not be more than 500.";
            }
        }

        // Everything is fine
        return "";
    }

    // ================================================================
    // SIMULATOR PAGE: SERVICE INPUTS
    // ================================================================

    // Uniform     : a at least 0, b bigger than a
    // Gamma       : k and theta both more than 0
    // Exponential : mu more than 0
    public static string CheckSimService(string distribution, double? mu, double? k, double? theta,
                                         double? a, double? b)
    {
        if (distribution == "Uniform")
        {
            if (a == null || b == null || a < 0 || b <= a)
            {
                return "Service (Uniform): please enter a and b, with a at least 0 and b bigger than a.";
            }
        }
        else if (distribution == "Gamma")
        {
            if (k == null || theta == null || k <= 0 || theta <= 0)
            {
                return "Service (Gamma): please enter k and θ, both greater than 0.";
            }
        }
        else
        {
            if (mu == null || mu <= 0)
            {
                return "Please enter a valid service time μ (greater than 0).";
            }
        }

        // Everything is fine
        return "";
    }
}
