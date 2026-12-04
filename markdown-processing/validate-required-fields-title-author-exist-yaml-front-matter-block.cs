// Validate that required fields like title and author exist in the YAML front‑matter block.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare a sample HTML file with YAML front‑matter
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleContent = "---\ntitle: Sample Title\nauthor: John Doe\n---\n<html><body><h1>Hello World</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleContent);
            }

            // Load the document using Aspose.Html
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Read raw file content to inspect YAML front‑matter
            string fileContent = System.IO.File.ReadAllText(inputPath);
            bool hasTitle = false;
            bool hasAuthor = false;

            if (fileContent.StartsWith("---"))
            {
                int endIndex = fileContent.IndexOf("---", 3);
                if (endIndex != -1)
                {
                    string yamlBlock = fileContent.Substring(3, endIndex - 3);
                    string[] lines = yamlBlock.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string line in lines)
                    {
                        string trimmed = line.Trim();
                        if (trimmed.StartsWith("title:"))
                            hasTitle = true;
                        if (trimmed.StartsWith("author:"))
                            hasAuthor = true;
                    }
                }
            }

            if (hasTitle && hasAuthor)
            {
                Console.WriteLine("YAML front‑matter contains required fields (title and author).");
            }
            else
            {
                Console.WriteLine("Missing required fields in YAML front‑matter:");
                if (!hasTitle) Console.WriteLine("- title");
                if (!hasAuthor) Console.WriteLine("- author");
            }

            // Optional: run accessibility validation on the loaded document
            Aspose.Html.Accessibility.WebAccessibility webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            Aspose.Html.Accessibility.AccessibilityValidator validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            if (!validationResult.Success)
            {
                foreach (Aspose.Html.Accessibility.Results.RuleValidationResult detail in validationResult.Details)
                {
                    if (!detail.Success)
                    {
                        Console.WriteLine($"{detail.Rule.Code}: {detail.Rule.Description}");
                        foreach (Aspose.Html.Accessibility.ITechniqueResult tech in detail.Errors)
                        {
                            Console.WriteLine($"  Error: {tech.Error.ErrorMessage}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}