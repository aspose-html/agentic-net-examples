// Save validation results to an XML file for compatibility with legacy systems and workflows.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from inline content
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator with default rules
                var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

                // Perform validation
                var validationResult = validator.Validate(document);

                // Save validation result as XML
                string outputPath = "validation_result.xml";
                using (var writer = new System.IO.StreamWriter(outputPath))
                {
                    validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }

                Console.WriteLine($"Validation results saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}