// Incorporate color contrast verification results into the overall validation summary for comprehensive reporting.

using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p style='color:#777;background:#fff;'>Sample text</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            var validationResult = validator.Validate(document);

            int totalErrors = 0;
            int colorContrastErrors = 0;

            if (!validationResult.Success)
            {
                foreach (var ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (var techniqueResult in ruleResult.Errors)
                        {
                            var error = techniqueResult.Error;
                            totalErrors++;

                            if (error.ErrorMessage != null && error.ErrorMessage.IndexOf("color contrast", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                colorContrastErrors++;
                            }

                            System.Console.WriteLine(error.ErrorMessage);

                            if (error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                var element = (Aspose.Html.HTMLElement)error.Target.Item;
                                System.Console.WriteLine(element.OuterHTML);
                            }
                        }
                    }
                }

                System.Console.WriteLine("Validation completed. Success: False");
                System.Console.WriteLine("Total errors: " + totalErrors);
                System.Console.WriteLine("Color contrast errors: " + colorContrastErrors);
            }
            else
            {
                System.Console.WriteLine("Validation succeeded. No errors found.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}