// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.AllLevels and UseCSS, validate, and write to alllevels_webaccess_css.txt.

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(b => b.AllLevels().UseCSS());

            var validationResult = validator.Validate(document);
            string report = validationResult.SaveToString();

            System.IO.File.WriteAllText("alllevels_webaccess_css.txt", report);
            System.Console.WriteLine("Validation completed. Report saved to alllevels_webaccess_css.txt");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}