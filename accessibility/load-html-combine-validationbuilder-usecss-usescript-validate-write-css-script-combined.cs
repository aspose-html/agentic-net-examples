// Load an HTML file, combine ValidationBuilder.UseCSS and UseScript, validate, and write combined output to css_script_combined.txt.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "css_script_combined.txt";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>body{background:#fff;}</style><script>console.log('test');</script></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Create a validator that uses both CSS and Script technologies
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
            {
                builder.UseCSS();
                builder.UseScript();
                builder.AllLevels();
            });

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Write combined validation report to a text file
            string report = validationResult.SaveToString();
            System.IO.File.WriteAllText(outputPath, report);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}