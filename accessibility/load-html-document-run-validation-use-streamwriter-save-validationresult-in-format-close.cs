// Load an HTML document, run validation, and use a StreamWriter to save ValidationResult in format, then close it.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "validation_result.xml";

            if (!System.IO.File.Exists(htmlPath))
            {
                System.IO.File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            using (var document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator();

                var validationResult = validator.Validate(document);

                using (var sw = new System.IO.StreamWriter(outputPath))
                {
                    validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }
            }

            Console.WriteLine("Validation completed. Result saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}