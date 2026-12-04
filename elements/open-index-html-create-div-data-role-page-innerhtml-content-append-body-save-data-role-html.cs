// Open index.html, create a div with data-role 'page' and innerHTML '<p>Content</p>', append to body, and save data_role.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "index.html";
            string outputPath = "data_role.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath,
                    "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            var doc = new Aspose.Html.HTMLDocument(inputPath);
            var div = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div.SetAttribute("data-role", "page");
            div.InnerHTML = "<p>Content</p>";
            doc.Body.AppendChild(div);
            doc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}