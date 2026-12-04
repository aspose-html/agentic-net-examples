// Write validation results to an XML file by calling ValidationResult.SaveTo with Xml format.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Welcome</h1></body></html>";
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();
                var validationResult = validator.Validate(document);

                string outputFile = "validation_result.xml";
                using (var writer = new System.IO.StreamWriter(outputFile))
                {
                    validationResult.SaveTo(writer, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
                }

                System.Console.WriteLine($"Validation results saved to '{outputFile}'.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}