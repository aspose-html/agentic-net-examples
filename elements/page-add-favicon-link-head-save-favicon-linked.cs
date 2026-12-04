// Load page.html, add a favicon link to head, and save favicon_linked.html.

using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputPath = "page.html";
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);

            var head = document.QuerySelector("head") as Aspose.Html.HTMLElement;
            if (head == null)
            {
                head = (Aspose.Html.HTMLElement)document.CreateElement("head");
                document.DocumentElement.InsertBefore(head, document.Body);
            }

            var link = (Aspose.Html.HTMLLinkElement)document.CreateElement("link");
            link.SetAttribute("rel", "icon");
            link.SetAttribute("type", "image/png");
            link.SetAttribute("href", "favicon.png");

            head.AppendChild(link);

            string outputPath = "favicon_linked.html";
            document.Save(outputPath);
            Console.WriteLine("Favicon link added and saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}