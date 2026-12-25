// =====================================================================
// Index.razor.cs
// ---------------------------------------------------------------------
// PURPOSE:
//   This file is the "brain" of the page. It sits NEXT TO Index.razor:
//
//        Index.razor     -> what the page LOOKS like  (HTML / design)
//        Index.razor.cs  -> what the page DOES        (this file, C# code)
//
//   They are two halves of the SAME page, which is why the class below
//   is called "partial" (= "this class is split across two files").
//
//   This file does 4 things:
//     1. Stores whatever the user types / selects         (VARIABLES)
//     2. Reads and checks those values                    (ReadArrivalInputs, ReadServiceInputs)
//     3. Calls the correct calculator                     (Calculate)
//          single server : MM1 / MG1 / GG1
//          multi server  : MMc / MGc / GGc
//     4. Provides small helpers for the page              (labels, placeholders, time display)
//
//   The actual queuing MATHS is NOT here. It lives in the Calculators folder.
// =====================================================================

using QueueingSimulation.Calculators;
using QueueingSimulation.Helpers;
using QueueingSimulation.Models;

namespace QueueingSimulation.Pages;

public partial class Index
{
    // =================================================================
    // PART 1: VARIABLES (the page's memory)
    // -----------------------------------------------------------------
    // Each input box on the page is "bound" to one variable below.
    // When the user types, the variable updates automatically.
    //
    // "double?" means "a number OR empty" (a box nobody typed in yet).
    // =================================================================

    // ---------- Server type selection ----------

    // "Single" = one server  (M/M/1, M/G/1, G/G/1)
    // "Multi"  = c servers   (M/M/c, M/G/c, G/G/c)
    private string ServerType = "Single";

    // Multi server only: the number of servers (c) typed by the user.
    // "int?" means "a WHOLE number OR empty", so decimals are not accepted.
    private int? NumberOfServers;

    // ---------- Model selection ----------

    // "None", "MM1", "MG1" or "GG1"
    // (the same codes are used for multi server: "MM1" then means M/M/c, and so on)
    private string SelectedModel = "None";

    // ---------- Inter-arrival time inputs ----------

    // "Mean" = user types the mean time between arrivals
    // "Rate" = user types the arrival rate directly
    private string ArrivalMode = "Mean";

    // The number typed in the main arrival box (meaning depends on ArrivalMode)
    private double? ArrivalValue;

    // G/G/1 only: which distribution the inter-arrival time follows
    //   "Uniform" = user types a minimum and a maximum
    //   "Normal"  = user types a mean (or rate) and a standard deviation
    //   "Gamma"   = user types k (shape) and theta (scale)
    private string ArrivalDistribution = "Uniform";

    private double? ArrivalMin;             // Uniform: typed minimum
    private double? ArrivalMax;             // Uniform: typed maximum
    private double? ArrivalStdDev;          // Normal: typed standard deviation
    private double? ArrivalK;               // Gamma: typed k (shape parameter)
    private double? ArrivalTheta;           // Gamma: typed theta (scale parameter)

    // ---------- Service time inputs ----------

    // "Mean" = user types the mean service time
    // "Rate" = user types the service rate directly
    private string ServiceMode = "Mean";

    // The number typed in the main service box (meaning depends on ServiceMode)
    private double? ServiceValue;

    // M/G/1 and G/G/1: which distribution the service time follows
    //   "Uniform" = user types a minimum and a maximum
    //   "Normal"  = user types a mean (or rate) and a standard deviation
    //   "Gamma"   = user types k (shape) and theta (scale)
    private string ServiceDistribution = "Uniform";

    private double? ServiceMin;             // Uniform: typed minimum
    private double? ServiceMax;             // Uniform: typed maximum
    private double? ServiceStdDev;          // Normal: typed standard deviation
    private double? ServiceK;               // Gamma: typed k (shape parameter)
    private double? ServiceTheta;           // Gamma: typed theta (scale parameter)

    // ---------- Results ----------

    // Unit used to DISPLAY times: "Seconds", "Minutes" or "Hours"
    private string ResultUnit = "Minutes";

    // Text of the current error (empty = no error to show)
    private string ErrorMessage = "";

    // true = show the results table, false = hide it
    private bool ShowResults = false;

    // The latest answers from a calculator
    private QueueResult Result = new QueueResult();

