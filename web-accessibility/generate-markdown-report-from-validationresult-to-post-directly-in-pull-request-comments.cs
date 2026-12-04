// Generate a markdown report from ValidationResult to post directly in pull‑request comments.

using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            // Load HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Build markdown report
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("# Accessibility Validation Report");
            sb.AppendLine();
            sb.AppendLine($"**Success:** {validationResult.Success}");
            sb.AppendLine();

            if (!validationResult.Success && validationResult.Details != null)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                {
                    sb.AppendLine($"## Rule {detail.Rule.Code}: {detail.Rule.Description}");
                    sb.AppendLine();
                    sb.AppendLine($"**Success:** {detail.Success}");
                    sb.AppendLine();

                    if (detail.Errors != null && detail.Errors.Count > 0)
                    {
                        sb.AppendLine("### Errors");
                        sb.AppendLine();
                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in detail.Errors)
                        {
                            if (technique.Error != null)
                            {
                                sb.AppendLine($"- {technique.Error.ErrorMessage}");
                            }
                        }
                        sb.AppendLine();
                    }

                    if (detail.Warnings != null && detail.Warnings.Count > 0)
                    {
                        sb.AppendLine("### Warnings");
                        sb.AppendLine();
                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in detail.Warnings)
                        {
                            if (technique.Error != null)
                            {
                                sb.AppendLine($"- {technique.Error.ErrorMessage}");
                            }
                        }
                        sb.AppendLine();
                    }
                }
            }

            // Write markdown to file
            string outputPath = "validation_report.md";
            System.IO.File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine($"Markdown report generated at: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred during validation or report generation:");
            Console.WriteLine(ex.Message);
        }
    }
}