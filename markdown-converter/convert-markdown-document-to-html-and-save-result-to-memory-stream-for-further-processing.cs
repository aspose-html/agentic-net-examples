// Convert a Markdown document to HTML and save the result to a memory stream for further processing.

using System;
using System.IO;
using System.Text;
using Aspose.Html;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Markdown\n\nThis is a **markdown** document with a list:\n\n- Item 1\n- Item 2\n";

            // Convert markdown string to a stream
            byte[] markdownBytes = Encoding.UTF8.GetBytes(markdown);
            using (MemoryStream markdownStream = new MemoryStream(markdownBytes))
            {
                // Convert markdown to HTMLDocument
                HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
                using (document)
                {
                    // Get the generated HTML as a string
                    string html = document.DocumentElement.OuterHTML;

                    // Save HTML to a memory stream
                    byte[] htmlBytes = Encoding.UTF8.GetBytes(html);
                    MemoryStream htmlMemoryStream = new MemoryStream();
                    htmlMemoryStream.Write(htmlBytes, 0, htmlBytes.Length);
                    htmlMemoryStream.Position = 0;

                    // Example further processing: read back the HTML string
                    using (StreamReader reader = new StreamReader(htmlMemoryStream, Encoding.UTF8, true, 1024, leaveOpen: true))
                    {
                        string resultHtml = reader.ReadToEnd();
                        Console.WriteLine("Converted HTML:");
                        Console.WriteLine(resultHtml);
                    }

                    // Dispose the memory stream when done
                    htmlMemoryStream.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}