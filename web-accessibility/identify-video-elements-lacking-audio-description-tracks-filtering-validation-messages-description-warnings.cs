// Identify video elements lacking audio description tracks by filtering validation messages for description warnings.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with a video element lacking audio description tracks
            string htmlContent = "<html><body><video src='movie.mp4'></video></body></html>";
            string baseUri = "about:blank";

            // Load the HTML document from the inline content
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri))
            {
                // Create a WebAccessibility instance and a validator for all rules
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                // Perform validation
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                // Process validation messages looking for description warnings
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    // Check both errors and warnings
                    IEnumerable<Aspose.Html.Accessibility.ITechniqueResult> techniqueResults = (IEnumerable<Aspose.Html.Accessibility.ITechniqueResult>)ruleResult.Errors;
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in techniqueResults)
                    {
                        ProcessTechniqueResult(techResult);
                    }

                    techniqueResults = (IEnumerable<Aspose.Html.Accessibility.ITechniqueResult>)ruleResult.Warnings;
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in techniqueResults)
                    {
                        ProcessTechniqueResult(techResult);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void ProcessTechniqueResult(Aspose.Html.Accessibility.ITechniqueResult techResult)
    {
        if (techResult == null || techResult.Error == null)
            return;

        // Filter messages that mention audio description
        if (techResult.Error.ErrorMessage != null &&
            techResult.Error.ErrorMessage.IndexOf("description", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            if (techResult.Error.Target != null &&
                techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
            {
                Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                string tagName = element.TagName;
                // Attempt to get a relevant attribute (e.g., src or src attribute for video)
                string attributeValue = element.GetAttribute("src") ?? string.Empty;
                System.Console.WriteLine($"Tag: {tagName}, Attribute: {attributeValue}, Message: {techResult.Error.ErrorMessage}");
            }
        }
    }
}