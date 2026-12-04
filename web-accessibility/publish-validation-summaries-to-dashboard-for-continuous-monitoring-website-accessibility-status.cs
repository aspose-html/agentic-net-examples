// Publish validation summaries to a dashboard for continuous monitoring of website accessibility status.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility and create a validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load the web page to be validated (using a URL as the source)
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument("https://example.com"))
            {
                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // If validation failed, output detailed error information
                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                            {
                                if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                {
                                    Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                    string tagName = element.TagName;
                                    // Attempt to retrieve a relevant attribute (e.g., "alt" or "title") if present
                                    string attributeValue = element.GetAttribute("alt") ?? element.GetAttribute("title") ?? string.Empty;
                                    System.Console.WriteLine($"Tag: {tagName}, Attribute: {attributeValue}, Message: {techResult.Error.ErrorMessage}");
                                }
                                else
                                {
                                    // Non-HTML element errors
                                    System.Console.WriteLine($"Message: {techResult.Error.ErrorMessage}");
                                }
                            }
                        }
                    }
                }
                else
                {
                    System.Console.WriteLine("Accessibility validation succeeded. No issues found.");
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}