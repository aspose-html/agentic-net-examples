// Extract text from ".gallery figcaption" elements using document.QuerySelectorAll('.gallery figcaption') and save to gallery_captions.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with .gallery figcaption elements
            string htmlContent = @"
                <html>
                <body>
                    <div class='gallery'>
                        <figure><img src='img1.jpg' /><figcaption>Caption 1</figcaption></figure>
                        <figure><img src='img2.jpg' /><figcaption>Caption 2</figcaption></figure>
                    </div>
                    <div class='gallery'>
                        <figure><img src='img3.jpg' /><figcaption>Caption 3</figcaption></figure>
                    </div>
                </body>
                </html>";

            // Load the HTML document from the string
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all figcaption elements inside elements with class 'gallery'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".gallery figcaption");

            List<string> captions = new List<string>();
            foreach (Node node in nodeList)
            {
                Element element = node as Element;
                if (element != null)
                {
                    captions.Add(element.TextContent);
                }
            }

            // Save captions to a text file
            string outputPath = "gallery_captions.txt";
            File.WriteAllLines(outputPath, captions);

            Console.WriteLine($"Extracted {captions.Count} captions to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}