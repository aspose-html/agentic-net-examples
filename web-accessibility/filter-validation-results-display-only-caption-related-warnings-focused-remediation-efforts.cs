// Filter validation results to display only caption‑related warnings for focused remediation efforts.

using System;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a table without a caption (to generate warnings)
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <table>
                            <tr><th>Header</th></tr>
                            <tr><td>Data</td></tr>
                        </table>
                    </body>
                </html>";

            // Load HTML from string (use two‑argument constructor)
            using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
            {
                // Create accessibility validator with all rules
                WebAccessibility webAccessibility = new WebAccessibility();
                AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);

                // Perform validation
                ValidationResult validationResult = validator.Validate(document);

                if (!validationResult.Success)
                {
                    foreach (RuleValidationResult ruleResult in validationResult.Details)
                    {
                        // Process only warnings
                        foreach (ITechniqueResult techResult in ruleResult.Warnings)
                        {
                            if (techResult.Error.Target.TargetType == TargetTypes.HTMLElement)
                            {
                                HTMLElement element = (HTMLElement)techResult.Error.Target.Item;
                                string tagName = element.TagName;
                                if (string.Equals(tagName, "CAPTION", StringComparison.OrdinalIgnoreCase))
                                {
                                    Console.WriteLine($"Tag: {tagName}, Message: {techResult.Error.ErrorMessage}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("No accessibility issues detected.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}