// Add a title attribute to image markdown nodes to provide additional tooltip information.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown containing an image
            string markdownContent = "Here is an image:\n\n![Sample Image](sample.png)\n";

            // Convert markdown to HTMLDocument
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdownContent);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Add title attribute to each <img> using its alt text
                HTMLCollection images = htmlDoc.GetElementsByTagName("img");
                foreach (Element node in images)
                {
                    HTMLImageElement img = node as HTMLImageElement;
                    if (img != null)
                    {
                        string alt = img.GetAttribute("alt");
                        if (!string.IsNullOrEmpty(alt))
                        {
                            img.SetAttribute("title", alt);
                        }
                    }
                }

                // Convert the modified HTML back to markdown and save to file
                string outputPath = "output.md";
                MarkdownSaveOptions mdOptions = new MarkdownSaveOptions();
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, mdOptions, outputPath);

                // Display the resulting markdown
                string result = File.ReadAllText(outputPath);
                Console.WriteLine("Modified Markdown:");
                Console.WriteLine(result);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}