// Load HTML, create a meta element, set name and content attributes, append to head, and save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            {
                using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
                {
                    var heads = document.GetElementsByTagName("head");
                    if (heads.Length > 0)
                    {
                        var head = (Aspose.Html.HTMLElement)heads[0];
                        var meta = document.CreateElement("meta");
                        meta.SetAttribute("name", "description");
                        meta.SetAttribute("content", "Sample description");
                        head.AppendChild(meta);
                    }

                    string outputPath = "output.html";
                    document.Save(outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}