// Load HTML from a file, retrieve the Rules collection, count the total number of IRule objects, and write the count to ruleCount.txt.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>");
            }

            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
                var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);
                Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

                int ruleCount = 0;
                foreach (var detail in validationResult.Details)
                {
                    if (detail.Rule != null)
                    {
                        ruleCount++;
                    }
                }

                string outputPath = "ruleCount.txt";
                System.IO.File.WriteAllText(outputPath, ruleCount.ToString());

                System.Console.WriteLine($"Total rules: {ruleCount}");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}