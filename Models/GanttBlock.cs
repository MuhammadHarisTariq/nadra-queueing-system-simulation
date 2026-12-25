// =====================================================================
// GanttBlock.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   ONE box of a Gantt chart. A box is either a customer being served
//   ("C1", "C2" ...) or a time when the server had nobody to serve ("Idle").
//
//        | C1 | C2 | Idle | C3 |
//        0    22   30     32   48
// =====================================================================

namespace QueueingSimulation.Models;

public class GanttBlock
{
    public string Label = "";      // text inside the box, e.g. "C3" or "Idle"
    public double Start = 0;       // time written under the left edge of the box
    public double End = 0;         // time where the box finishes
    public bool IsIdle = false;    // true = the server was idle during this box
}
