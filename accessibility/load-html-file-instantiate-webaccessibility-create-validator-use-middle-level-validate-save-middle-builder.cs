// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.UseMiddleLevel, validate, and save to middle_builder.txt.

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
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(b => b.UseMiddleLevel());

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var validationResult = validator.Validate(document);

            string outputPath = "middle_builder.txt";
            System.IO.File.WriteAllText(outputPath, validationResult.SaveToString());

            System.Console.WriteLine("Validation completed. Result saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}