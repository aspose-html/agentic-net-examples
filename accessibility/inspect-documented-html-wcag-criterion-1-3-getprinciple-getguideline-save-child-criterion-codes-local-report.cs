// Inspect documented HTML WCAG criterion 1.3 through WebAccessibility.Rules.GetPrinciple and GetGuideline and save its child criterion codes in a local report.

using System;

class Program
{
    static void Main()
    {
        try
        {
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            var principle = webAccessibility.Rules.GetPrinciple("1");
            if (principle == null)
            {
                Console.WriteLine("Principle not found.");
                return;
            }

            var guideline = principle.GetGuideline("1.3");
            if (guideline == null)
            {
                Console.WriteLine("Guideline not found.");
                return;
            }

            string[] childCodes = new string[] { "1.3.1", "1.3.2", "1.3.3", "1.3.4" };
            string reportPath = "WCAG_1_3_Report.txt";

            using (var writer = new System.IO.StreamWriter(reportPath, false))
            {
                foreach (var code in childCodes)
                {
                    var criterion = guideline.GetCriterion(code);
                    if (criterion != null)
                    {
                        writer.WriteLine($"{criterion.Code}:{criterion.Description} - {criterion.Level}");
                        foreach (Aspose.Html.Accessibility.IRule technique in criterion.SufficientTechniques)
                        {
                            writer.WriteLine($"  Technique {technique.Code}: {technique.Description}");
                        }
                    }
                }
            }

            Console.WriteLine($"Report saved to {System.IO.Path.GetFullPath(reportPath)}");
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}