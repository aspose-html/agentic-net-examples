// Load an HTML document, run validation, obtain ValidationResult string via SaveToString, and write it to a .txt file.

using System;

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string htmlFilePath = "sample.html";
            string outputPath = "validation_result.txt";

            if (!System.IO.File.Exists(htmlFilePath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(htmlFilePath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlFilePath))
            {
                Aspose.Html.Accessibility.AccessibilityValidator validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                string resultString = validationResult.SaveToString();
                System.IO.File.WriteAllText(outputPath, resultString);
                System.Console.WriteLine("Validation result saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}