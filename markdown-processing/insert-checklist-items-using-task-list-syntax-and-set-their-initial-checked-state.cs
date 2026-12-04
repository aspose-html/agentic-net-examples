// Insert checklist items using task list syntax and set their initial checked state.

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
            string htmlTemplate = "# Checklist\n\n- [ ] Item one\n- [x] Item two\n- [ ] Item three\n";
            string outputPath = "checklist.html";

            using (MemoryStream markdownStream = new MemoryStream(Encoding.UTF8.GetBytes(htmlTemplate)))
            {
                HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownStream, "about:blank");
                htmlDoc.Save(outputPath);
                Console.WriteLine($"HTML saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}