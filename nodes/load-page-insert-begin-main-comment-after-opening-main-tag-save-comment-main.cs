// Load page.html, insert a comment 'Begin main' after opening main tag, and save comment_main.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "comment_main.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><main></main></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                HTMLCollection mains = document.GetElementsByTagName("main");
                if (mains.Length > 0)
                {
                    Element mainElement = (Element)mains[0];
                    Comment commentNode = document.CreateComment("Begin main");
                    if (mainElement.FirstChild != null)
                    {
                        mainElement.InsertBefore(commentNode, mainElement.FirstChild);
                    }
                    else
                    {
                        mainElement.AppendChild(commentNode);
                    }
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Comment inserted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}