// =====================================================================
// Simulator.razor.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   This file is the "brain" of the Simulator page. It sits NEXT TO
//   Simulator.razor:
//
//        Simulator.razor     -> what the page LOOKS like  (HTML / design)
//        Simulator.razor.cs  -> what the page DOES        (this file, C# code)
//
//   This file does 3 things:
//     1. Stores whatever the user types / selects         (VARIABLES)
//     2. Checks those values and runs the simulation      (Simulate)
//     3. Gives the formula hints shown under the inputs
//
//   NOT here:
//     - the input checks   -> Helpers/InputHelper.cs
//     - the simulation     -> Simulators folder
//     - the result tables, Gantt charts, graphs and measures
//                          -> SimulatorParts folder
// =====================================================================

using QueueingSimulation.Helpers;
using QueueingSimulation.Models;
using QueueingSimulation.Simulators;

namespace QueueingSimulation.Pages;

public partial class Simulator
{
    // =================================================================
    // PART 1: VARIABLES (the page's memory)
    // -----------------------------------------------------------------
    // Each input box on the page is "bound" to one variable below.
    // "double?" = a number OR empty,  "int?" = a WHOLE number OR empty.
    // =================================================================

    // ---------- Arrival inputs ----------

    // "Poisson" or "Uniform"
    private string ArrivalDistribution = "Poisson";

    private double? ArrivalLambda;   // Poisson: lambda
    private int? ArrivalA;           // Uniform: a (smallest minutes between arrivals)
    private int? ArrivalB;           // Uniform: b (largest minutes between arrivals)

    // ---------- Service inputs ----------

    // "Exponential", "Uniform" or "Gamma"
    private string ServiceDistribution = "Exponential";

    private double? ServiceMu;       // Exponential: mu (mean service time)
    private double? ServiceK;        // Gamma: shape k
    private double? ServiceTheta;    // Gamma: scale theta  (mean = k * theta)
    private double? ServiceA;        // Uniform: a (smallest service time)
    private double? ServiceB;        // Uniform: b (largest service time)

    // ---------- Simulation inputs ----------

    private int? NumberOfServers;

    // "FIFO" or "Priority"
    private string Discipline = "FIFO";

    // ---------- Results ----------

    // Text of the current error (empty = no error to show)
    private string ErrorMessage = "";

    // true = show the tables, Gantt charts and measures
    private bool ShowResults = false;

    // The latest answers from the simulator
    private SimulationResult Result = new SimulationResult();


    // =================================================================
    // PART 2: SMALL "QUESTION" METHODS
    // -----------------------------------------------------------------
    // Used by Simulator.razor to decide which input boxes to show.
    // =================================================================

    private bool ArrivalIsUniform()
    {
        return ArrivalDistribution == "Uniform";
    }

    private bool ServiceIsUniform()
    {
        return ServiceDistribution == "Uniform";
    }


    // Values measured from Data/nadra_4_counters.csv
    private void LoadNadraParameters()
    {
        ArrivalDistribution = "Poisson";
        ArrivalLambda = 5.2;
        ServiceDistribution = "Uniform";
        ServiceA = 15;
        ServiceB = 20;
        NumberOfServers = 4;
        ErrorMessage = "";
    }


    // =================================================================
    // PART 3: THE SIMULATE BUTTON
    // -----------------------------------------------------------------
    // Steps:
    //   1. Clear old results and errors
    //   2. Check the arrival, service and server inputs (InputHelper)
    //   3. Put the values in a SimulationSettings box
    //   4. Run the simulation and show the results
    // =================================================================

    private void Simulate()
    {
        // ----- Step 1: start fresh -----
        ErrorMessage = "";
        ShowResults = false;

        // ----- Step 2: check the inputs -----
        // Each check gives back "" when fine, or the error text to show.
        ErrorMessage = InputHelper.CheckSimArrival(ArrivalDistribution, ArrivalLambda, ArrivalA, ArrivalB);
        if (ErrorMessage != "")
        {
            return;   // "return" = stop here, do nothing more
        }

        ErrorMessage = InputHelper.CheckSimService(ServiceDistribution, ServiceMu, ServiceK, ServiceTheta,
                                                   ServiceA, ServiceB);
        if (ErrorMessage != "")
        {
            return;
        }

        ErrorMessage = InputHelper.CheckServers(NumberOfServers);
        if (ErrorMessage != "")
        {
            return;
        }

        // ----- Step 3: fill the settings box -----
        // ".Value" takes the actual number out of a "double?" or "int?".
        // We only copy the boxes of the chosen distribution: those are the
        // ones that were checked above (and the only ones the simulator uses).
        SimulationSettings settings = new SimulationSettings();

        settings.ArrivalDistribution = ArrivalDistribution;
        if (ArrivalIsUniform())
        {
            settings.ArrivalA = ArrivalA.Value;
            settings.ArrivalB = ArrivalB.Value;
        }
        else
        {
            settings.ArrivalLambda = ArrivalLambda.Value;
        }

        settings.ServiceDistribution = ServiceDistribution;
        if (ServiceIsUniform())
        {
            settings.ServiceA = ServiceA.Value;
            settings.ServiceB = ServiceB.Value;
        }
        else if (ServiceDistribution == "Gamma")
        {
            settings.ServiceK = ServiceK.Value;
            settings.ServiceTheta = ServiceTheta.Value;
        }
        else
        {
            settings.ServiceMu = ServiceMu.Value;
        }

        settings.Servers = NumberOfServers.Value;
        settings.Discipline = Discipline;

        // ----- Step 4: run the simulation and show the results -----
        Result = QueueSimulator.Run(settings);

        // The simulator found a problem
        if (Result.IsValid == false)
        {
            ErrorMessage = Result.ErrorMessage;
            return;
        }

        ShowResults = true;
    }


    // =================================================================
    // PART 4: FORMULA HINTS UNDER THE INPUTS
    // =================================================================

    // The CP formula of the chosen arrival distribution (shown as a hint)
    private string ArrivalFormula()
    {
        if (ArrivalDistribution == "Poisson")
        {
            return "CP uses  P(x) = e^(−λ) · λ^x / x!";
        }
        return "CP uses  F(x) = (x − a) / (b − a)";
    }

    // The service time formula of the chosen service distribution (shown as a hint)
    private string ServiceFormula()
    {
        if (ServiceDistribution == "Uniform")
        {
            return "Service time = a + (b − a) · R";
        }
        if (ServiceDistribution == "Gamma")
        {
            // show the mean as soon as both boxes are filled in
            if (ServiceK != null && ServiceTheta != null)
            {
                // up to 4 decimals, so values like 2.3313 are shown in full
                double k = ServiceK.Value;
                double theta = ServiceTheta.Value;
                return "Mean = k · θ = " + k.ToString("0.####") + " × " + theta.ToString("0.####") + " = " +
                       (k * theta).ToString("0.####") + ",  Service time = −mean · ln(R)";
            }
            return "Mean = k · θ,  Service time = −mean · ln(R)";
        }
        return "Service time = −μ · ln(R)";
    }
}
