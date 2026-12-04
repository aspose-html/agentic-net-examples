// Load an HTML document, validate, extract the ValidationResult.Details collection size, and write the count to details_count.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator();

            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                int detailsCount = validationResult.Details.Count;

                string outputFile = "details_count.txt";
                using (var writer = new System.IO.StreamWriter(outputFile, false))
                {
                    writer.WriteLine(detailsCount);
                }

                System.Console.WriteLine($"Validation details count written to '{outputFile}'.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}