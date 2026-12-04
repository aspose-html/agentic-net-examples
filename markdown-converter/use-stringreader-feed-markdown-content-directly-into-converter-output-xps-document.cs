// Use a StringReader to feed Markdown content directly into the converter and output an XPS document.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Title\n\nThis is a **markdown** example.";

            // Use StringReader to read the markdown content
            using (StringReader reader = new StringReader(markdown))
            {
                string mdContent = reader.ReadToEnd();

                // Convert the markdown string to a memory stream
                byte[] mdBytes = Encoding.UTF8.GetBytes(mdContent);
                using (MemoryStream mdStream = new MemoryStream(mdBytes))
                {
                    // Convert markdown to HTMLDocument
                    using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(mdStream, "about:blank"))
                    {
                        // Set XPS save options
                        Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();

                        // Output path for the XPS file
                        string savePath = "output.xps";

                        // Convert HTMLDocument to XPS
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);

                        Console.WriteLine("Conversion completed. XPS saved at " + Path.GetFullPath(savePath));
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