// Load an HTML file, instantiate WebAccessibility, create validator with ValidationBuilder.UseCSS and UseScript, validate, and save to webaccess_css_script.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file if it does not exist
            string inputPath = "sample.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>");
            }

            // Initialize WebAccessibility and configure validator for CSS and Script
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.UseCSS();
            builder.UseScript();
            var validator = webAccessibility.CreateValidator(builder);

            // Load HTML document
            using (var document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Perform validation
                var validationResult = validator.Validate(document);

                // Save validation report to file
                using (var writer = new System.IO.StreamWriter("webaccess_css_script.txt"))
                {
                    validationResult.SaveTo(writer);
                }

                // Output simple status
                if (validationResult.Success)
                {
                    Console.WriteLine("Validation succeeded.");
                }
                else
                {
                    Console.WriteLine("Validation failed. See webaccess_css_script.txt for details.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}