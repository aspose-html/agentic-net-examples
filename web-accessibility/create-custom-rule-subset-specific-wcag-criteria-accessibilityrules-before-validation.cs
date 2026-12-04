// Create a custom rule subset by selecting specific WCAG criteria from AccessibilityRules before validation.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Initialize WebAccessibility
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Select a specific WCAG criterion (e.g., Principle 1, Guideline 1.1, Criterion 1.1.1)
            Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("1");
            Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1");
            Aspose.Html.Accessibility.Criterion criterion = guideline.GetCriterion("1.1.1");

            if (criterion != null)
            {
                Console.WriteLine(string.Format("{0}:{1} - {2}", criterion.Code, criterion.Description, criterion.Level));
                foreach (Aspose.Html.Accessibility.IRule technique in criterion.SufficientTechniques)
                {
                    Console.WriteLine(string.Format("{0}:{1}", technique.Code, technique.Description));
                }
            }

            // Prepare a sample HTML document (inline content)
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><img src='missing.png' alt=''></body></html>";
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a validator (using all rules, then filter to the selected criterion)
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Output errors only for the selected criterion
            if (!validationResult.Success && criterion != null)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (ruleResult.Rule.Code == criterion.Code && !ruleResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                        {
                            Console.WriteLine(techResult.Error.ErrorMessage);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}