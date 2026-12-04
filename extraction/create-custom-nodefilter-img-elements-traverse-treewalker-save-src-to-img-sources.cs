// Create a custom NodeFilter for IMG elements, traverse with TreeWalker, and save each src attribute to img_sources.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Traversal;
using Aspose.Html.Dom.Traversal.Filters;

class OnlyImageFilter : Aspose.Html.Dom.Traversal.Filters.NodeFilter
{
    public override short AcceptNode(Aspose.Html.Dom.Node n)
    {
        if (n is Aspose.Html.HTMLImageElement)
            return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_ACCEPT;
        return Aspose.Html.Dom.Traversal.Filters.NodeFilter.FILTER_SKIP;
    }
}

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML content with img elements
            string htmlContent = "<!DOCTYPE html><html><body>" +
                                 "<h1>Sample Page</h1>" +
                                 "<img src=\"image1.png\" alt=\"First\"/>" +
                                 "<p>Some text here.</p>" +
                                 "<img src=\"https://example.com/images/image2.jpg\" alt=\"Second\"/>" +
                                 "<div><img src=\"images/image3.gif\"/></div>" +
                                 "</body></html>";

            // Load HTML document from string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Create TreeWalker with custom filter to visit only IMG elements
            Aspose.Html.Dom.Traversal.ITreeWalker walker = document.CreateTreeWalker(
                document,
                Aspose.Html.Dom.Traversal.Filters.NodeFilter.SHOW_ALL,
                new OnlyImageFilter()
            );

            List<string> imgSources = new List<string>();

            // Traverse and collect src attributes
            while (walker.NextNode() != null)
            {
                Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)walker.CurrentNode;
                string src = img.Src;
                if (!string.IsNullOrEmpty(src))
                {
                    imgSources.Add(src);
                }
            }

            // Save collected src values to a text file
            string outputPath = "img_sources.txt";
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(outputPath, false))
            {
                foreach (string src in imgSources)
                {
                    writer.WriteLine(src);
                }
            }

            Console.WriteLine("Image sources have been saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}