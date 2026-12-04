// Load an HTML file, instantiate WebAccessibility, use CreateValidator with ValidationBuilder.SetHTMLTags("img"), validate, and save to img_tag_report.txt.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Saving;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><img src='image.png'></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Set up accessibility validator for img tags
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.ValidationBuilder builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.SetHTMLTags("img");
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save validation report
            string reportPath = "img_tag_report.txt";
            using (StreamWriter writer = new StreamWriter(reportPath))
            {
                validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
            }

            Console.WriteLine("Validation completed. Report saved to: " + reportPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}