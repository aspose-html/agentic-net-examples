// Use the validator within a unit test to assert that no multimedia accessibility issues exist in sample HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with multimedia elements
            string htmlContent = @"
                <!DOCTYPE html>
                <html>
                <head><title>Sample</title></head>
                <body>
                    <h1>Accessibility Test</h1>
                    <img src='image.png' alt='Sample image'>
                    <video controls>
                        <source src='video.mp4' type='video/mp4'>
                        Your browser does not support the video tag.
                    </video>
                </body>
                </html>";

            // Create WebAccessibility instance
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Create a validator that checks all accessibility rules
            var validator = webAccessibility.CreateValidator(Aspose.Html.Accessibility.ValidationBuilder.All);

            // Load HTML document from inline content
            using (var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                // Perform validation
                var validationResult = validator.Validate(document);

                // Assert that there are no accessibility issues
                if (!validationResult.Success)
                {
                    // Output detailed errors
                    foreach (var ruleResult in validationResult.Details)
                    {
                        if (!ruleResult.Success)
                        {
                            foreach (var techniqueResult in ruleResult.Errors)
                            {
                                Console.WriteLine(techniqueResult.Error.ErrorMessage);
                            }
                        }
                    }

                    throw new Exception("Accessibility validation failed: multimedia issues detected.");
                }
                else
                {
                    Console.WriteLine("No multimedia accessibility issues found.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}