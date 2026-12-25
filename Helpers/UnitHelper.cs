// =====================================================================
// UnitHelper.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   All calculations are done in MINUTES. When the user picks
//   "Seconds" or "Hours" in the results dropdown, these helper methods
//   convert the numbers just for DISPLAY. Nothing is recalculated.
// =====================================================================

namespace QueueingSimulation.Helpers;

public static class UnitHelper
{
    // Converts a time given in minutes into the unit the user chose.
    //   unit = "Seconds"  -> minutes x 60
    //   unit = "Hours"    -> minutes / 60
    //   anything else     -> minutes (unchanged)
    public static double ConvertTime(double minutes, string unit)
    {
        if (unit == "Seconds")
        {
            return minutes * 60.0;
        }

        if (unit == "Hours")
        {
            return minutes / 60.0;
        }

        return minutes;
    }

    // Short text printed after a number, e.g. "25.0000 min".
    public static string Suffix(string unit)
    {
        if (unit == "Seconds")
        {
            return "sec";
        }

        if (unit == "Hours")
        {
            return "hr";
        }

        return "min";
    }
}
