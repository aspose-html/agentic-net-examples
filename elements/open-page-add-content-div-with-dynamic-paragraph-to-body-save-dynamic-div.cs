// Open page.html, add a content div with dynamic paragraph to body, and save dynamic_div.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "dynamic_div.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            Aspose.Html.HTMLDocument doc = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement body = doc.Body;

            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)doc.CreateElement("div");

            Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)doc.CreateElement("p");
            Aspose.Html.Dom.Text txt = doc.CreateTextNode("This is a dynamic paragraph.");
            p.AppendChild(txt);
            div.AppendChild(p);
            body.AppendChild(div);

            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}