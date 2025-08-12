using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY28
{
    internal class Program
    {
        class BudgetPlan
        {
            public double TotalBudget { get; private set; }
            public int TripDays { get; private set; }

            public Dictionary<string, double> Weights { get; private set; }
            public Dictionary<string, double> Minima { get; private set; }
            public Dictionary<string, double> Allocations { get; private set; }

            public BudgetPlan(double totalBudget, int tripDays, Dictionary<string, double> weights, Dictionary<string, double> minima)
            {
                TotalBudget = totalBudget;
                TripDays = tripDays;
                Weights = new Dictionary<string, double>(weights);
                Minima = new Dictionary<string, double>(minima);
                Allocations = new Dictionary<string, double>();

                Validate();
            }

            private void Validate()
            {
                if (TotalBudget <= 0 || TripDays <= 0)
                    throw new ArgumentException("Total budget and trip days must be greater than 0.");

                double weightSum = 0;
                foreach (var w in Weights.Values)
                    weightSum += w;

                if (Math.Abs(weightSum - 1.0) > 0.0001)
                    throw new ArgumentException("Weights must sum to 1.0 (100%).");

                foreach (var min in Minima.Values)
                    if (min < 0)
                        throw new ArgumentException("Minima must be non-negative.");
            }

            public void Allocate()
            {
                foreach (var cat in Weights.Keys)
                {
                    Allocations[cat] = TotalBudget * Weights[cat];
                }

                foreach (var cat in Minima.Keys)
                {
                    if (Allocations[cat] < Minima[cat])
                    {
                        double diff = Minima[cat] - Allocations[cat];
                        Allocations[cat] = Minima[cat];

                        double totalWeightOthers = 0;
                        foreach (var other in Allocations.Keys)
                            if (other != cat && Allocations[other] > Minima[other])
                                totalWeightOthers += Allocations[other] - Minima[other];

                        foreach (var other in Allocations.Keys)
                        {
                            if (other != cat && Allocations[other] > Minima[other] && totalWeightOthers > 0)
                            {
                                double reduction = diff * (Allocations[other] - Minima[other]) / totalWeightOthers;
                                Allocations[other] -= reduction;
                            }
                        }
                    }
                }
            }

            public void PrintPerDayBudget()
            {
                Console.WriteLine("\n Per-Day Budget ");
                foreach (var cat in Allocations)
                {
                    double perDay = cat.Value / TripDays;
                    Console.WriteLine($"{cat.Key}: {perDay:F2} per day (Total: {cat.Value:F2})");
                }

                double totalCheck = 0;
                foreach (var val in Allocations.Values)
                    totalCheck += val;

                Console.WriteLine($"\nTotal Allocated: {totalCheck:F2} (should equal {TotalBudget:F2})");
            }
        }

        static void Main()
        {
            Console.Write("Enter total budget: ");
            double budget = double.Parse(Console.ReadLine());

            Console.Write("Enter number of trip days: ");
            int days = int.Parse(Console.ReadLine());

            var categories = new List<string> { "Stay", "Transport", "Food", "Misc" };

            var weights = new Dictionary<string, double>();
            Console.WriteLine("\nEnter priority weights (total must equal 1.0):");
            foreach (var cat in categories)
            {
                Console.Write($"{cat} weight: ");
                weights[cat] = double.Parse(Console.ReadLine());
            }

            var minima = new Dictionary<string, double>();
            Console.WriteLine("\nEnter hard minima (can be 0 if none):");
            foreach (var cat in categories)
            {
                Console.Write($"{cat} minimum: ");
                minima[cat] = double.Parse(Console.ReadLine());
            }

            try
            {
                BudgetPlan plan = new BudgetPlan(budget, days, weights, minima);
                plan.Allocate();
                plan.PrintPerDayBudget();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

        }

    }
    
}
