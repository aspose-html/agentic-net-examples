// Load an HTML document, instantiate WebAccessibility, create validator with ValidationBuilder.All and SetHTMLTags("img","video"), validate, and write to all_img_video.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file with img and video tags
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='image.png' alt='test'><video src='video.mp4'></video></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Set up accessibility validation for img and video tags
            var webAccessibility = new Aspose.Html.Accessibility.WebAccessibility();
            var builder = Aspose.Html.Accessibility.ValidationBuilder.All;
            builder = builder.SetHTMLTags("img", "video");
            var validator = webAccessibility.CreateValidator(builder);

            // Perform validation
            var validationResult = validator.Validate(document);

            // Save validation report to a text file
            string resultPath = "all_img_video.txt";
            System.IO.File.WriteAllText(resultPath, validationResult.SaveToString());

            System.Console.WriteLine("Validation completed. Results saved to " + resultPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}