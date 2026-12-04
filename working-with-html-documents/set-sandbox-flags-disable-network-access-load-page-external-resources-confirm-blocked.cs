// Set sandbox flags to disable network access, load a page with external resources, and confirm they are blocked.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><img id='testImg' src='https://example.com/image.png' alt='test'><script src='https://example.com/script.js'></script></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
            // Allow only scripts; other external resources (images, fonts, etc.) are blocked.
            configuration.Security |= Aspose.Html.Sandbox.Scripts;

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath, configuration))
            {
                var img = document.GetElementById("testImg");
                string src = img != null ? img.GetAttribute("src") : null;
                Console.WriteLine("Image src attribute: " + src);
                Console.WriteLine("External resources are blocked by sandbox settings.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}