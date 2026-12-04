// Load an HTML file, instantiate WebAccessibility, call CreateValidator with ValidationBuilder.UseCSS, validate, and save to css_builder_report.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            var validator = webAccessibility.CreateValidator(b =>
            {
                b.UseCSS();
                b.AllLevels();
            });

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            string report = validationResult.SaveToString();

            string outputPath = "css_builder_report.txt";
            File.WriteAllText(outputPath, report);

            Console.WriteLine("Accessibility validation completed. Report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}