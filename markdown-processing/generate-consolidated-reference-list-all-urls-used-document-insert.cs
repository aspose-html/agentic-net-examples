// Generate a consolidated reference list for all URLs used in the document and insert it.

using System;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with various URLs
            string htmlContent = @"
                <html>
                    <head>
                        <link rel='stylesheet' href='https://example.com/styles.css' />
                        <script src='https://example.com/script.js'></script>
                    </head>
                    <body>
                        <a href='https://example.com/page1.html'>Link 1</a>
                        <a href='https://example.com/page2.html'>Link 2</a>
                        <img src='https://example.com/image1.png' />
                        <img src='https://example.com/image2.jpg' />
                    </body>
                </html>";

            // Load the HTML document from the inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Set to collect unique URLs
            HashSet<string> urlSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Helper to extract attribute values
            void ExtractUrls(string tagName, string attributeName)
            {
                HTMLCollection elements = document.GetElementsByTagName(tagName);
                for (int i = 0; i < elements.Length; i++)
                {
                    var element = elements[i];
                    string attr = element.GetAttribute(attributeName);
                    if (!string.IsNullOrEmpty(attr))
                    {
                        urlSet.Add(attr);
                    }
                }
            }

            // Extract URLs from relevant tags
            ExtractUrls("a", "href");
            ExtractUrls("img", "src");
            ExtractUrls("link", "href");
            ExtractUrls("script", "src");

            // Create a <ul> element to hold the reference list
            HTMLElement ul = (HTMLElement)document.CreateElement("ul");

            foreach (string url in urlSet)
            {
                HTMLElement li = (HTMLElement)document.CreateElement("li");
                // Set the text of the list item
                li.InnerHTML = System.Net.WebUtility.HtmlEncode(url);
                ul.AppendChild(li);
            }

            // Append the reference list to the body
            document.Body.AppendChild(ul);

            // Save the modified document
            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine($"Document saved with URL reference list at: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}