// Process a batch of HTML files in a folder, validating each file sequentially and aggregating results.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "ValidationReport";
            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create a simple sample HTML file if none exist
            if (System.IO.Directory.GetFiles(inputFolder, "*.html").Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                File.WriteAllText(samplePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            int totalFiles = 0;
            int passedFiles = 0;
            int failedFiles = 0;
            StringBuilder reportBuilder = new StringBuilder();

            foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
            {
                totalFiles++;
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Create validator using the instance factory method
                    var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    if (validationResult.Success)
                    {
                        passedFiles++;
                        reportBuilder.AppendLine($"[PASS] {System.IO.Path.GetFileName(htmlPath)}");
                    }
                    else
                    {
                        failedFiles++;
                        reportBuilder.AppendLine($"[FAIL] {System.IO.Path.GetFileName(htmlPath)}");
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                reportBuilder.AppendLine($"  Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                                {
                                    reportBuilder.AppendLine($"    Error: {technique.Error.ErrorMessage}");
                                }
                            }
                        }
                    }
                }
            }

            reportBuilder.AppendLine();
            reportBuilder.AppendLine($"Total files processed: {totalFiles}");
            reportBuilder.AppendLine($"Passed: {passedFiles}");
            reportBuilder.AppendLine($"Failed: {failedFiles}");

            string reportPath = System.IO.Path.Combine(outputFolder, "ValidationReport.txt");
            File.WriteAllText(reportPath, reportBuilder.ToString());

            Console.WriteLine($"Validation completed. Report saved to: {reportPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}