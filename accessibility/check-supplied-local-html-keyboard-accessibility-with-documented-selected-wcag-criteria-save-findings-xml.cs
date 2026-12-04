// Check supplied local HTML for keyboard accessibility with the documented selected WCAG criteria and save the findings as XML.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><button>Click me</button></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Initialize accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Build XML report
                XmlDocument report = new XmlDocument();
                XmlElement root = report.CreateElement("AccessibilityReport");
                report.AppendChild(root);

                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                            {
                                if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                    string tagName = element.TagName;
                                    string message = techResult.Error.ErrorMessage;

                                    XmlElement errorElem = report.CreateElement("Error");
                                    errorElem.SetAttribute("Tag", tagName);
                                    errorElem.SetAttribute("Message", message);
                                    root.AppendChild(errorElem);
                                }
                            }
                        }
                    }
                }
                else
                {
                    XmlElement successElem = report.CreateElement("Success");
                    successElem.InnerText = "No accessibility issues found.";
                    root.AppendChild(successElem);
                }

                // Save XML report
                string outputPath = "accessibility_report.xml";
                report.Save(outputPath);
                Console.WriteLine($"Accessibility report saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}