// Initialize an HTMLDocument from a file path and validate it using the default validator.

namespace AsposeHtmlValidatorExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    string html = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, html);
                }

                using (var document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    var validator = webAccessibility.CreateValidator();
                    var validationResult = validator.Validate(document);
                    string report = validationResult.SaveToString();

                    System.Console.WriteLine("Validation succeeded: " + validationResult.Success);
                    System.Console.WriteLine("Report:");
                    System.Console.WriteLine(report);
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}