    // ---------- Working values ----------
    // These are filled in by ReadArrivalInputs / ReadServiceInputs and then
    // handed to the calculator. All times are in minutes.

    private double meanArrival = 0;
    private double arrivalVariance = 0;
    private double meanService = 0;
    private double serviceVariance = 0;


    // =================================================================
    // PART 2: SMALL "QUESTION" METHODS
    // -----------------------------------------------------------------
    // The page asks these questions to decide what to show. Putting them
    // in methods keeps the page (Index.razor) short and easy to read.
    // =================================================================

    // Is the user working with more than one server (M/M/c, M/G/c, G/G/c)?
    private bool IsMultiServer()
    {
        return ServerType == "Multi";
    }

    // Were the results on screen made by a multi server calculator?
    // (We check the result itself, so the table stays correct even if the
    //  user changes the Server Type dropdown after clicking Calculate.)
    private bool ResultIsMultiServer()
    {
        return Result.ModelCode == "MMc" || Result.ModelCode == "MGc" || Result.ModelCode == "GGc";
    }

    // Does the arrival side let the user choose a distribution
    // (Uniform / Normal / Gamma)? Only G/G/1 does.
    private bool ArrivalHasDistribution()
    {
        return SelectedModel == "GG1";
    }

    // Does the service side let the user choose a distribution
    // (Uniform / Normal / Gamma)? M/G/1 and G/G/1 do.
    private bool ServiceHasDistribution()
    {
        return SelectedModel == "MG1" || SelectedModel == "GG1";
    }

    // Is the arrival side using the Uniform distribution (Min & Max)?
    private bool ArrivalIsUniform()
    {
        return ArrivalHasDistribution() && ArrivalDistribution == "Uniform";
    }

    // Is the arrival side using the Normal distribution (mean/rate + standard deviation)?
    private bool ArrivalIsNormal()
    {
        return ArrivalHasDistribution() && ArrivalDistribution == "Normal";
    }

    // Is the arrival side using the Gamma distribution (k and theta)?
    private bool ArrivalIsGamma()
    {
        return ArrivalHasDistribution() && ArrivalDistribution == "Gamma";
    }

    // Is the service side using the Uniform distribution (Min & Max)?
    private bool ServiceIsUniform()
    {
        return ServiceHasDistribution() && ServiceDistribution == "Uniform";
    }

    // Is the service side using the Normal distribution (mean/rate + standard deviation)?
    private bool ServiceIsNormal()
    {
        return ServiceHasDistribution() && ServiceDistribution == "Normal";
    }

    // Is the service side using the Gamma distribution (k and theta)?
    private bool ServiceIsGamma()
    {
        return ServiceHasDistribution() && ServiceDistribution == "Gamma";
    }

    // Turns the code ("MM1") into friendly text ("M/M/1") for the page.
    // For multi server the last part becomes "c", for example "M/M/c".
    private string ModelLabel(string code)
    {
        if (IsMultiServer())
        {
            if (code == "MM1")
            {
                return "M/M/c";
            }
            if (code == "MG1")
            {
                return "M/G/c";
            }
            if (code == "GG1")
            {
                return "G/G/c";
            }
            return "None";
        }

        if (code == "MM1")
        {
            return "M/M/1";
        }
        if (code == "MG1")
        {
            return "M/G/1";
        }
        if (code == "GG1")
        {
            return "G/G/1";
        }
        return "None";
    }

    // Grey hint text inside the main arrival box.
    private string ArrivalPlaceholder()
    {
        if (ArrivalMode == "Rate")
        {
            return "Arrival Rate (customers per minute)";
        }
        return "Mean Inter-Arrival Time (minutes)";
    }

    // Grey hint text inside the main service box.
    private string ServicePlaceholder()
    {
        if (ServiceMode == "Rate")
        {
            return "Service Rate (customers per minute)";
        }
        return "Mean Service Time (minutes)";
    }

    // Takes a time in MINUTES and returns text in the chosen unit,
    // for example "25.0000 min" or "1500.0000 sec".
    private string ShowTime(double minutes)
    {
        double converted = UnitHelper.ConvertTime(minutes, ResultUnit);
        return converted.ToString("F4") + " " + UnitHelper.Suffix(ResultUnit);
    }


