// Use QuerySelectorAll to retrieve all <div> elements and apply a blue background style.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Dom;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample HTML content with div elements
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div>First</div><p>Paragraph</p><div>Second</div></body></html>";

            // Load the HTML document from the inline string
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Retrieve all <div> elements
            Aspose.Html.Collections.NodeList elements = document.QuerySelectorAll("div");

            // Apply blue background to each <div>
            for (int i = 0; i < elements.Length; i++)
            {
                Aspose.Html.HTMLElement element = elements[i] as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    element.Style.BackgroundColor = "blue";
                }
            }

            // Save the modified document
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            System.Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}