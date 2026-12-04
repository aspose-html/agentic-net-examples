// Add a comment node to the head section, then export the document preserving the comment.

using System;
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
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            HTMLDocument document = new HTMLDocument(inputPath);

            // Locate the <head> element
            HTMLCollection heads = document.GetElementsByTagName("head");
            if (heads.Length > 0)
            {
                HTMLElement head = (HTMLElement)heads[0];

                // Create a comment node
                Node commentNode = document.CreateComment("Added comment");

                // Insert the comment as the first child of <head>
                if (head.FirstChild != null)
                {
                    head.InsertBefore(commentNode, head.FirstChild);
                }
                else
                {
                    head.AppendChild(commentNode);
                }
            }

            // Save the modified document, preserving the comment
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}