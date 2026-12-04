// Load an HTML file, validate, extract technique result messages marked as errors, group them by rule code, and save to errors_by_rule.txt.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "errors_by_rule.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Sample</h1></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>> errorsByRule = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();

                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        string ruleCode = ruleResult.Rule.Code;
                        foreach (Aspose.Html.Accessibility.ITechniqueResult techniqueResult in ruleResult.Errors)
                        {
                            string message = techniqueResult.Error.ErrorMessage;
                            if (!errorsByRule.ContainsKey(ruleCode))
                            {
                                errorsByRule[ruleCode] = new System.Collections.Generic.List<string>();
                            }
                            errorsByRule[ruleCode].Add(message);
                        }
                    }
                }

                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputPath, false))
                {
                    foreach (var kvp in errorsByRule)
                    {
                        writer.WriteLine($"Rule: {kvp.Key}");
                        foreach (string msg in kvp.Value)
                        {
                            writer.WriteLine($"  - {msg}");
                        }
                        writer.WriteLine();
                    }
                }

                System.Console.WriteLine($"Validation errors grouped by rule have been saved to '{outputPath}'.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}