// Read the src attribute of each image element and write the values to sources.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with image elements
            string htmlContent = "<html><body>" +
                                 "<img src='image1.png' />" +
                                 "<img src='image2.jpg' />" +
                                 "<img src='https://example.com/image3.gif' />" +
                                 "</body></html>";

            // Load HTML document from the content string
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Get all <img> elements
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

            var srcList = new List<string>();

            for (int i = 0; i < images.Length; i++)
            {
                var imgElement = images[i] as Aspose.Html.HTMLImageElement;
                if (imgElement != null)
                {
                    srcList.Add(imgElement.Src);
                }
            }

            // Write the src attributes to sources.txt
            File.WriteAllLines("sources.txt", srcList);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}