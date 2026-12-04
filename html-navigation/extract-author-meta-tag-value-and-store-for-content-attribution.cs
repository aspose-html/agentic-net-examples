// Extract the value of the author meta tag and store it for content attribution.

using System;
using System.Text;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"author\" content=\"John Doe\"><title>Sample</title></head><body></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");
                string author = null;
                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    if (meta.GetAttribute("name") == "author")
                    {
                        author = meta.GetAttribute("content");
                        break;
                    }
                }

                System.Console.WriteLine("Author: " + (author ?? "Not found"));

                string outputPath = "output.html";
                document.Save(outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}