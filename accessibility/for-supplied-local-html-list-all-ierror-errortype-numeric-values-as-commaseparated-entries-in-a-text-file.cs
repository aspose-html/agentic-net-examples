// For supplied local HTML, list all IError ErrorType numeric values as comma-separated entries in a Text file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare URLs and output directory
            List<string> urls = new List<string>
            {
                "https://example.com",
                "https://example.org"
            };
            string outputDir = "output";
            Directory.CreateDirectory(outputDir);

            // Create accessibility validator
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate each URL and save results
            int index = 1;
            foreach (string url in urls)
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url))
                {
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                    string outputPath = Path.Combine(outputDir, $"validation_result_{index}.xml");
                    File.WriteAllText(outputPath, validationResult.SaveToString());
                }
                index++;
            }

            // Validate an inline HTML string
            string inlineHtml = "<!DOCTYPE html><html><head><title>Inline Test</title></head><body><p>Hello World</p></body></html>";
            using (Aspose.Html.HTMLDocument inlineDoc = new Aspose.Html.HTMLDocument(inlineHtml, "about:blank"))
            {
                Aspose.Html.Accessibility.AccessibilityValidator inlineValidator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();
                Aspose.Html.Accessibility.Results.ValidationResult inlineResult = inlineValidator.Validate(inlineDoc);
                Console.WriteLine("Inline validation result:");
                Console.WriteLine(inlineResult.SaveToString());

                // Print detailed errors
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in inlineResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        Console.WriteLine($"{ruleResult.Rule.Code} - {ruleResult.Rule.Description}");
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            Aspose.Html.Accessibility.IError error = techResult.Error;
                            Console.WriteLine(error.ErrorMessage);
                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                                Console.WriteLine(element.OuterHTML);
                            }
                        }
                    }
                }
            }

            // Traverse tables in a sample HTML document
            string tableHtml = @"
                <!DOCTYPE html>
                <html>
                <body>
                    <table>
                        <tr><td>Cell 1</td><td>Cell 2</td></tr>
                        <tr><td>Cell 3</td></tr>
                    </table>
                </body>
                </html>";
            using (Aspose.Html.HTMLDocument tableDoc = new Aspose.Html.HTMLDocument(tableHtml, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection tables = tableDoc.GetElementsByTagName("table");
                foreach (var tableNode in tables)
                {
                    if (tableNode is Aspose.Html.HTMLTableElement table)
                    {
                        Aspose.Html.Collections.HTMLCollection rows = table.GetElementsByTagName("tr");
                        foreach (var rowNode in rows)
                        {
                            if (rowNode is Aspose.Html.HTMLTableRowElement row)
                            {
                                Aspose.Html.Collections.HTMLCollection cells = row.Cells;
                                foreach (var cell in cells)
                                {
                                    string cellText = cell.TextContent?.Trim();
                                    Console.WriteLine($"Cell text: {cellText}");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}