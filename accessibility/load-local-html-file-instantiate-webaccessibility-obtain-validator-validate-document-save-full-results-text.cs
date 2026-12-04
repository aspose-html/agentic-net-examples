// Load a local HTML file, instantiate WebAccessibility, obtain validator, validate document, save full results as text.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleContent);
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator();

                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    string outputPath = "validation_result.txt";
                    System.IO.File.WriteAllText(outputPath, validationResult.SaveToString());

                    System.Console.WriteLine("Validation completed. Results saved to " + outputPath);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.Error.WriteLine("Error: " + ex.Message);
            }
        }
    }
}