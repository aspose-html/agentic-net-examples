// Re‑run validation after HTML modifications to confirm that previously reported issues are resolved.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML with an issue (missing alt attribute on img)
            string htmlContent = "<html><head><title>Test</title></head><body><img src='image.png'></body></html>";

            // Load HTML from string using two-argument constructor (content, baseUri)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Simple modification: ensure img elements have an alt attribute
            Aspose.Html.Collections.HTMLCollection imgCollection = document.GetElementsByTagName("img");
            if (imgCollection.Length > 0)
            {
                Aspose.Html.HTMLElement imgElement = (Aspose.Html.HTMLElement)imgCollection[0];
                // Set alt attribute (overwrites if already present)
                imgElement.SetAttribute("alt", "Sample image");
            }

            // Create WebAccessibility and validator for all rules
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Validate the modified document
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Output validation results
            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
            {
                if (!detail.Success)
                {
                    System.Console.WriteLine(detail.Rule.Code + ": " + detail.Rule.Description);
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in detail.Errors)
                    {
                        Aspose.Html.Accessibility.IError error = techResult.Error;
                        System.Console.WriteLine("  Error: " + error.ErrorMessage);
                        if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                        {
                            Aspose.Html.HTMLElement element = (Aspose.Html.HTMLElement)error.Target.Item;
                            System.Console.WriteLine("  Element: " + element.OuterHTML);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}