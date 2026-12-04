// Create WebAccessibility, build validator for guideline "1.2" using ValidationBuilder.All, validate Sample.html, and save formatted report to ReportGuideline1_2.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare input HTML file
            string inputPath = "Sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Initialize WebAccessibility and build validator for guideline "1.2"
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var principle = webAccessibility.Rules.GetPrinciple("1");
            var guideline = principle.GetGuideline("1.2");
            var validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load document and perform validation
            var document = new Aspose.Html.HTMLDocument(inputPath);
            var validationResult = validator.Validate(document);

            // Save formatted report
            string reportPath = "ReportGuideline1_2.txt";
            using (var writer = new System.IO.StreamWriter(reportPath))
            {
                validationResult.SaveTo(writer);
            }

            System.Console.WriteLine("Validation completed. Report saved to " + reportPath);
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}