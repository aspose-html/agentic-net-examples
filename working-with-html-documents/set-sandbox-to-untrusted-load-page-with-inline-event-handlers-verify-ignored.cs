// Set sandbox to untrusted, load a page with inline event handlers, and verify they are ignored.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML with an inline event handler
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Test</title></head>
<body>
<button id='testBtn' onclick=""document.body.setAttribute('data-clicked','true')"">Click Me</button>
</body>
</html>";
            string tempHtmlPath = Path.Combine(Path.GetTempPath(), "sandbox_test.html");
            File.WriteAllText(tempHtmlPath, htmlContent);

            // Configure sandbox to be untrusted (no scripts allowed)
            Aspose.Html.Configuration config = new Aspose.Html.Configuration();
            // Disable all sandbox permissions
            config.Security = Aspose.Html.Sandbox.None;

            // Load the HTML document with the untrusted sandbox configuration
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(tempHtmlPath, config))
            {
                // Verify that the inline script has not been executed
                string clickedAttr = document.Body.GetAttribute("data-clicked");
                Console.WriteLine("data-clicked attribute value: " + (clickedAttr ?? "null"));
            }

            // Clean up temporary file
            File.Delete(tempHtmlPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}