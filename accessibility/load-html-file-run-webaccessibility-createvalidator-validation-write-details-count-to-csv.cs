// Load an HTML file, run WebAccessibility.CreateValidator validation, and write count of ValidationResult.Details entries to a CSV file issues.csv.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "issues.csv";

            // Ensure the input HTML file exists; create a minimal one if needed
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create the accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Get the count of validation details
            int detailCount = validationResult.Details.Count;

            // Write the count to a CSV file
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine("DetailCount");
                writer.WriteLine(detailCount);
            }

            Console.WriteLine("Validation completed. Detail count written to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}