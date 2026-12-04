// Load an HTML file, instantiate WebAccessibility, use CreateValidator with ValidationBuilder.Default, validate, and write findings to default_builder.txt.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.Default);
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                string report = validationResult.SaveToString();
                System.IO.File.WriteAllText("default_builder.txt", report);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}