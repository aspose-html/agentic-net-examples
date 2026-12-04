// Load a local HTML file, instantiate WebAccessibility, obtain validator, validate document, save full results as XML.

using System;
using System.IO;
using System.Text;

namespace AsposeHtmlAccessibilityExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Define input and output paths
                string inputPath = "sample.html";
                string outputPath = "validation_result.xml";

                // Create a minimal HTML file if it does not exist
                if (!File.Exists(inputPath))
                {
                    string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
                    File.WriteAllText(inputPath, minimalHtml, Encoding.UTF8);
                }

                // Load the HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    // Initialize WebAccessibility and create a validator for all rules
                    Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                    // Perform validation
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    // Save the full validation result as XML
                    using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                    {
                        validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                    }

                    Console.WriteLine("Validation completed. Results saved to: " + outputPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}