// Load an HTML file, perform WebAccessibility.CreateValidator validation, enumerate ValidationResult.Details, count issues, and write count to a summary.txt file.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello World</p></body></html>");
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                    Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    int issueCount = 0;
                    if (!validationResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                        {
                            if (!detail.Success)
                            {
                                issueCount++;
                            }
                        }
                    }

                    string outputPath = "summary.txt";
                    System.IO.File.WriteAllText(outputPath, issueCount.ToString());
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}