// Preserve original meta tags and SEO attributes when converting website pages to HTML.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"Sample page\"><meta name=\"keywords\" content=\"aspnet,example\"><title>Test</title></head><body><h1>Hello World</h1></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");
                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    // Ensure SEO attributes are retained; modify only if needed
                    string content = meta.GetAttribute("content");
                    if (string.IsNullOrEmpty(content))
                    {
                        meta.SetAttribute("content", "default");
                    }
                }

                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine("HTML saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}