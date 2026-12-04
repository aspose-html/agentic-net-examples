// For supplied local HTML, iterate ValidationResult.Details, filter for errors only and save the filtered list as a text file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleContent);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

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
                            if (!techResult.Success)
                            {
                                string message = techResult.Error.ErrorMessage;
                                errorMessages.Add(message);
                            }
                        }
                    }
                }

                string outputPath = "validation_errors.txt";
                System.IO.File.WriteAllLines(outputPath, errorMessages);

                System.Console.WriteLine("Validation completed. Errors saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}