// Convert a Markdown string to MHTML file by providing base URI and default conversion options.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Markdown content to be converted
            string markdownContent = "# Sample Title\n\nThis is a **markdown** text.";
            // Base URI for resolving relative resources
            string baseUri = "https://example.com/";
            // Output MHTML file path
            string outputPath = "output.mhtml";

            // Convert markdown string to a stream
            byte[] markdownBytes = System.Text.Encoding.UTF8.GetBytes(markdownContent);
            using (System.IO.MemoryStream markdownStream = new System.IO.MemoryStream(markdownBytes))
            {
                // Convert Markdown to HTMLDocument
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, baseUri);

                // Prepare MHTML save options (default)
                Aspose.Html.Saving.MHTMLSaveOptions options = new Aspose.Html.Saving.MHTMLSaveOptions();

                // Convert HTMLDocument to MHTML file
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, outputPath);
            }

            Console.WriteLine("Markdown successfully converted to MHTML at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error during conversion: " + ex.Message);
        }
    }
}