    // =================================================================
    // PART 3: READING AND CHECKING THE INPUTS
    // -----------------------------------------------------------------
    // Both methods below work the same way:
    //   - they check what the user typed
    //   - if something is wrong, they RETURN the error text
    //   - if everything is fine, they save the values and RETURN ""
    //     (an empty text means "no error")
    // =================================================================

    // Reads the inter-arrival inputs and fills in:
    //     meanArrival, and (for G/G/1) arrivalVariance
    private string ReadArrivalInputs()
    {
        // ----- Case A: Uniform distribution (G/G/1 only) -----
        // Min and Max are enough to work out BOTH the mean and the variance,
        // so we do not need anything else.
        if (ArrivalIsUniform())
        {
            string minMaxError = InputHelper.CheckMinMax(ArrivalMin, ArrivalMax, "Inter-Arrival");
            if (minMaxError != "")
            {
                return minMaxError;
            }

            // ".Value" takes the actual number out of a "double?".
            // This is safe here because CheckMinMax already confirmed it is not empty.
            meanArrival = InputHelper.MeanFromMinMax(ArrivalMin.Value, ArrivalMax.Value);
            arrivalVariance = InputHelper.VarianceFromMinMax(ArrivalMin.Value, ArrivalMax.Value);
            return "";
        }

        // ----- Case B: Gamma distribution (G/G/1 only) -----
        // k and theta are enough to work out BOTH the mean and the variance:
        //     mean = k * theta        variance = k * theta^2
        if (ArrivalIsGamma())
        {
            string gammaError = InputHelper.CheckGamma(ArrivalK, ArrivalTheta, "Inter-Arrival");
            if (gammaError != "")
            {
                return gammaError;
            }

            meanArrival = InputHelper.MeanFromGamma(ArrivalK.Value, ArrivalTheta.Value);
            arrivalVariance = InputHelper.VarianceFromGamma(ArrivalK.Value, ArrivalTheta.Value);
            return "";
        }

        // ----- Case C: user typed a Rate or a Mean -----
        // Used by M/M/1, by M/G/1 (arrival side) and by the Normal distribution.
        // First make sure a positive number was typed.
        if (ArrivalValue == null || ArrivalValue <= 0)
        {
            if (ArrivalMode == "Rate")
            {
                return "Please enter a valid Arrival Rate (greater than 0).";
            }
            return "Please enter a valid Mean Inter-Arrival Time (greater than 0).";
        }

        // Turn the typed number into a MEAN time.
        if (ArrivalMode == "Rate")
        {
            // mean time = 1 / rate
            meanArrival = 1.0 / ArrivalValue.Value;
        }
        else
        {
            meanArrival = ArrivalValue.Value;
        }

        // Normal distribution (G/G/1) also needs the standard deviation.
        if (ArrivalIsNormal())
        {
            string stdDevError = InputHelper.CheckStdDev(ArrivalStdDev, "Inter-Arrival");
            if (stdDevError != "")
            {
                return stdDevError;
            }

            // variance = standard deviation squared
            arrivalVariance = InputHelper.VarianceFromStdDev(ArrivalStdDev.Value);
        }

        return "";
    }

    // Reads the service inputs and fills in:
    //     meanService, and (for M/G/1 and G/G/1) serviceVariance
    private string ReadServiceInputs()
    {
        // ----- Case A: Uniform distribution (M/G/1 or G/G/1) -----
        // Min and Max are enough to work out BOTH the mean and the variance.
        if (ServiceIsUniform())
        {
            string minMaxError = InputHelper.CheckMinMax(ServiceMin, ServiceMax, "Service");
            if (minMaxError != "")
            {
                return minMaxError;
            }

            meanService = InputHelper.MeanFromMinMax(ServiceMin.Value, ServiceMax.Value);
            serviceVariance = InputHelper.VarianceFromMinMax(ServiceMin.Value, ServiceMax.Value);
            return "";
        }

        // ----- Case B: Gamma distribution (M/G/1 or G/G/1) -----
        // k and theta are enough to work out BOTH the mean and the variance:
        //     mean = k * theta        variance = k * theta^2
        if (ServiceIsGamma())
        {
            string gammaError = InputHelper.CheckGamma(ServiceK, ServiceTheta, "Service");
            if (gammaError != "")
            {
                return gammaError;
            }

            meanService = InputHelper.MeanFromGamma(ServiceK.Value, ServiceTheta.Value);
            serviceVariance = InputHelper.VarianceFromGamma(ServiceK.Value, ServiceTheta.Value);
            return "";
        }

        // ----- Case C: user typed a Rate or a Mean -----
        // Used by M/M/1 and by the Normal distribution.
        if (ServiceValue == null || ServiceValue <= 0)
        {
            if (ServiceMode == "Rate")
            {
                return "Please enter a valid Service Rate (greater than 0).";
            }
            return "Please enter a valid Mean Service Time (greater than 0).";
        }

        if (ServiceMode == "Rate")
        {
            // mean time = 1 / rate
            meanService = 1.0 / ServiceValue.Value;
        }
        else
        {
            meanService = ServiceValue.Value;
        }

        // Normal distribution (M/G/1 and G/G/1) also needs the standard deviation.
        if (ServiceIsNormal())
        {
            string stdDevError = InputHelper.CheckStdDev(ServiceStdDev, "Service");
            if (stdDevError != "")
            {
                return stdDevError;
            }

            // variance = standard deviation squared
            serviceVariance = InputHelper.VarianceFromStdDev(ServiceStdDev.Value);
        }

        return "";
    }


