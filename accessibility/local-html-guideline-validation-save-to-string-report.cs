// For supplied local HTML, after validation with guideline validator, call ValidationResult.SaveToString and store to ReportGuidelineString.txt.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string reportPath = "ReportGuidelineString.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                Aspose.Html.Accessibility.Principle principle = webAccessibility.Rules.GetPrinciple("WCAG2AA");
                Aspose.Html.Accessibility.Guideline guideline = principle.GetGuideline("1.1.1");
                Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(guideline, Aspose.Html.Accessibility.ValidationBuilder.All);
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);
                string report = validationResult.SaveToString();
                System.IO.File.WriteAllText(reportPath, report);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}