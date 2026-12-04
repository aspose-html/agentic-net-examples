// Load an HTML file, combine ValidationBuilder.UseHTML and UseScript, validate, and save combined findings to html_script_combined.txt.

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
                // Prepare input HTML file
                string inputPath = "sample.html";
                if (!File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
                    File.WriteAllText(inputPath, sampleHtml, Encoding.UTF8);
                }

                // Load HTML document
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    // Create validator with combined HTML and Script checks
                    Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
                    {
                        builder.UseHTML();
                        builder.UseScript();
                        builder.AllLevels();
                    });

                    // Perform validation
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    // Save combined findings to a text file
                    string outputPath = "html_script_combined.txt";
                    using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                    {
                        validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                    }

                    // Optional: output result summary to console
                    Console.WriteLine("Validation completed. Success: " + validationResult.Success);
                    Console.WriteLine("Report saved to: " + outputPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}