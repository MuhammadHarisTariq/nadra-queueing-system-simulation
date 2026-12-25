// =====================================================================
// EventMark.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   ONE arrow + label under the time axis of a Q(t) or B(t) graph,
//   like in the next event simulation:
//
//        arrival   :  c3 = 2.1   (arrow pointing UP to the time axis)
//        departure :  d3 = 4.5   (arrow pointing DOWN from the time axis)
//
//   TimeGraphChart makes one EventMark for every arrival and departure.
// =====================================================================

namespace QueueingSimulation.Models;

public class EventMark
{
    public double X = 0;            // position of the event time on the picture
    public double LabelY = 0;       // where the label text is written
    public string Text = "";        // e.g. "c3 = 2.1"  (empty = too crowded, arrow only)
    public bool IsArrival = true;   // true = arrival (up arrow), false = departure (down arrow)
}
