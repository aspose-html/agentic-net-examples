// Add a missing charset meta tag based on detected file encoding to improve compatibility.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths and the expected encoding name
            string sourcePath = "input.html";
            string outputPath = "output.html";
            string encodingName = "utf-8";

            // Ensure a minimal sample input file exists
            if (!File.Exists(sourcePath))
            {
                string sampleHtml = "<!DOCTYPE html>\n<html>\n<head>\n<title>Sample</title>\n</head>\n<body>\n<p>Hello, World!</p>\n</body>\n</html>";
                File.WriteAllText(sourcePath, sampleHtml, Encoding.GetEncoding(encodingName));
            }

            // Read the HTML content using the specified encoding
            Encoding encoding = Encoding.GetEncoding(encodingName);
            string htmlContent = File.ReadAllText(sourcePath, encoding);

            // Load the HTML content into an HTMLDocument (base URI is not needed for relative resources)
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            // Check if a <meta charset=...> tag already exists
            bool hasCharsetMeta = false;
            var metaElements = document.GetElementsByTagName("meta");
            foreach (Node node in metaElements)
            {
                var element = node as Element;
                if (element != null && element.HasAttribute("charset"))
                {
                    hasCharsetMeta = true;
                    break;
                }
            }

            // If missing, create and insert the charset meta tag into <head>
            if (!hasCharsetMeta)
            {
                var meta = document.CreateElement("meta");
                meta.SetAttribute("charset", encoding.WebName);

                var headElements = document.GetElementsByTagName("head");
                if (headElements.Length > 0)
                {
                    var head = headElements[0] as Element;
                    head?.AppendChild(meta);
                }
                else
                {
                    // If <head> is absent, prepend the meta tag to the document root
                    var htmlElements = document.GetElementsByTagName("html");
                    if (htmlElements.Length > 0)
                    {
                        var html = htmlElements[0] as Element;
                        html?.InsertBefore(meta, html.FirstChild);
                    }
                }
            }

            // Save the modified document
            document.Save(outputPath);
            Console.WriteLine($"Processed file saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}