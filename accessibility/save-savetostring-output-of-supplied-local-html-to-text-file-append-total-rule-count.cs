// For supplied local HTML, write SaveToString output to a Text file and append the total rule count.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "validation_report.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Instantiate WebAccessibility and create a validator
                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator();

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);
                string report = result.SaveToString();

                int ruleCount = result.Details.Count;
                string finalContent = report + Environment.NewLine + "Total rules: " + ruleCount;

                System.IO.File.WriteAllText(outputPath, finalContent);
            }

            Console.WriteLine("Validation report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}