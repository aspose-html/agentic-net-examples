// Open page.html, prepend a notification div with alert paragraph to body, and save notification_div.html.

using System;
using System.IO;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "notification_div.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Original content.</p></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)document.CreateElement("div");
            div.SetAttribute("style", "background-color:yellow;padding:5px;");

            Aspose.Html.HTMLParagraphElement paragraph = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Alert: This is a notification.");

            paragraph.AppendChild(textNode);
            div.AppendChild(paragraph);

            body.InsertBefore(div, body.FirstChild);

            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}