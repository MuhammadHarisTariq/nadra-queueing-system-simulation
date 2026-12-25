// =====================================================================
// Format.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   How numbers are written on the Simulator page. Every table, chart
//   and graph uses these, so the same number always looks the same.
//
//   Use it like:   Format.Show(22.0)   ->  "22"
// =====================================================================

using System.Globalization;

namespace QueueingSimulation.Helpers;

public static class Format
{
    // A time without useless zeros:  22 -> "22",  2.5 -> "2.5",  3.456 -> "3.46"
    public static string Show(double value)
    {
        return value.ToString("0.##");
    }

    // A measure with exactly 4 decimal places:  2.75 -> "2.7500"
    public static string Show4(double value)
    {
        return value.ToString("F4");
    }

    // A number for the SVG graphs (positions and sizes).
    // SVG always needs a DOT as the decimal sign ("12.5"). On a computer set to a
    // language that uses a comma ("12,5"), the graphs would break without
    // CultureInfo.InvariantCulture, which means "always use the dot".
    public static string Svg(double value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
