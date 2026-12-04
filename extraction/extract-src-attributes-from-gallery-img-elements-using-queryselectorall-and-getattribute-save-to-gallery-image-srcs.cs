// Extract src attributes from ".gallery img" elements using document.QuerySelectorAll('.gallery img') and GetAttribute('src'), and save to gallery_image_srcs.txt.

using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = @"<html><body><div class='gallery'><img src='image1.jpg'/><img src='image2.png'/></div></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".gallery img");
                List<string> srcList = new List<string>();
                foreach (Aspose.Html.Dom.Node node in nodeList)
                {
                    Aspose.Html.Dom.Element element = node as Aspose.Html.Dom.Element;
                    if (element != null)
                    {
                        string src = element.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            Aspose.Html.Url url = new Aspose.Html.Url(src, document.BaseURI);
                            srcList.Add(url.Href);
                        }
                    }
                }
                string outputPath = "gallery_image_srcs.txt";
                File.WriteAllLines(outputPath, srcList);
                Console.WriteLine($"Extracted {srcList.Count} image src(s) to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}