    // =================================================================
    // PART 4: THE CALCULATE BUTTON
    // -----------------------------------------------------------------
    // Runs when the user clicks "Calculate". The steps are:
    //   1. Clear old messages
    //   2. Make sure a model is selected
    //      (and, for multi server, a valid number of servers)
    //   3. Read + check the arrival inputs
    //   4. Read + check the service inputs
    //   5. Call the calculator for the chosen model (single or multi server)
    //   6. Show either the error or the results
    // =================================================================
    private void Calculate()
    {
        // ----- Step 1: clear old messages and hide old results -----
        ErrorMessage = "";
        ShowResults = false;

        // ----- Step 2: a model must be chosen -----
        if (SelectedModel == "None")
        {
            if (IsMultiServer())
            {
                ErrorMessage = "Please select a queuing model (M/M/c, M/G/c, or G/G/c).";
            }
            else
            {
                ErrorMessage = "Please select a queuing model (M/M/1, M/G/1, or G/G/1).";
            }
            return;   // "return" = stop here, do nothing more
        }

        // ----- Step 2b: multi server needs a valid number of servers -----
        if (IsMultiServer())
        {
            string serversError = InputHelper.CheckServers(NumberOfServers);
            if (serversError != "")
            {
                ErrorMessage = serversError;
                return;
            }
        }

        // ----- Step 3: arrival inputs -----
        string error = ReadArrivalInputs();
        if (error != "")
        {
            ErrorMessage = error;
            return;
        }

        // ----- Step 4: service inputs -----
        error = ReadServiceInputs();
        if (error != "")
        {
            ErrorMessage = error;
            return;
        }

        // ----- Step 5: call the correct calculator -----
        QueueResult answer;

        if (IsMultiServer())
        {
            // ".Value" takes the actual number out of an "int?".
            // This is safe here because CheckServers already confirmed it is not empty.
            int servers = NumberOfServers.Value;

            if (SelectedModel == "MM1")
            {
                answer = MMcCalculator.Calculate(meanArrival, meanService, servers);
            }
            else if (SelectedModel == "MG1")
            {
                answer = MGcCalculator.Calculate(meanArrival, meanService, serviceVariance, servers);
            }
            else
            {
                // The only model left is G/G/c
                answer = GGcCalculator.Calculate(meanArrival, arrivalVariance, meanService, serviceVariance, servers);
            }
        }
        else if (SelectedModel == "MM1")
        {
            answer = MM1Calculator.Calculate(meanArrival, meanService);
        }
        else if (SelectedModel == "MG1")
        {
            answer = MG1Calculator.Calculate(meanArrival, meanService, serviceVariance);
        }
        else
        {
            // The only model left is G/G/1
            answer = GG1Calculator.Calculate(meanArrival, arrivalVariance, meanService, serviceVariance);
        }

        // ----- Step 6: show the error, or show the results -----
        // The calculator reports a problem (for example an unstable system)
        // by setting IsValid to false.
        if (answer.IsValid == false)
        {
            ErrorMessage = answer.ErrorMessage;
            return;
        }

        Result = answer;
        ShowResults = true;
    }
}
