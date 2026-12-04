// Load a shared CSS file once, then inject it into each generated HTML document during batch Markdown conversion.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare shared CSS
            string cssPath = "style.css";
            if (!File.Exists(cssPath))
            {
                File.WriteAllText(cssPath, "body { font-family: Arial, sans-serif; margin: 20px; }");
            }
            string cssContent = File.ReadAllText(cssPath);

            // Prepare sample markdown files
            string[] markdownFiles = { "doc1.md", "doc2.md" };
            string[] sampleContents = {
                "# Document 1\r\n\r\nThis is the *first* markdown file.",
                "# Document 2\r\n\r\nThis is the **second** markdown file."
            };

            for (int i = 0; i < markdownFiles.Length; i++)
            {
                if (!File.Exists(markdownFiles[i]))
                {
                    File.WriteAllText(markdownFiles[i], sampleContents[i]);
                }
            }

            // Ensure output directory exists
            string outputDir = "output";
            if (!Directory.Exists(outputDir))
            {
                Directory.CreateDirectory(outputDir);
            }

            // Batch conversion
            foreach (string mdPath in markdownFiles)
            {
                // Read markdown content and create a stream
                string markdownText = File.ReadAllText(mdPath);
                byte[] markdownBytes = Encoding.UTF8.GetBytes(markdownText);
                using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
                {
                    // Convert markdown to HTMLDocument
                    Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                    // Ensure <head> element exists
                    Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                    if (head == null)
                    {
                        head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                        document.DocumentElement.AppendChild(head);
                    }

                    // Create <style> element with shared CSS
                    Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                    styleElement.TextContent = cssContent;
                    head.AppendChild(styleElement);

                    // Save the resulting HTML
                    string outputPath = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(mdPath) + ".html");
                    document.Save(outputPath);

                    // Output information
                    Console.WriteLine(document.DocumentElement.OuterHTML);
                    Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}