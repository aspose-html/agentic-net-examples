// Fine‑tune the page orientation in XpsSaveOptions when converting Markdown to landscape XPS.

using System;
using System.IO;
using System.Text;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content
            string markdown = "# Sample Document\n\nThis is a **markdown** document converted to XPS in landscape orientation.";

            // Convert markdown to HTMLDocument
            using (var markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");

                // Configure XPS save options for landscape orientation
                Aspose.Html.Saving.XpsSaveOptions options = new Aspose.Html.Saving.XpsSaveOptions();
                options.BackgroundColor = System.Drawing.Color.AliceBlue;
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromInches(11),
                        Aspose.Html.Drawing.Length.FromInches(8.5)),
                    new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                // Convert HTML to XPS
                Aspose.Html.Converters.Converter.ConvertHTML(htmlDoc, options, "output.xps");
            }

            Console.WriteLine("Markdown successfully converted to landscape XPS: output.xps");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}