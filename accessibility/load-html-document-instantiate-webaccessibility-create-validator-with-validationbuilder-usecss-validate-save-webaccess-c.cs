// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.UseCSS, validate, and save to webaccess_css.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Sample</h1></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(b => b.UseCSS().UseHighestLevel());
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                string report = validationResult.SaveToString();
                System.IO.File.WriteAllText("webaccess_css.txt", report);
                Console.WriteLine("Accessibility validation completed. Result saved to webaccess_css.txt");
                if (!validationResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            Console.WriteLine($"{ruleResult.Rule.Code}: {ruleResult.Rule.Description}");
                            foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                            {
                                Console.WriteLine(techResult.Error.ErrorMessage);
                            }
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