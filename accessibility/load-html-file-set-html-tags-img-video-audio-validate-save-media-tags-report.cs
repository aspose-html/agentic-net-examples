// Load an HTML file, set ValidationBuilder.SetHTMLTags("img","video","audio"), validate, and save tag-specific report to media_tags.txt.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string htmlPath = "sample.html";
            string outputPath = "media_tags.txt";

            // Ensure a minimal HTML file exists
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath,
@"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <img src='image.png' alt='sample image' />
    <video src='video.mp4'></video>
    <audio src='audio.mp3'></audio>
</body>
</html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Initialize WebAccessibility
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();

            // Obtain a guideline (example codes; adjust as needed)
            var guideline = webAccessibility.Rules
                .GetPrinciple("WCAG2AA")
                .GetGuideline("1.1.1");

            // Configure the validation builder to focus on specific tags
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder.SetHTMLTags("img", "video", "audio");

            // Create the validator
            var validator = webAccessibility.CreateValidator(guideline, builder);

            // Perform validation
            Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

            // Save the validation report to a text file
            using (var writer = new StreamWriter(outputPath))
            {
                validationResult.SaveTo(writer);
            }

            Console.WriteLine($"Validation completed. Report saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}