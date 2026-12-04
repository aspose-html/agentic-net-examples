// For supplied local HTML, extract errors with Target.TargetType equal to HTMLElement and save them as XML.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output paths
            string documentPath = "sample.html";
            string savePath = "errors.xml";

            // Ensure a sample HTML file exists
            if (!File.Exists(documentPath))
            {
                File.WriteAllText(documentPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(documentPath);

            // Create the accessibility validator (using all rules)
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Prepare XML document for errors
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("Errors");
            xmlDoc.AppendChild(root);

            // Iterate over validation details and collect errors where target type is HTMLElement
            foreach (var ruleResult in validationResult.Details)
            {
                foreach (var techniqueResult in ruleResult.Errors)
                {
                    var error = techniqueResult.Error;
                    if (error.Target != null &&
                        error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                    {
                        XmlElement errorElem = xmlDoc.CreateElement("Error");
                        errorElem.SetAttribute("Message", error.ErrorMessage ?? string.Empty);
                        errorElem.SetAttribute("Target", error.Target.ToString() ?? string.Empty);
                        root.AppendChild(errorElem);
                    }
                }
            }

            // Save the XML report
            xmlDoc.Save(savePath);
            Console.WriteLine($"Accessibility errors saved to '{savePath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}