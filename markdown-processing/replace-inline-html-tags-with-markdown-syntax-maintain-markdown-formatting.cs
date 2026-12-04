// Replace all inline HTML tags with equivalent Markdown syntax to maintain pure Markdown formatting.

using System;
using System.IO;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string htmlPath = "sample.html";
            string markdownPath = "output.md";
            string finalPath = "final_output.md";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><p>This is a <b>bold</b> and <i>italic</i> text. Visit <a href=\"https://example.com\">Example</a>. Here is an image: <img src=\"image.png\"/></p></body></html>";
                File.WriteAllText(htmlPath, sampleHtml);
            }

            // Convert HTML to Markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, markdownPath);

            // Load the generated Markdown
            string markdown = File.ReadAllText(markdownPath);

            // Replace inline HTML tags with Markdown equivalents
            markdown = Regex.Replace(markdown, "<b>(.*?)</b>", "**$1**", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, "<strong>(.*?)</strong>", "**$1**", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, "<i>(.*?)</i>", "*$1*", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, "<em>(.*?)</em>", "*$1*", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, "<a\\s+href\\s*=\\s*\"([^\"]*)\"\\s*>(.*?)</a>", "[$2]($1)", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            markdown = Regex.Replace(markdown, "<img\\s+src\\s*=\\s*\"([^\"]*)\"\\s*/?>", "![]($1)", RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Save the cleaned Markdown
            File.WriteAllText(finalPath, markdown);

            Console.WriteLine("Conversion completed. Final Markdown saved to: " + finalPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}