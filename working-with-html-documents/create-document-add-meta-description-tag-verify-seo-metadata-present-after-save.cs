// Create a document, add a meta description tag, and verify SEO metadata is present after save.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Input HTML content
            string htmlContent = "<!DOCTYPE html><html><head></head><body><p>Hello, Aspose.HTML!</p></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            string outputPath = "output.html";

            // Load document from memory stream
            using (var inputStream = new MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                // Ensure meta description exists
                var metaElements = document.GetElementsByTagName("meta");
                bool hasDescription = false;
                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    if (meta.GetAttribute("name") == "description")
                    {
                        hasDescription = true;
                        break;
                    }
                }

                if (!hasDescription)
                {
                    // Create meta description element
                    var meta = (Aspose.Html.Dom.Element)document.CreateElement("meta");
                    meta.SetAttribute("name", "description");
                    meta.SetAttribute("content", "Sample page description for SEO.");

                    // Append to <head>
                    var head = document.GetElementsByTagName("head")[0] as Aspose.Html.Dom.Element;
                    head.AppendChild(meta);
                }

                // Save the modified document
                document.Save(outputPath);
            }

            // Reload the saved document to verify SEO metadata
            var savedDoc = new Aspose.Html.HTMLDocument(outputPath);
            var savedMetaElements = savedDoc.GetElementsByTagName("meta");
            bool descriptionFound = false;
            foreach (Aspose.Html.Dom.Element meta in savedMetaElements)
            {
                if (meta.GetAttribute("name") == "description")
                {
                    descriptionFound = true;
                    Console.WriteLine("Meta description found: " + meta.GetAttribute("content"));
                    break;
                }
            }

            if (!descriptionFound)
            {
                Console.WriteLine("Meta description tag was not found after saving.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}