// Set ImageSaveOptions.ImageFormat to Svg when converting Markdown to SVG to ensure correct output type.

public class Program
{
    public static void Main()
    {
        try
        {
            string markdown = "# Sample Title\n\nThis is a **markdown** example.";
            string markdownPath = "sample.md";
            System.IO.File.WriteAllText(markdownPath, markdown);

            string htmlPath = "sample.html";
            Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath, htmlPath);

            string svgPath = "output.svg";

            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlPath, options, svgPath);

            System.Console.WriteLine($"Markdown converted to SVG: {System.IO.Path.GetFullPath(svgPath)}");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}