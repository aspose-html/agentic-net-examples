// Extract the content attribute of all meta tags that specify viewport settings via CSS selector.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with viewport meta tags
            string htmlContent = @"
                <html>
                    <head>
                        <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                        <meta name='viewport' content='width=500, user-scalable=no'>
                        <meta name='description' content='Sample page'>
                    </head>
                    <body>
                        <p>Hello, world!</p>
                    </body>
                </html>";

            // Load the HTML from the string (base URI is not needed for this example)
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Select all meta tags that specify viewport settings
            Aspose.Html.Collections.NodeList metaElements = document.QuerySelectorAll("meta[name='viewport']");

            // Iterate and extract the 'content' attribute
            foreach (Aspose.Html.HTMLElement element in metaElements)
            {
                string contentValue = element.GetAttribute("content");
                System.Console.WriteLine(contentValue);
            }
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}