# NADRA Queueing System Simulation

A Windows desktop application for exploring how long visitors wait at a NADRA (National Database and Registration Authority) office and how four service counters share the workload. Built with C#, .NET 10, Windows Forms and Blazor Hybrid.

## Run on Windows

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and ensure the Microsoft Edge WebView2 Runtime is available. From the repository folder, run

```powershell
dotnet run --project QueueingSimulation.csproj
```

Alternatively, open the project in Visual Studio with the **.NET desktop development** workload installed and press **F5**.

## Explore the NADRA office

### Counter board

The opening screen replays 100 visits from [the four-counter dataset](Data/nadra_4_counters.csv). Move the time slider to see who is being served, how many visitors are seated and waiting, and how many have finished. Hover over a bar on the Gantt chart to see a visitor's ID and service times.

At **13:00**, four hours after the 09:00 start, the board shows these tokens.

| Counter 1 | Counter 2 | Counter 3 | Counter 4 |
| --- | --- | --- | --- |
| F10 | F12 | F15 | F9 |

The dataset tracks arrival, admission, token collection, the main waiting area and counter service. **Seated and waiting** counts only visitors who have entered the main waiting area and have yet to start service. It excludes time spent outside and at the token desk.

### Simulator

1. Select **Simulator** in the sidebar and click **Load NADRA office values**.
2. Check the preset values below, choose FIFO or priority scheduling, then click **Simulate**.
3. Compare waiting times and counter utilization. Try changing the number of counters from four to five while keeping the other settings fixed. Repeat each scenario several times because arrivals and service times are randomly generated.

| Setting | NADRA preset |
| --- | --- |
| Inter-arrival time | Poisson, mean 5.2 minutes |
| Service time | Uniform, 15–20 minutes |
| Service counters | 4 |

The preset is defined in [Simulator.razor.cs](Pages/Simulator.razor.cs). Editing the CSV changes the counter board replay. The simulator uses the preset or your inputs to generate a new queue.

### Calculator

Use **Calculator** to estimate queue length, waiting time and utilization. Choose **Single Server** for one counter or **Multi Server** for several counters. For the four-counter office, set **Number of Servers (c)** to 4.

| Counters | Supported queueing models |
| --- | --- |
| One | M/M/1, M/G/1, G/G/1 |
| Multiple | M/M/c, M/G/c, G/G/c |

