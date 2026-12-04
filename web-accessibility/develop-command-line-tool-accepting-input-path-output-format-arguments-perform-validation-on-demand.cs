// Develop a command‑line tool accepting input path and output format arguments to perform validation on demand.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = args.Length > 0 ? args[0] : "sample.html";
            string outputFormat = args.Length > 1 ? args[1].ToLowerInvariant() : "text";

            if (!File.Exists(inputPath))
            {
                string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                File.WriteAllText(inputPath, sampleContent);
            }

            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            if (outputFormat == "xml")
            {
                using (StringWriter sw = new StringWriter())
                {
                    validationResult.SaveTo(sw);
                    Console.WriteLine(sw.ToString());
                }
            }
            else
            {
                string resultText = validationResult.SaveToString();
                Console.WriteLine(resultText);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}