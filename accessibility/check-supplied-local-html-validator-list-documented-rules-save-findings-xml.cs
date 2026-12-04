// Check supplied local HTML with a validator created from a supplied list of documented rules and save the findings as XML.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input and output paths
                string inputPath = "sample.html";
                string outputPath = "validation_report.xml";

                // Create a minimal HTML file if it does not exist
                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(
                        inputPath,
                        "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>"
                    );
                }

                // Initialize accessibility validator
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Load the HTML document
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // If validation failed, save the report as XML
                if (!validationResult.Success)
                {
                    using (System.IO.StringWriter sw = new System.IO.StringWriter())
                    {
                        validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                        string xmlReport = sw.ToString();
                        System.IO.File.WriteAllText(outputPath, xmlReport);
                        System.Console.WriteLine("Accessibility validation report saved to: " + outputPath);
                    }
                }
                else
                {
                    System.Console.WriteLine("Document passed accessibility validation.");
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}