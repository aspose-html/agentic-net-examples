// For supplied local HTML, extract errors where Target.TargetType is CSSStyleSheet and write each ErrorMessage to a Text file.

using System;
using System.IO;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML file and output text file paths
            string inputHtmlPath = "sample.html";
            string outputTextPath = "errors.txt";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputHtmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>body { color: red; }</style></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputHtmlPath, sampleHtml);
            }

            // Initialize accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the HTML document from the file path
            var document = new Aspose.Html.HTMLDocument(inputHtmlPath);

            // Perform validation
            ValidationResult validationResult = validator.Validate(document);

            // Write CSS stylesheet related error messages to the output file
            using (var writer = new System.IO.StreamWriter(outputTextPath, false))
            {
                foreach (RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (ITechniqueResult techResult in ruleResult.Errors)
                        {
                            if (techResult.Error != null &&
                                techResult.Error.Target != null &&
                                techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.CSSStyleSheet)
                            {
                                writer.WriteLine(techResult.Error.ErrorMessage);
                            }
                        }
                    }
                }
            }

            System.Console.WriteLine("Accessibility validation completed. Errors written to: " + outputTextPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}