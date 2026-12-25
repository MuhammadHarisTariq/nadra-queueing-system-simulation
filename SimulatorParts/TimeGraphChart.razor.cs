// =====================================================================
// TimeGraphChart.razor.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   The drawing maths of ONE Q(t) or B(t) graph. It sits NEXT TO
//   TimeGraphChart.razor:
//
//        TimeGraphChart.razor     -> what the graph LOOKS like
//        TimeGraphChart.razor.cs  -> where everything goes (this file)
//
//   The graph is an SVG picture, 1000 units wide. These methods turn a
//   time t or a height into a position on that picture.
//
//   The graph data itself (steps, areas) is made in Simulators/GraphBuilder.cs
// =====================================================================

using Microsoft.AspNetCore.Components;
using QueueingSimulation.Helpers;
using QueueingSimulation.Models;

namespace QueueingSimulation.SimulatorParts;

public partial class TimeGraphChart
{
    // =================================================================
    // PART 1: WHAT THE PAGE GIVES US
    // -----------------------------------------------------------------
    //   <TimeGraphChart Result="Result" Graph="Result.QueueGraph" Number="0" />
    // ([Parameter] and { get; set; } are what Blazor needs to receive a value.)
    // =================================================================

    [Parameter] public SimulationResult Result { get; set; }   // the whole simulation
    [Parameter] public TimeGraph Graph { get; set; }           // the graph to draw
    [Parameter] public int Number { get; set; }                // 0 = Q(t), 1, 2 ... = B(t) of that server


    // =================================================================
    // PART 2: SIZES OF THE PICTURE
    // =================================================================

    private const double GraphWidth = 1000;   // width of the picture
    private const double GraphLeft = 95;      // space on the left for "Arrivals" and the 0, 1, 2 labels
    private const double GraphRight = 25;     // space on the right
    private const double GraphTop = 34;       // space on top for Q(t) / B(t) and the busy period labels
    private const double LevelHeight = 45;    // height of 1 customer / 1 server

    // Under the time axis the events are marked, like the next event simulation:
    //   Arrivals   row : c1 = 0.4, c2 = 1.6 ...   (arrow pointing UP to the axis)
    //   Departures row : d1 = 2.4, d2 = 3.1 ...   (arrow pointing DOWN from the axis)
    // Each row has 3 lines, so labels that are close together go on different lines.
    private const double EventTop = 40;       // gap between the time axis and the first event line
    private const double EventLine = 16;      // height of one event line
    private const int EventLines = 3;         // event lines per row (arrivals / departures)
    private const double EventRowGap = 14;    // gap between the arrivals row and the departures row


    // =================================================================
    // PART 3: SMALL "QUESTION" AND TEXT METHODS
    // =================================================================

    // Is this the queue graph Q(t)?  (otherwise it is a server's B(t))
    private bool IsQueue()
    {
        return Number == 0;
    }

    // Every picture needs its own name for its hatch pattern and arrow head
    private string HatchId()
    {
        return "hatch-" + Number;
    }

    // Name written at the top of the left axis
    private string AxisName()
    {
        if (IsQueue())
        {
            return "Q(t)";
        }
        return "B(t)";
    }

    // Label next to a level on the left axis: 0, 1, 2 ... for Q(t), "Idle 0" / "Busy 1" for B(t)
    private string LevelLabel(int level)
    {
        if (IsQueue())
        {
            return level.ToString();
        }
        if (level == 1)
        {
            return "Busy  1";
        }
        return "Idle  0";
    }

    // Colour of an event label: arrivals olive, departures dark
    private string LabelColor(EventMark mark)
    {
        if (mark.IsArrival)
        {
            return "#FFB000";
        }
        return "#EAF0F8";
    }

    // Writes a number for the SVG picture (see Helpers/Format.cs)
    private string N(double value)
    {
        return Format.Svg(value);
    }


    // =================================================================
    // PART 4: POSITIONS ON THE PICTURE
    // =================================================================

    // The highest level drawn (at least 1, so an empty graph still has an axis)
    private int GraphMax()
    {
        if (Graph.MaxLevel < 1)
        {
            return 1;
        }
        return Graph.MaxLevel;
    }

    // Space at the bottom for the time labels and both event rows
    private double GraphBottom()
    {
        return EventTop + 2 * EventLines * EventLine + EventRowGap + 10;
    }

    // Total height of the picture
    private double GraphHeight()
    {
        return GraphTop + GraphMax() * LevelHeight + GraphBottom();
    }

    // Horizontal position of time t (0 is at the left, the end time at the right)
    private double X(double t)
    {
        double plotWidth = GraphWidth - GraphLeft - GraphRight;
        return GraphLeft + t / Result.TotalTime * plotWidth;
    }

    // Vertical position of a height (0 is at the bottom of the plot)
    private double Y(double level)
    {
        return GraphTop + (GraphMax() - level) * LevelHeight;
    }

    // y of the first line of the arrivals row (0) or departures row (1), for the row names
    private double EventRowY(int row)
    {
        return Y(0) + EventTop + row * (EventLines * EventLine + EventRowGap) + 12;
    }


    // =================================================================
    // PART 5: THE GRAPH LINE, THE TIME LABELS AND THE BUSY PERIOD NAMES
    // =================================================================

