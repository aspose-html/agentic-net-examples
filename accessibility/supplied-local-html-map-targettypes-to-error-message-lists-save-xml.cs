// For supplied local HTML, map TargetTypes to lists of ErrorMessage strings and save the map as XML.

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "validation_report.xml";

            // Ensure sample input file exists
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Test</h1></body></html>", Encoding.UTF8);
            }

            string htmlContent = File.ReadAllText(sourcePath, Encoding.GetEncoding("utf-8"));

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Accessibility.WebAccessibility webAcc = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAcc.CreateValidator();
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Map TargetTypes to list of error messages
                Dictionary<Aspose.Html.Accessibility.TargetTypes, List<string>> errorMap = new Dictionary<Aspose.Html.Accessibility.TargetTypes, List<string>>();

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                    {
                        Aspose.Html.Accessibility.IError error = technique.Error;
                        Aspose.Html.Accessibility.Target target = error.Target;
                        Aspose.Html.Accessibility.TargetTypes type = target.TargetType;
                        string message = error.ErrorMessage;

                        if (!errorMap.ContainsKey(type))
                        {
                            errorMap[type] = new List<string>();
                        }
                        errorMap[type].Add(message);
                    }
                }

                // Build XML document
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("ValidationReport");
                xmlDoc.AppendChild(root);

                foreach (KeyValuePair<Aspose.Html.Accessibility.TargetTypes, List<string>> kvp in errorMap)
                {
                    XmlElement typeElement = xmlDoc.CreateElement("TargetType");
                    typeElement.SetAttribute("Name", kvp.Key.ToString());
                    root.AppendChild(typeElement);

                    foreach (string msg in kvp.Value)
                    {
                        XmlElement errorElement = xmlDoc.CreateElement("Error");
                        errorElement.InnerText = msg;
                        typeElement.AppendChild(errorElement);
                    }
                }

                xmlDoc.Save(outputPath);
                Console.WriteLine($"Validation report saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}