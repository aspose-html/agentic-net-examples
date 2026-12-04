// Write name and content attributes of all <meta> tags to meta_info.txt.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"description\" content=\"Sample description\"><meta name=\"keywords\" content=\"aspnet,example\"><title>Test</title></head><body></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);

            using (var inputStream = new MemoryStream(bytes))
            using (var document = new HTMLDocument(inputStream, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");
                var sb = new StringBuilder();

                foreach (Element meta in metaElements)
                {
                    string name = meta.GetAttribute("name");
                    string content = meta.GetAttribute("content");

                    if (!string.IsNullOrEmpty(name) || !string.IsNullOrEmpty(content))
                    {
                        sb.AppendLine($"{name}: {content}");
                    }
                }

                File.WriteAllText("meta_info.txt", sb.ToString());
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}