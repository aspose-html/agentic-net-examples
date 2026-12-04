// Convert HTML to Markdown and keep code block formatting by enabling the CodeBlock flag.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string htmlPath = "sample.html";
            string outputPath = "output.md";

            // Create a minimal HTML file containing a code block
            string htmlContent = "<html><body><pre><code>Console.WriteLine(\"Hello World\");</code></pre></body></html>";
            File.WriteAllText(htmlPath, htmlContent);

            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            options.Features = Aspose.Html.Saving.MarkdownFeatures.CodeBlock;

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, outputPath);

            Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}