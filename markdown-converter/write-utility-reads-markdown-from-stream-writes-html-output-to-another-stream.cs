// Write a utility that reads Markdown from a stream and writes the HTML output to another stream.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;
using Aspose.Html;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Hello World\nThis is a *markdown* sample.\n\n- Item 1\n- Item 2";

            // Input stream containing markdown
            using (MemoryStream inputStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                // Convert markdown to HTMLDocument
                using (HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputStream, "about:blank"))
                {
                    // Output stream for HTML
                    using (MemoryStream outputStream = new MemoryStream())
                    {
                        // Write HTML to the output stream
                        using (StreamWriter writer = new StreamWriter(outputStream, Encoding.UTF8, 1024, true))
                        {
                            writer.Write(document.DocumentElement.OuterHTML);
                            writer.Flush();
                        }

                        // Reset position to read the result (for demonstration)
                        outputStream.Position = 0;
                        using (StreamReader reader = new StreamReader(outputStream, Encoding.UTF8))
                        {
                            string htmlResult = reader.ReadToEnd();
                            Console.WriteLine("Converted HTML:");
                            Console.WriteLine(htmlResult);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}