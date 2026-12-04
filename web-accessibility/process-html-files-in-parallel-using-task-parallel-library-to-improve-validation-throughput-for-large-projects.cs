// Process HTML files in parallel using Task Parallel Library to improve validation throughput for large projects.

using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "ValidationResults";
            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            // Create a sample HTML file if none exist
            if (Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>");
            }

            string[] htmlFiles = Directory.GetFiles(inputFolder, "*.html");

            // Initialize the accessibility validator
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            Parallel.ForEach(htmlFiles, htmlPath =>
            {
                using (var document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    ValidationResult result = validator.Validate(document);
                    string resultPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".txt");
                    var sb = new StringBuilder();
                    sb.AppendLine("File: " + htmlPath);
                    sb.AppendLine("Success: " + result.Success);
                    int ruleIndex = 0;
                    foreach (var ruleResult in result.Details)
                    {
                        sb.AppendLine($"Rule {ruleIndex++}: {ruleResult.Rule.Code} - {ruleResult.Rule.Description} - Success: {ruleResult.Success}");
                        foreach (var technique in ruleResult.Errors)
                        {
                            sb.AppendLine("  Error: " + technique.Error.ErrorMessage);
                        }
                    }
                    File.WriteAllText(resultPath, sb.ToString());
                }
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}