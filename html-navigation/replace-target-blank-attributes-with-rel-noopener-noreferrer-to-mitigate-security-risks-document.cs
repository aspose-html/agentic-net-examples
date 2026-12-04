// Replace target="_blank" attributes with rel="noopener noreferrer" to mitigate security risks in the document.

using System;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with links
            string htmlContent = @"
                <html>
                    <head><title>Sample</title></head>
                    <body>
                        <a href='https://example.com' target='_blank'>Example Link</a>
                        <a href='https://test.com'>Test Link</a>
                        <a href='https://openai.com' target='_blank'>OpenAI</a>
                    </body>
                </html>";

            // Load HTML document from string (base URI is not used here)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all anchor elements
            Aspose.Html.Collections.HTMLCollection anchors = document.GetElementsByTagName("a");

            for (int i = 0; i < anchors.Length; i++)
            {
                Aspose.Html.HTMLElement anchor = anchors[i] as Aspose.Html.HTMLElement;
                if (anchor != null && anchor.GetAttribute("target") == "_blank")
                {
                    // Remove the target attribute
                    anchor.RemoveAttribute("target");
                    // Add rel attribute with security values
                    anchor.SetAttribute("rel", "noopener noreferrer");
                }
            }

            // Save the modified document
            string outputPath = "modified.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}