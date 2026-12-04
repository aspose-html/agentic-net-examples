// Load an HTML file, run validation, export ValidationResult to a StringWriter, save its content to a .txt file.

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
            string sourcePath = "sample.html";
            string outputPath = "validation_report.txt";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
            }

            using (HTMLDocument document = new HTMLDocument(sourcePath))
            {
                WebAccessibility webAcc = new WebAccessibility();
                AccessibilityValidator validator = webAcc.CreateValidator();
                ValidationResult validationResult = validator.Validate(document);

                using (StringWriter sw = new StringWriter())
                {
                    validationResult.SaveTo(sw, ValidationResultSaveFormat.XML);
                    string report = sw.ToString();
                    File.WriteAllText(outputPath, report);
                }
            }

            Console.WriteLine("Validation report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}