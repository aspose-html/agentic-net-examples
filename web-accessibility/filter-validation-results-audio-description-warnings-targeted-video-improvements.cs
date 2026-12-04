// Filter validation results to display only audio‑description warnings for targeted video improvements.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing a video element without audio description
            string htmlContent = "<html><body><video src='sample.mp4'></video></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    // Filter only rules related to audio description
                    if (ruleResult.Rule != null && ruleResult.Rule.Code != null && ruleResult.Rule.Code.Contains("audio-description"))
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Warnings)
                        {
                            if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                string tagName = element.TagName;
                                string srcAttribute = element.GetAttribute("src");
                                Console.WriteLine($"Tag: {tagName}, Attribute: {srcAttribute}, Message: {techResult.Error.ErrorMessage}");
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