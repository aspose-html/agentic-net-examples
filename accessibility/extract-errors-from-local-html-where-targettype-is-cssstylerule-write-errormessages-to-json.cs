// For supplied local HTML, extract errors where Target.TargetType is CSSStyleRule and write each ErrorMessage to a JSON file.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string jsonPath = "errors.json";

            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><style>body { color: red; }</style></head><body><p>Hello</p></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            System.Collections.Generic.List<string> errorMessages = new System.Collections.Generic.List<string>();

            foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
            {
                if (!ruleResult.Success)
                {
                    foreach (Aspose.Html.Accessibility.ITechniqueResult techResult in ruleResult.Errors)
                    {
                        if (techResult.Error != null && techResult.Error.Target != null && techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.CSSStyleRule)
                        {
                            if (!string.IsNullOrEmpty(techResult.Error.ErrorMessage))
                            {
                                errorMessages.Add(techResult.Error.ErrorMessage);
                            }
                        }
                    }
                }
            }

            string json = System.Text.Json.JsonSerializer.Serialize(errorMessages, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(jsonPath, json);

            System.Console.WriteLine("Validation completed. Errors written to " + jsonPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}