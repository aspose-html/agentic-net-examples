// For supplied local HTML, instantiate WebAccessibility, retrieve principle "1" description, and save to Principle1Description.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a minimal HTML file if it does not exist
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create WebAccessibility instance
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Create a validator with the default rule set (All)
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Retrieve principle "1" description
            var principle = webAccessibility.Rules.GetPrinciple("1");
            string description = principle != null ? principle.Description : "Principle not found.";

            // Save the description to a text file
            string outputPath = "Principle1Description.txt";
            File.WriteAllText(outputPath, description);

            Console.WriteLine("Principle description saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}