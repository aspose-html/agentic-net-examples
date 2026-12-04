// For supplied local HTML, create an XML file containing SaveToString output and a total warning count element.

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
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create accessibility validator
                var validator = new Aspose.Html.Accessibility.WebAccessibility()
                    .CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Get the validation report as string
                string reportText = validationResult.SaveToString();

                // Calculate total warning count
                int totalWarnings = 0;
                foreach (var rule in validationResult.Details)
                {
                    totalWarnings += rule.Warnings.Count;
                }

                // Build XML report
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("Report");
                xmlDoc.AppendChild(root);

                XmlElement summaryElem = xmlDoc.CreateElement("Summary");
                summaryElem.InnerText = reportText;
                root.AppendChild(summaryElem);

                XmlElement warningsElem = xmlDoc.CreateElement("TotalWarnings");
                warningsElem.InnerText = totalWarnings.ToString();
                root.AppendChild(warningsElem);

                // Save XML report to file
                string xmlOutputPath = "validation_report.xml";
                xmlDoc.Save(xmlOutputPath);

                Console.WriteLine($"Validation completed. Report saved to '{xmlOutputPath}'.");
                Console.WriteLine($"Total warnings: {totalWarnings}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}