## Publish for Windows x64

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -o publish
```

Keep the entire output folder together, including `Data` and `wwwroot`. Launch `publish\QueueingSimulation.exe` on a Windows machine with WebView2 installed.

## Developer reference


### Folder map

```
nadra-queueing-system-simulation/
│
├── Calculators/              <- THE MATHS (one file per model)
│   ├── MM1Calculator.cs         M/M/1 formulas
│   ├── MG1Calculator.cs         M/G/1 formulas (Pollaczek-Khinchine)
│   ├── GG1Calculator.cs         G/G/1 formulas (Marchal's approximation)
│   ├── MMcCalculator.cs         M/M/c formulas (P0, Lq with c servers)
│   ├── MGcCalculator.cs         M/G/c formulas (M/M/c corrected by (Ca2 + Cs2) / 2)
│   └── GGcCalculator.cs         G/G/c formulas (Allen-Cunneen approximation)
│
├── Simulators/               <- THE SIMULATOR (one file per step)
│   ├── CpLookupBuilder.cs       CP and CP lookup table for arrivals (until CP reaches 1)
│   ├── CustomerGenerator.cs     random service, priority, inter-arrival and arrival times
│   ├── ServerScheduler.cs       FIFO / priority, servers, times, Gantt charts
│   ├── SimulationStatistics.cs  averages (also priority wise) and utilization
│   ├── GraphBuilder.cs          queue length Q(t) + server utilization B(t) graphs
│   └── QueueSimulator.cs        runs all the steps in order
│
├── Models/
│   ├── QueueResult.cs        <- a "box" that holds the calculator answers
│   ├── SimulationSettings.cs <- everything typed on the Simulator page
│   ├── SimulationResult.cs   <- everything the simulator produced
│   ├── CpRow.cs              <- one row of the CP lookup table
│   ├── SimCustomer.cs        <- one simulated customer
│   ├── GanttBlock.cs         <- one box of a Gantt chart
│   ├── TimeGraph.cs          <- a step graph (queue length or server utilization)
│   ├── GraphArea.cs          <- one shaded area under a graph (A1, A2 ...)
│   └── EventMark.cs          <- one arrival / departure arrow under a graph
│
├── Helpers/                  <- small tools used by the page
│   ├── InputHelper.cs           Uniform / Normal / Gamma -> mean and variance, plus checking
│   │                            (also the Number of Servers and the Simulator inputs)
│   ├── UnitHelper.cs            seconds / minutes / hours conversion
│   ├── Format.cs                how numbers are written on the Simulator page
│   └── Styles.cs                the long Tailwind style lists, named once
│
├── Pages/                    <- THE PAGES
│   ├── Board.razor              Four-counter replay and timeline
│   ├── Index.razor              Calculator: what the page LOOKS like (design only)
│   ├── Index.razor.cs           Calculator: what the page DOES (reads inputs, calls calculators)
│   ├── Simulator.razor          Simulator: the input card + where each result part goes
│   └── Simulator.razor.cs       Simulator: what the page DOES (checks inputs, runs the simulation)
│
├── SimulatorParts/           <- THE SIMULATOR RESULTS (one small "component" per part)
│   ├── RandomObservationsTable.razor   table 1: CP lookup + random times
│   ├── SimulationTable.razor           table 2: start, end, turnaround, waiting, response
│   ├── GanttCharts.razor               one Gantt chart per server
│   ├── TimeGraphChart.razor            one Q(t) or B(t) graph (design)
│   ├── TimeGraphChart.razor.cs         ... and its drawing maths
│   └── PerformanceMeasures.razor       the averages and utilization
│
├── Shared/MainLayout.razor   <- frame around every page + sidebar navigation
├── wwwroot/                  <- THE OUTER SHELL shown inside the window
│   ├── index.html               loads the styles and holds <div id="app">
│   ├── css/app.css              all the styles (built from the Styling folder)
│   └── fonts/                   Inter + Cormorant Garamond (work offline)
│
├── Styling/                  <- only needed if you add NEW Tailwind classes
│   ├── tailwind.config.js       our colour and font names
│   └── input.css                font setup + Tailwind start file
│
├── Routes.razor              <- picks which page to show
├── _Imports.razor            <- shared "using" lines for all .razor files
├── MainForm.cs               <- the app window (holds the BlazorWebView)
├── Program.cs                <- where the app starts (opens MainForm)
└── QueueingSimulation.csproj <- project settings
```

### Where do I change X?

| I want to change...                          | Open this file                    |
|----------------------------------------------|-----------------------------------|
| the M/M/1 formula                            | `Calculators/MM1Calculator.cs`    |
| the M/G/1 formula                            | `Calculators/MG1Calculator.cs`    |
| the G/G/1 formula                            | `Calculators/GG1Calculator.cs`    |
| the M/M/c formula                            | `Calculators/MMcCalculator.cs`    |
| the M/G/c formula                            | `Calculators/MGcCalculator.cs`    |
| the G/G/c formula                            | `Calculators/GGcCalculator.cs`    |
| which boxes/dropdowns appear on the page     | `Pages/Index.razor`               |
| how typed values are checked / error texts   | `Pages/Index.razor.cs`            |
| how Uniform / Normal / Gamma give mean+variance | `Helpers/InputHelper.cs`       |
| seconds / minutes / hours conversion         | `Helpers/UnitHelper.cs`           |
| the look of all text boxes / buttons         | `Helpers/Styles.cs`               |
| the colours or fonts                         | `Styling/tailwind.config.js`, then rebuild `wwwroot/css/app.css` (see that file) |
| the window title / size                      | `MainForm.cs`                     |
| the simulator CP formulas                    | `Simulators/CpLookupBuilder.cs`   |
| the simulator service time / priority formulas | `Simulators/CustomerGenerator.cs` |
| FIFO / priority rules, Gantt charts          | `Simulators/ServerScheduler.cs`   |
| the simulator performance measures           | `Simulators/SimulationStatistics.cs` |
| the queue length / utilization graphs        | `Simulators/GraphBuilder.cs` (drawing: `SimulatorParts/TimeGraphChart.razor.cs`) |
| the Simulator input boxes                    | `Pages/Simulator.razor`           |
| the Simulator input checks / error texts     | `Helpers/InputHelper.cs`          |
| a Simulator result table / chart / measure   | the matching file in `SimulatorParts/` |

### What happens when you click "Calculate"

1. `Index.razor` -> the button runs `Calculate()` in `Index.razor.cs`.
2. `Calculate()` checks a model is selected (and, for Multi Server, that the
   Number of Servers is a whole number of 1 or more).
3. `ReadArrivalInputs()` and `ReadServiceInputs()` read and check the boxes
   and turn them into a **mean time** (and a **variance** where needed).
4. `Calculate()` calls ONE calculator:
   - Single Server: `MM1Calculator`, `MG1Calculator` or `GG1Calculator`
   - Multi Server:  `MMcCalculator`, `MGcCalculator` or `GGcCalculator`
5. The calculator does the maths and returns a `QueueResult`.
6. The page shows the error (if `IsValid` is false) or the results table.

### The formulas

```
lambda = 1 / (mean inter-arrival time)       mu  = 1 / (mean service time)
rho    = lambda / mu       (must be below 1, otherwise the queue is unstable)
P0     = 1 - rho           (probability the server is idle)

M/M/1 :  Lq = rho^2 / (1 - rho)
M/G/1 :  Lq = (lambda^2 * serviceVariance + rho^2) / (2 * (1 - rho))
G/G/1 :  Ca2 = arrivalVariance / meanArrival^2
         Cs2 = serviceVariance / meanService^2
         Lq  = rho^2 (1 + Cs2) (Ca2 + rho^2 Cs2) / [2 (1 - rho) (1 + rho^2 Cs2)]

All models:   Wq = Lq / lambda     W = Wq + meanService     L = lambda * W
```

Multi server (c servers sharing one waiting line):

```
a      = lambda / mu               rho = lambda / (mu * c)   (must be below 1)

P0     = [ SUM(n = 0 to c-1) a^n / n!  +  a^c / c! * 1 / (1 - rho) ] ^ -1

M/M/c :  Lq = P0 * a^c * rho / ( c! * (1 - rho)^2 )        Wq = Lq / lambda

M/G/c :  Ca2 = 1                     (random arrivals)
         Cs2 = serviceVariance / meanService^2
         Wq  = Wq(M/M/c) * (Ca2 + Cs2) / 2                 Lq = lambda * Wq

G/G/c :  Ca2 = arrivalVariance / meanArrival^2
         Cs2 = serviceVariance / meanService^2
         Wq  = Wq(M/M/c) * (Ca2 + Cs2) / 2                 Lq = lambda * Wq

All models:   W = Wq + meanService     L = lambda * W
```

For Multi Server, P0 in the results is the chance the whole system is empty.

For M/G/1 (service time) and G/G/1 (arrival and service time) you pick the
distribution from a dropdown. The page then asks for different inputs, and the
mean and variance are worked out for you:

```
Uniform  (type Minimum and Maximum)
         mean = (min + max) / 2          variance = (max - min)^2 / 12

Normal   (type a mean OR a rate, plus a Standard Deviation)
         mean = what you typed (or 1 / rate)     variance = standard deviation^2

Gamma    (type k = shape parameter and theta = scale parameter)
         mean = k * theta                variance = k * theta^2
```

Notes:
- theta is the gamma "scale" parameter (it is NOT an angle). Some books use a
  "rate" instead, where rate = 1 / theta.
- The variance is never typed in and never shown in the results.

### The Simulator module

Inputs: arrival lambda + distribution, service mu + distribution, number of
servers, and FIFO or priority. The number of customers is not typed: the CP
table grows until its CP reaches 1, and there is one customer for every row.

```
CP table (arrivals), x = number of minutes between arrivals:
  Poisson     : P(x) = e^(-lambda) * lambda^x / x!     CP = running total of P(x)
                (each P(x) rounded to 4 decimals before adding, like the hand solution)
  Uniform     : CP(x) = (x - a) / (b - a)              x = a, a+1, ... , b
  CP lookup   : 0 for the first row, then CP of the row above + 0.0001
  Rows        : added until CP reaches 1.0000 (Uniform: x = a ... b);
                one customer per row

Random inter-arrival : 4-decimal random number R, find the row where
                       CP lookup <= R <= CP  ->  that row's minutes
                       (customer 1 always arrives at 0)
Random arrival       : running total of the inter-arrival times
Random service time  : Exponential : -mu * ln(R)
                       Gamma       : -mean * ln(R),  mean = k * theta
                       Uniform     : a + (b - a) * R
                       rounded to whole minutes, at least 1 minute
Random priority      : 1, 2 or 3   (1 = highest), queue discipline "Priority" only

Turnaround = end - arrival     Waiting = start - arrival     Response = start - arrival
```

Performance measures (n = number of customers):

```
Average inter-arrival time = sum of inter-arrival times / n
Average service time       = sum of service times / n
Average turnaround time    = sum of turnaround times / n
Average waiting time       = sum of waiting times / n
Average response time      = sum of response times / n
Priority wise (Priority only), for p = 1, 2, 3:
  average turnaround / waiting / response time of the customers with priority p
Server utilization (every server) = service time given by that server / TOTAL service time
Total system utilization          = TOTAL service time / (servers * end of the last service)
```

Graphs (like Figure 19.6 of the hand simulation):

```
Queue length graph         : customers waiting at time T (arrival -> service start)
Server utilization graphs  : one per server, 1 = busy, 0 = idle (service start -> service end)
Every block above 0 is one shaded area: A1, A2 ... (queue), then A3, A4 ... (servers)
Drawn like the next event simulation: hatched step graphs, with the arrivals
c1, c2 ... and departures d1, d2 ... marked under the time axis.
```

Priority is non-preemptive: a customer who has started service is never
interrupted. When a server becomes free it takes the waiting customer with
the smallest priority number (ties: who arrived first).
