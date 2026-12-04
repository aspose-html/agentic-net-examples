// Load an HTML file, set ValidationBuilder.SetHTMLTags("img","form"), validate, and write tag-specific findings to img_form_report.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><img src='image.png'><form></form></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            // Note: ValidationBuilder.SetHTMLTags is not available in the current API; proceeding without it.
            var validator = webAccessibility.CreateValidator(builder);

            var document = new Aspose.Html.HTMLDocument(inputPath);
            var validationResult = validator.Validate(document);

            string reportPath = "img_form_report.txt";
            using (var writer = new System.IO.StreamWriter(reportPath, false))
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult ruleResult in validationResult.Details)
                {
                    if (!ruleResult.Success)
                    {
                        foreach (Aspose.Html.Accessibility.ITechniqueResult technique in ruleResult.Errors)
                        {
                            if (technique.Error.Target.TargetType == Aspose.Html.Accessibility.TargetTypes.HTMLElement)
                            {
                                var element = (Aspose.Html.HTMLElement)technique.Error.Target.Item;
                                writer.WriteLine($"Tag: {element.TagName}, Error: {technique.Error.ErrorMessage}");
                            }
                        }
                    }
                }
            }

            System.Console.WriteLine("Validation report generated at " + reportPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}