// Encrypt specific Markdown nodes using a custom wrapper to protect sensitive content before saving.

using System;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML containing sensitive nodes
            string htmlContent = "<html><body><p>Public info</p><sensitive>Secret data 123</sensitive><p>More public</p></body></html>";

            // Load HTML document from inline content
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Locate all <sensitive> elements
            HTMLCollection sensitiveElements = document.GetElementsByTagName("sensitive");
            for (int i = 0; i < sensitiveElements.Length; i++)
            {
                HTMLElement element = sensitiveElements[i] as HTMLElement;
                if (element != null)
                {
                    string originalText = element.TextContent;
                    // Simple encryption: Base64 encoding
                    string encryptedText = Convert.ToBase64String(Encoding.UTF8.GetBytes(originalText));
                    element.TextContent = encryptedText;
                }
            }

            // Convert the modified document to Markdown
            MarkdownSaveOptions options = new MarkdownSaveOptions();
            string outputPath = "encrypted_output.md";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}