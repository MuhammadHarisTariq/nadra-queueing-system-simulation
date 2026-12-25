// =====================================================================
// Styles.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   The page uses Tailwind CSS. Tailwind styles an element by listing
//   many small "class" words, which makes HTML very long and hard to read.
//
//   Many elements (all the text boxes, all the dropdowns...) share the
//   SAME long list of classes. So we write each list ONCE here, give it
//   a short name, and use that name in the page:
//
//        <input class="@Styles.Input" ... />
//
//   To change how ALL text boxes look, you only edit one line below.
//
// "const" means the value never changes.
// =====================================================================

namespace QueueingSimulation.Helpers;

public static class Styles
{
    // ---------- Text boxes ----------

    // Normal text/number box
    public const string Input =
        "w-full bg-cream border border-sand text-ink placeholder-muted/70 font-body rounded-lg px-4 py-3 " +
        "focus:outline-none focus:border-olive focus:ring-1 focus:ring-olive";

    // Same as Input, but with a little space above it
    public const string InputSpaced =
        "w-full bg-cream border border-sand text-ink placeholder-muted/70 font-body rounded-lg px-4 py-3 mt-3 " +
        "focus:outline-none focus:border-olive focus:ring-1 focus:ring-olive";

    // ---------- Dropdowns ----------

    // Normal (large) dropdown
    public const string Select =
        "appearance-none w-full font-body text-ink bg-cream border border-sand rounded-lg px-4 py-3 pr-10 " +
        "cursor-pointer transition hover:border-olive focus:outline-none focus:border-olive focus:ring-1 focus:ring-olive";

    // Small dropdown (used for the Results Unit selector)
    public const string SelectSmall =
        "appearance-none text-sm font-body text-ink bg-paper border border-sand rounded-lg pl-3 pr-8 py-2 " +
        "cursor-pointer transition hover:border-olive focus:outline-none focus:border-olive focus:ring-1 focus:ring-olive";

    // The little down-arrow drawn on top of a large dropdown
    public const string Arrow =
        "pointer-events-none absolute right-4 top-1/2 -translate-y-1/2 text-muted text-xs";

    // The little down-arrow drawn on top of the small dropdown
    public const string ArrowSmall =
        "pointer-events-none absolute right-2.5 top-1/2 -translate-y-1/2 text-muted text-xs";

    // ---------- Text ----------

    // Small uppercase label above a field
    public const string Label =
        "block font-body text-[11px] uppercase tracking-widest text-muted mb-2";

    // Small grey italic helper note
    public const string Hint =
        "font-body text-[11px] text-muted mt-2 italic";

    // ---------- Buttons and messages ----------

    // The big green Calculate button
    public const string Button =
        "w-full font-body font-medium tracking-wide text-cream bg-olive rounded-lg px-6 py-3 " +
        "transition-colors duration-150 hover:bg-oliveDk focus:outline-none focus:ring-1 focus:ring-oliveDk";

    // Lighter button (outline only), e.g. "Load Dawa Healthcare Pharmacy Parameters"
    public const string ButtonOutline =
        "w-full font-body font-medium tracking-wide text-olive bg-paper border border-olive rounded-lg px-6 py-3 " +
        "transition-colors duration-150 hover:bg-sand focus:outline-none focus:ring-1 focus:ring-oliveDk";

    // The brown box that shows error messages
    public const string ErrorBox =
        "mt-5 bg-cream border border-[#FF6B6B] text-[#FF9C9C] font-body text-sm rounded-lg px-4 py-3";

    // ---------- Results table ----------

    // A table row with a thin line underneath
    public const string Row = "border-b border-sand";

    // Left cell of a results row (the label)
    public const string CellLabel = "py-2.5 pr-2 text-muted";

    // Right cell of a results row (the value)
    public const string CellValue = "py-2.5 text-right font-semibold text-ink";

    // ---------- Module tabs (top of every page) ----------

    // The tab of the module that is open now
    public const string TabActive =
        "font-body text-sm font-medium rounded-lg px-4 py-2 border border-olive bg-olive text-cream";

    // The tab of the other module
    public const string Tab =
        "font-body text-sm font-medium rounded-lg px-4 py-2 border border-sand bg-paper text-ink " +
        "transition-colors hover:border-olive";

    // ---------- Simulator tables (many columns) ----------

    // Heading cell at the top of a column
    public const string TableHead =
        "px-3 py-2 text-[11px] uppercase tracking-wider text-muted font-medium text-center border-b border-sand align-bottom";

    // Normal cell with a number in it
    public const string TableCell = "px-3 py-1.5 text-center text-ink border-b border-sand";

    // ---------- Gantt chart ----------

    // Box of a customer being served
    public const string GanttBox =
        "h-12 flex items-center justify-center border border-cream -ml-px bg-olive font-semibold text-cream text-sm";

    // Box of a time when the server was idle
    public const string GanttIdle =
        "h-12 flex items-center justify-center border border-ink -ml-px bg-sand/60 italic text-muted text-xs";

    // Time written under the left edge of a box
    public const string GanttTime = "text-[11px] text-muted mt-1 -ml-1";
}
