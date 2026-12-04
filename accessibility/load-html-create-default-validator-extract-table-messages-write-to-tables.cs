// Load HTML containing tables, create the default validator, extract messages related to table elements, and write them to tables.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"
                <html>
                    <body>
                        <table id='sample'>
                            <tr><td>Cell 1</td><td>Cell 2</td></tr>
                        </table>
                    </body>
                </html>";

            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            var tableMessages = new List<string>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                {
                    Aspose.Html.Accessibility.IError error = technique.Error;
                    if (error.Target is Aspose.Html.HTMLTableElement)
                    {
                        tableMessages.Add($"Error: {error.ErrorMessage}");
                    }
                }

                foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Warnings)
                {
                    Aspose.Html.Accessibility.IError error = technique.Error;
                    if (error.Target is Aspose.Html.HTMLTableElement)
                    {
                        tableMessages.Add($"Warning: {error.ErrorMessage}");
                    }
                }
            }

            string outputPath = "tables.txt";
            File.WriteAllLines(outputPath, tableMessages);
            Console.WriteLine($"Validation messages for tables have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}