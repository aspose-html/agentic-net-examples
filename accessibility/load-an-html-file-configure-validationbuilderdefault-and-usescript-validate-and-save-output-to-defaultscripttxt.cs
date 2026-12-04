// Load an HTML file, configure ValidationBuilder.Default and UseScript, validate, and save output to default_script.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string outputPath = "default_script.txt";

            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><script>console.log('test');</script></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(sourcePath);

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(
                Aspose.Html.Accessibility.ValidationBuilder.Default
                    .UseScript()
                    .AllLevels()
            );

            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            using (var writer = new StreamWriter(outputPath))
            {
                validationResult.SaveTo(writer);
            }

            Console.WriteLine("Validation completed. Report saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}