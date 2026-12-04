// Load page.html, create a hidden div with style 'display:none', append to body, and save hidden_div.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "hidden_div.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            Aspose.Html.HTMLElement body = document.QuerySelector("body") as Aspose.Html.HTMLElement;
            if (body != null)
            {
                Aspose.Html.Dom.Element hiddenDiv = document.CreateElement("div");
                hiddenDiv.SetAttribute("style", "display:none");
                body.AppendChild(hiddenDiv);
            }

            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}