// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.UseLowestLevel, validate, and write to lowest_builder.txt.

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

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(b => b.UseLowestLevel());
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
            string resultContent = validationResult.SaveToString();
            System.IO.File.WriteAllText("lowest_builder.txt", resultContent);
            Console.WriteLine("Validation completed. Result saved to lowest_builder.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}