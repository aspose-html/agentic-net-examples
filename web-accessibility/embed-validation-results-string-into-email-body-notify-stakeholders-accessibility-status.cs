// Embed validation results string into an email body to notify stakeholders of accessibility status.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from inline content
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator with all rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Get validation report as string
            string report = validationResult.SaveToString();

            // Build email body
            string emailBody = $"Subject: Accessibility Validation Report{Environment.NewLine}{Environment.NewLine}" +
                               $"Validation Success: {validationResult.Success}{Environment.NewLine}" +
                               $"Report:{Environment.NewLine}{report}";

            // Output email body (simulating sending email)
            Console.WriteLine(emailBody);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}