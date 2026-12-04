// For supplied local HTML, use Rule objects to obtain principle and guideline references and export them to an XML file.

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
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Retrieve a principle (using a known code; adjust as needed)
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("Principle1");
            if (principle == null)
                throw new Exception("Principle not found.");

            // Retrieve a guideline from the principle (using a known code; adjust as needed)
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("Guideline1");
            if (guideline == null)
                throw new Exception("Guideline not found.");

            // Create validator for the guideline with all validation levels
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build XML report
            var xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("AccessibilityReport");
            xmlDoc.AppendChild(root);

            XmlElement principleElem = xmlDoc.CreateElement("Principle");
            principleElem.SetAttribute("Code", principle.Code ?? string.Empty);
            principleElem.SetAttribute("Description", principle.Description ?? string.Empty);
            root.AppendChild(principleElem);

            XmlElement guidelineElem = xmlDoc.CreateElement("Guideline");
            guidelineElem.SetAttribute("Code", guideline.Code ?? string.Empty);
            guidelineElem.SetAttribute("Description", guideline.Description ?? string.Empty);
            principleElem.AppendChild(guidelineElem);

            XmlElement resultElem = xmlDoc.CreateElement("Result");
            resultElem.SetAttribute("Success", validationResult.Success.ToString());
            root.AppendChild(resultElem);

            // Save XML report
            string xmlPath = "accessibility_report.xml";
            xmlDoc.Save(xmlPath);

            Console.WriteLine("Accessibility validation completed. Report saved to: " + Path.GetFullPath(xmlPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}