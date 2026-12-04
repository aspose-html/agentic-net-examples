// Load page.html, create a div with data-id='123' and append to body, and save dataid_div.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "dataid_div.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><head><title>Sample</title></head><body></body></html>");
            }

            var doc = new Aspose.Html.HTMLDocument(inputPath);
            var body = (Aspose.Html.HTMLElement)doc.Body;

            var div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div.SetAttribute("data-id", "123");
            body.AppendChild(div);

            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}