    // The outline of the step graph as an SVG path:
    // start at (0, 0), go up / across for every step, and come back down to 0 at the end.
    private string StepPath()
    {
        string path = "M " + N(X(0)) + " " + N(Y(0));

        for (int i = 0; i < Graph.Levels.Count; i++)
        {
            double y = Y(Graph.Levels[i]);
            path = path + " L " + N(X(Graph.Times[i])) + " " + N(y);       // up or down to this height
            path = path + " L " + N(X(Graph.Times[i + 1])) + " " + N(y);   // across to the next time
        }

        path = path + " L " + N(X(Result.TotalTime)) + " " + N(Y(0)) + " Z";
        return path;
    }

    // Where to put the time labels on the bottom axis: about 10 labels,
    // at a "nice" step like 1, 2, 5, 10, 20, 50 ...
    private List<double> TimeTicks()
    {
        double rough = Result.TotalTime / 10;
        double power = Math.Pow(10, Math.Floor(Math.Log10(rough)));
        double step = power;

        if (rough > step * 5)
        {
            step = step * 10;
        }
        else if (rough > step * 2)
        {
            step = step * 5;
        }
        else if (rough > step)
        {
            step = step * 2;
        }

        List<double> ticks = new List<double>();
        for (double t = 0; t <= Result.TotalTime; t = t + step)
        {
            ticks.Add(t);
        }
        return ticks;
    }

    // The highest point inside one shaded block (used to place its label)
    private int PeakLevel(GraphArea area)
    {
        int peak = 0;

        for (int i = 0; i < Graph.Levels.Count; i++)
        {
            if (Graph.Times[i] >= area.Start && Graph.Times[i] < area.End && Graph.Levels[i] > peak)
            {
                peak = Graph.Levels[i];
            }
        }
        return peak;
    }

    // Label written above a busy period of a B(t) graph.
    // Narrow periods get a shorter label (or none), so labels do not overlap.
    // Every busy period is still listed under the graph.
    private string BusyPeriodLabel(int number, GraphArea area)
    {
        double width = X(area.End) - X(area.Start);

        if (width >= 110)
        {
            return "Busy period " + number;
        }
        if (width >= 30)
        {
            return "BP" + number;
        }
        return "";
    }


    // =================================================================
    // PART 6: THE EVENT MARKS UNDER THE TIME AXIS
    // -----------------------------------------------------------------
    // One arrow + label for every arrival (c1, c2 ...) and every
    // departure (d1, d2 ...).
    //   Q(t)          : all customers
    //   B(t) server s : only the customers served by server s
    // Labels are spread over the 3 lines of their row so they do not overlap.
    // =================================================================

    private List<EventMark> EventMarks()
    {
        List<EventMark> marks = new List<EventMark>();

        // Arrivals row first (row 0), then departures row (row 1)
        for (int row = 0; row < 2; row++)
        {
            bool isArrival = false;
            if (row == 0)
            {
                isArrival = true;
            }

            double rowTop = Y(0) + EventTop + row * (EventLines * EventLine + EventRowGap);

            // The customers of this graph, in time order
            List<SimCustomer> ordered = CustomersInTimeOrder(isArrival);

            // Right end of the last label written on each line (so the next one does not overlap it)
            double[] lineEnd = new double[EventLines];
            for (int l = 0; l < EventLines; l++)
            {
                lineEnd[l] = -1000;
            }

            foreach (SimCustomer c in ordered)
            {
                // Arrival: "c3 = 2.1",  Departure: "d3 = 4.5"
                double time;
                string text;
                if (isArrival)
                {
                    time = c.Arrival;
                    text = "c" + c.Number + " = " + Format.Show(time);
                }
                else
                {
                    time = c.ServiceEnd;
                    text = "d" + c.Number + " = " + Format.Show(time);
                }

                double labelWidth = text.Length * 6.5 + 8;   // rough width of the text

                EventMark mark = new EventMark();
                mark.X = X(time);
                mark.IsArrival = isArrival;

                // first line where the label fits; if none, draw the arrow only
                int freeLine = -1;
                for (int l = 0; l < EventLines; l++)
                {
                    if (mark.X - labelWidth / 2 > lineEnd[l])
                    {
                        freeLine = l;
                        break;
                    }
                }

                if (freeLine >= 0)
                {
                    mark.Text = text;
                    mark.LabelY = rowTop + freeLine * EventLine + 12;
                    lineEnd[freeLine] = mark.X + labelWidth / 2;
                }
                else
                {
                    mark.LabelY = rowTop + 12;
                }

                marks.Add(mark);
            }
        }

        return marks;
    }

    // The customers of this graph, sorted by arrival time (isArrival = true)
    // or by departure time (isArrival = false).
    // Uses INSERTION SORT: each customer is put in its right place in the list.
    private List<SimCustomer> CustomersInTimeOrder(bool isArrival)
    {
        List<SimCustomer> ordered = new List<SimCustomer>();

        foreach (SimCustomer c in Result.Customers)
        {
            // Q(t) (Number 0) uses every customer, B(t) only its own server's customers
            if (Number != 0 && c.Server != Number)
            {
                continue;
            }

            // Start at the end of the list and move left past every later time
            int position = ordered.Count;
            while (position > 0 && EventTime(ordered[position - 1], isArrival) > EventTime(c, isArrival))
            {
                position = position - 1;
            }

            ordered.Insert(position, c);
        }

        return ordered;
    }

    // The time of a customer's arrival, or of his departure
    private double EventTime(SimCustomer c, bool isArrival)
    {
        if (isArrival)
        {
            return c.Arrival;
        }
        return c.ServiceEnd;
    }
}
