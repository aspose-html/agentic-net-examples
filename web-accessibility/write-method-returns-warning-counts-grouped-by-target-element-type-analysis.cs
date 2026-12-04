// Write a method that returns warning counts grouped by each target element type for analysis.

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
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src='missing.png'><a href=''></a></body></html>";
            Dictionary<string, int> warningCounts = GetWarningCounts(html);
            foreach (KeyValuePair<string, int> kvp in warningCounts)
            {
                Console.WriteLine($"Tag: {kvp.Key}, Warnings: {kvp.Value}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static Dictionary<string, int> GetWarningCounts(string htmlContent)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        WebAccessibility webAccessibility = new WebAccessibility();
        AccessibilityValidator validator = webAccessibility.CreateValidator(ValidationBuilder.All);
        using (HTMLDocument document = new HTMLDocument(htmlContent, "about:blank"))
        {
            ValidationResult validationResult = validator.Validate(document);
            foreach (RuleValidationResult ruleResult in validationResult.Details)
            {
                foreach (ITechniqueResult technique in ruleResult.Warnings)
                {
                    if (technique.Error.Target.TargetType == TargetTypes.HTMLElement)
                    {
                        HTMLElement element = (HTMLElement)technique.Error.Target.Item;
                        string tagName = element.TagName;
                        if (result.ContainsKey(tagName))
                            result[tagName]++;
                        else
                            result[tagName] = 1;
                    }
                }
            }
        }
        return result;
    }
}