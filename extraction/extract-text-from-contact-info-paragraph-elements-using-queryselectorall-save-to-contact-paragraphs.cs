// Extract text from ".contact-info p" elements using document.QuerySelectorAll('.contact-info p') and save to contact_paragraphs.txt.

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div class='contact-info'><p>Contact 1</p><p>Contact 2</p></div></body></html>";
            // Load HTML from string with a dummy base URI
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            // Select all <p> elements inside elements with class 'contact-info'
            Aspose.Html.Collections.NodeList nodeList = document.QuerySelectorAll(".contact-info p");

            List<string> lines = new List<string>();
            for (int i = 0; i < nodeList.Length; i++)
            {
                HTMLElement element = nodeList[i] as HTMLElement;
                if (element != null)
                {
                    lines.Add(element.TextContent);
                }
            }

            string outputPath = "contact_paragraphs.txt";
            File.WriteAllLines(outputPath, lines);
            Console.WriteLine("Extracted paragraphs saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}