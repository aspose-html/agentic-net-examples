// Check image-button text alternatives in supplied local HTML with the documented WCAG validator and save the findings as text.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path (local)
            string htmlPath = "sample.html";
            // Output text report path
            string reportPath = "validation_report.txt";

            // Ensure sample HTML exists
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head><title>Test</title></head>
<body>
    <form>
        <input type=""image"" src=""button.png"">
    </form>
</body>
</html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create the accessibility validator (using all rules)
            Aspose.Html.Accessibility.WebAccessibility webAcc = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAcc.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

            // Save validation report as plain text
            string reportText = result.SaveToString();
            File.WriteAllText(reportPath, reportText);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}