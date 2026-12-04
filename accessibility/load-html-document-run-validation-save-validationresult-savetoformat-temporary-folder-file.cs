// Load an HTML document, run validation, and save ValidationResult with SaveTo format to a temporary folder file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Accessibility.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare a minimal HTML file in the temporary folder
            string tempFolder = Path.GetTempPath();
            string htmlPath = Path.Combine(tempFolder, "sample.html");
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            using (HTMLDocument document = new HTMLDocument(htmlPath))
            {
                // Create the accessibility validator
                WebAccessibility webAccessibility = new WebAccessibility();
                var validator = webAccessibility.CreateValidator();

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Save the validation result as XML to a temporary file
                string resultPath = Path.Combine(tempFolder, "validationResult.xml");
                using (StreamWriter writer = new StreamWriter(resultPath))
                {
                    validationResult.SaveTo(writer, ValidationResultSaveFormat.XML);
                }

                Console.WriteLine("Validation completed. Result saved to:");
                Console.WriteLine(resultPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}