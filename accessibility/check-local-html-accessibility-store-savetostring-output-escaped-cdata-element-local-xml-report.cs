// Check supplied local HTML for accessibility and store SaveToString output in a safely escaped CDATA element of a local XML report.

using System;
using System.IO;
using System.Xml;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output XML report paths
            string sourcePath = "sample.html";
            string outputPath = "report.xml";

            // Ensure a minimal HTML file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document from the file path
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath))
            {
                // Create an accessibility validator with the default rule set
                var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

                // Get the validation report as a string
                string reportText = result.SaveToString();

                // Build XML report with CDATA section
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("AccessibilityReport");
                xmlDoc.AppendChild(root);

                XmlCDataSection cdata = xmlDoc.CreateCDataSection(reportText);
                root.AppendChild(cdata);

                // Save the XML report to file
                xmlDoc.Save(outputPath);
            }

            Console.WriteLine("Accessibility validation completed. Report saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}