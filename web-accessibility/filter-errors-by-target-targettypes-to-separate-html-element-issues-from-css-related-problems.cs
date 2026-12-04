// Filter errors by Target.TargetTypes to separate HTML element issues from CSS related problems.

using System;

namespace AsposeHtmlAccessibilityExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                // Sample HTML content
                string htmlContent = "<!DOCTYPE html><html><head><style>div { color: red; }</style></head><body><div id='test'></div></body></html>";

                // Create WebAccessibility and validator
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Load HTML document from inline content
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
                {
                    // Perform validation
                    Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                    if (!validationResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                                {
                                    // Filter by target type
                                    if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                    {
                                        Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                        string tagName = element.TagName;
                                        string id = element.GetAttribute("id");
                                        Console.WriteLine($"HTML Element Issue - Tag: {tagName}, Id: {id}, Message: {techResult.Error.ErrorMessage}");
                                    }
                                    else
                                    {
                                        // CSS related issue
                                        Console.WriteLine($"CSS Issue - TargetType: {techResult.Error.Target.TargetType}, Message: {techResult.Error.ErrorMessage}");
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Document passed all accessibility checks.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}