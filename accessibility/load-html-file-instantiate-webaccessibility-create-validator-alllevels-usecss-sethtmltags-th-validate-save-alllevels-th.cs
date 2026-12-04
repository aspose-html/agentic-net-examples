// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels, UseCSS, SetHTMLTags("th"), validate, and save to alllevels_th.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "alllevels_th.txt";

            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><table><tr><th>Header</th></tr></table></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(builder =>
                {
                    builder.AllLevels();
                    builder.UseCSS();
                });

                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                using (StreamWriter sw = new StreamWriter(outputPath))
                {
                    validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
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