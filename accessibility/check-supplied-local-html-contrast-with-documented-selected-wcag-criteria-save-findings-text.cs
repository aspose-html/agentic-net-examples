// Check supplied local HTML for contrast with the documented selected WCAG criteria and save the findings as text.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "validation_report.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><p style=\"color:#777777; background-color:#ffffff;\">Sample text</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

                using (var document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    var validationResult = validator.Validate(document);
                    var sb = new System.Text.StringBuilder();

                    if (!validationResult.Success)
                    {
                        foreach (var ruleResult in validationResult.Details)
                        {
                            if (!ruleResult.Success)
                            {
                                foreach (var techResult in ruleResult.Errors)
                                {
                                    if (techResult.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                                    {
                                        var element = (Aspose.Html.HTMLElement)techResult.Error.Target.Item;
                                        string tagName = element.TagName;
                                        string attributeValue = element.GetAttribute("style");
                                        string line = $"Tag: {tagName}, Attribute: {attributeValue}, Message: {techResult.Error.ErrorMessage}";
                                        System.Console.WriteLine(line);
                                        sb.AppendLine(line);
                                    }
                                }
                            }
                        }
                    }

                    System.IO.File.WriteAllText(outputPath, sb.ToString());
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}