// Convert Markdown emphasis markers from single asterisks to double asterisks for stronger emphasis.

using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with single asterisk emphasis
            string markdown = "This is *important* and this is **already strong**. Another *example* here.";
            
            // Replace single asterisk emphasis with double asterisks
            string updated = Regex.Replace(
                markdown,
                @"(?<!\*)\*(?!\*)(.+?)(?<!\*)\*(?!\*)",
                @"**$1**");
            
            // Convert the updated markdown to an HTML document
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(updated)))
            {
                var htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");
                
                // Save the resulting HTML to a file
                string outputPath = "output.html";
                htmlDoc.Save(outputPath);
                Console.WriteLine($"HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}