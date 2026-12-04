// Use the validator in a console application to process a list of HTML file paths via command‑line arguments.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            var inputFiles = new System.Collections.Generic.List<string>();
            if (args != null && args.Length > 0)
            {
                foreach (var arg in args)
                {
                    if (System.IO.File.Exists(arg))
                    {
                        inputFiles.Add(arg);
                    }
                }
            }

            if (inputFiles.Count == 0)
            {
                string samplePath = "sample.html";
                if (!System.IO.File.Exists(samplePath))
                {
                    System.IO.File.WriteAllText(samplePath,
                        "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
                }
                inputFiles.Add(samplePath);
            }

            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            foreach (var filePath in inputFiles)
            {
                var document = new Aspose.Html.HTMLDocument(filePath);
                var result = validator.Validate(document);
                System.Console.WriteLine($"Validation result for '{filePath}': Success = {result.Success}");

                foreach (var ruleResult in result.Details)
                {
                    System.Console.WriteLine($" Rule: {ruleResult.Rule.Code} - {ruleResult.Rule.Description} Success: {ruleResult.Success}");
                    foreach (var technique in ruleResult.Errors)
                    {
                        System.Console.WriteLine($"  Error: {technique.Error.ErrorMessage}");
                    }
                    foreach (var technique in ruleResult.Warnings)
                    {
                        System.Console.WriteLine($"  Warning: {technique.Error.ErrorMessage}");
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}