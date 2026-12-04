// Load an HTML file, run validation, and use StringWriter to get ValidationResult, then write it to a .txt file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "validation_result.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create the accessibility validator
                Aspose.Html.Accessibility.AccessibilityValidator validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Capture validation result as XML string
                using (StringWriter stringWriter = new StringWriter())
                {
                    validationResult.SaveTo(stringWriter, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                    string resultContent = stringWriter.ToString();

                    // Write the result to a text file
                    File.WriteAllText(outputPath, resultContent);
                }
            }

            Console.WriteLine("Validation completed. Result saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}