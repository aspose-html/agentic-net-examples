// Load an HTML file, validate, generate a plain-text list of all technique result messages, and save to all_technique_messages.txt.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            string outputPath = "all_technique_messages.txt";

            // Ensure the input HTML file exists
            if (!File.Exists(inputPath))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(inputPath) ?? ".");
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello</h1></body></html>");
            }

            // Create WebAccessibility and validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(
                Aspose.Html.Accessibility.ValidationBuilder.All
                    .UseHTML()
                    .AllLevels());

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                var sb = new StringBuilder();

                // Collect technique result messages
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        if (techResult?.Error != null)
                        {
                            sb.AppendLine(techResult.Error.ErrorMessage);
                        }
                    }

                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                    {
                        if (techResult?.Error != null)
                        {
                            sb.AppendLine(techResult.Error.ErrorMessage);
                        }
                    }
                }

                // Save the messages to a text file
                File.WriteAllText(outputPath, sb.ToString());
            }

            Console.WriteLine("Technique messages saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}