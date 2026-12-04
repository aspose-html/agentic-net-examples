// For supplied local HTML, after validation, retrieve ValidationResult.Success and write the boolean flag to an XML file.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = Path.Combine(Directory.GetCurrentDirectory(), "sample.html");
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, World!</p></body></html>");
            }

            // Load HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Create accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
            bool isSuccess = validationResult.Success;

            // Write result to XML file
            string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "validationResult.xml");
            var xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("ValidationResult");
            root.InnerText = isSuccess.ToString();
            xmlDoc.AppendChild(root);
            xmlDoc.Save(xmlPath);

            Console.WriteLine($"Validation success: {isSuccess}");
            Console.WriteLine($"Result saved to: {xmlPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}