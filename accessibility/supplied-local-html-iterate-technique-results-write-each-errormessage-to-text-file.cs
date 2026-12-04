// For supplied local HTML, iterate technique results and write each ErrorMessage to a Text file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>");
            }

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write each error message to a text file
            string outputPath = "validation_errors.txt";
            using (var writer = new System.IO.StreamWriter(outputPath, false))
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    foreach (var technique in ruleResult.Errors)
                    {
                        if (technique != null && technique.Error != null)
                        {
                            writer.WriteLine(technique.Error.ErrorMessage);
                        }
                    }
                }
            }

            Console.WriteLine("Accessibility validation errors have been written to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}