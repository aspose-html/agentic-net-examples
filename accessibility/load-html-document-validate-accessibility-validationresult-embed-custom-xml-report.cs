// Load an HTML document, validate accessibility, obtain the ValidationResult string, and embed it in a custom .xml report.

using System;
using System.Xml;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";

            // Load HTML document from string (inline content)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator with all rules
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                // Get validation result as string
                string resultString = validationResult.SaveToString();

                // Build custom XML report
                XmlDocument xmlReport = new XmlDocument();
                XmlElement root = xmlReport.CreateElement("AccessibilityReport");
                root.InnerText = resultString;
                xmlReport.AppendChild(root);

                // Save XML report to file
                string xmlPath = "accessibility_report.xml";
                xmlReport.Save(xmlPath);

                Console.WriteLine($"Accessibility report saved to {xmlPath}");
                Console.WriteLine("Validation Result:");
                Console.WriteLine(resultString);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}