// Compare two ValidationResult objects to detect regressions after modifying HTML content in the same project.

using System;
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
            // Sample original HTML content
            string originalHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Welcome</h1></body></html>";
            // Sample modified HTML content (introduce a regression: missing alt attribute on img)
            string modifiedHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Welcome</h1><img src='image.png'></body></html>";

            // Load documents using the two‑argument constructor (content, baseUri)
            Aspose.Html.HTMLDocument originalDoc = new Aspose.Html.HTMLDocument(originalHtml, "about:blank");
            Aspose.Html.HTMLDocument modifiedDoc = new Aspose.Html.HTMLDocument(modifiedHtml, "about:blank");

            // Create a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate both documents
            ValidationResult originalResult = validator.Validate(originalDoc);
            ValidationResult modifiedResult = validator.Validate(modifiedDoc);

            // Collect failing rule codes for each validation
            HashSet<string> originalFailed = GetFailedRuleCodes(originalResult);
            HashSet<string> modifiedFailed = GetFailedRuleCodes(modifiedResult);

            // Detect regressions: rules that fail in modified but not in original
            var regressions = new List<string>();
            foreach (var code in modifiedFailed)
            {
                if (!originalFailed.Contains(code))
                {
                    regressions.Add(code);
                }
            }

            // Output results
            if (regressions.Count == 0)
            {
                Console.WriteLine("No regressions detected.");
            }
            else
            {
                Console.WriteLine("Regressions detected (new failing rules):");
                foreach (var code in regressions)
                {
                    Console.WriteLine("- " + code);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    private static HashSet<string> GetFailedRuleCodes(ValidationResult result)
    {
        var failed = new HashSet<string>();
        if (!result.Success)
        {
            foreach (RuleValidationResult ruleResult in result.Details)
            {
                if (!ruleResult.Success)
                {
                    // Add the rule code
                    failed.Add(ruleResult.Rule.Code);
                    // Optionally, print detailed error messages
                    foreach (ITechniqueResult techResult in ruleResult.Errors)
                    {
                        IError error = techResult.Error;
                        Console.WriteLine($"{ruleResult.Rule.Code}: {error.ErrorMessage}");
                        if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                        {
                            Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                            Console.WriteLine("Element HTML: " + element.OuterHTML);
                        }
                    }
                }
            }
        }
        return failed;
    }
}