// Find images with alt text in document.html via QuerySelectorAll, and write their src attributes to images.txt.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Load the HTML document from a file
            HTMLDocument document = new HTMLDocument("document.html");

            // Select all <img> elements that have an alt attribute
            Aspose.Html.Collections.NodeList imageNodes = document.QuerySelectorAll("img[alt]");

            List<string> srcList = new List<string>();

            foreach (Node node in imageNodes)
            {
                HTMLImageElement img = node as HTMLImageElement;
                if (img != null)
                {
                    string alt = img.GetAttribute("alt");
                    if (!string.IsNullOrWhiteSpace(alt))
                    {
                        string src = img.GetAttribute("src");
                        if (!string.IsNullOrEmpty(src))
                        {
                            srcList.Add(src);
                        }
                    }
                }
            }

            // Write the src attributes to a text file
            File.WriteAllLines("images.txt", srcList);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}