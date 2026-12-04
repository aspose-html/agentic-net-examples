// For supplied local HTML, generate a summary XML file containing pass status and rule counts after validation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML file path and output XML summary path
            string inputPath = "sample.html";
            string outputPath = "validation_summary.xml";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>");
            }

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create the accessibility validator with all rules
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Build XML summary
                System.Xml.XmlDocument xmlDoc = new System.Xml.XmlDocument();
                System.Xml.XmlElement root = xmlDoc.CreateElement("ValidationSummary");
                xmlDoc.AppendChild(root);

                // Pass status
                System.Xml.XmlElement passElem = xmlDoc.CreateElement("Pass");
                passElem.InnerText = validationResult.Success ? "True" : "False";
                root.AppendChild(passElem);

                // Count rules
                int totalRules = validationResult.Details.Count;
                int passedRules = 0;
                int failedRules = 0;
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (ruleResult.Success)
                        passedRules++;
                    else
                        failedRules++;
                }

                System.Xml.XmlElement totalElem = xmlDoc.CreateElement("TotalRules");
                totalElem.InnerText = totalRules.ToString();
                root.AppendChild(totalElem);

                System.Xml.XmlElement passedElem = xmlDoc.CreateElement("PassedRules");
                passedElem.InnerText = passedRules.ToString();
                root.AppendChild(passedElem);

                System.Xml.XmlElement failedElem = xmlDoc.CreateElement("FailedRules");
                failedElem.InnerText = failedRules.ToString();
                root.AppendChild(failedElem);

                // Save the XML summary
                xmlDoc.Save(outputPath);
                System.Console.WriteLine("Validation summary saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}