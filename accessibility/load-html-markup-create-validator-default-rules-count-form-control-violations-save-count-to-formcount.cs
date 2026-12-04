// Load HTML markup, create a validator for default rules, count violations related to form controls, and save the count to formCount.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML markup containing a form control
            string htmlContent = "<!DOCTYPE html><html><body><form><input type='text' name='username'></form></body></html>";

            // Load HTML from string (inline markup) using two‑argument constructor
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create a WebAccessibility instance and a validator with default (all) rules
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Perform validation
            var validationResult = validator.Validate(document);

            int formControlViolationCount = 0;

            if (!validationResult.Success)
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (var technique in ruleResult.Errors)
                        {
                            var error = technique.Error;
                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                var element = (Aspose.Html.HTMLElement)error.Target.Item;
                                var tagName = element.TagName.ToLowerInvariant();
                                if (tagName == "input" || tagName == "select" || tagName == "textarea" || tagName == "button" || tagName == "form")
                                {
                                    formControlViolationCount++;
                                }
                            }
                        }
                    }
                }
            }

            // Save the count to a text file
            string outputPath = "formCount.txt";
            File.WriteAllText(outputPath, formControlViolationCount.ToString());

            Console.WriteLine($"Form control violations counted: {formControlViolationCount}");
            Console.WriteLine($"Result written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}