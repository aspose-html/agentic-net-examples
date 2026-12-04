// Generate a summary report that aggregates total errors across all processed HTML documents in a batch.

using System;
using System.IO;

namespace AsposeHtmlBatchErrorReport
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputDir = "HTMLBatch";
                if (!Directory.Exists(inputDir))
                {
                    Directory.CreateDirectory(inputDir);
                    string sample1 = Path.Combine(inputDir, "sample1.html");
                    File.WriteAllText(sample1, "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='missing.png'></body></html>");
                    string sample2 = Path.Combine(inputDir, "sample2.html");
                    File.WriteAllText(sample2, "<!DOCTYPE html><html><head><title>Test2</title></head><body><a href='javascript:alert(1)'>Link</a></body></html>");
                }

                int totalErrorCount = 0;
                foreach (string htmlPath in Directory.GetFiles(inputDir, "*.html"))
                {
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                    {
                        var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                        Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                        Aspose.Html.Accessibility.Results.ValidationResult result = validator.Validate(document);

                        int fileErrorCount = 0;
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in result.Details)
                        {
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                            {
                                if (techniqueResult != null && techniqueResult.Error != null)
                                {
                                    fileErrorCount++;
                                }
                            }
                        }

                        totalErrorCount += fileErrorCount;
                        Console.WriteLine($"{htmlPath} : {fileErrorCount} errors");
                    }
                }

                Console.WriteLine($"Total errors across all documents: {totalErrorCount}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}