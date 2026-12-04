// Load an HTML file, validate with WebAccessibility.CreateValidator, and write Success flag and Details count to a status.txt file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);

            string outputPath = "status.txt";
            using (var writer = new System.IO.StreamWriter(outputPath, false))
            {
                writer.WriteLine($"Success: {validationResult.Success}");
                writer.WriteLine($"Details count: {validationResult.Details.Count}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}