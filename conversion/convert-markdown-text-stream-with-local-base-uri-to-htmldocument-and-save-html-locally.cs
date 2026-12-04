// Convert a supplied Markdown text stream with a local base URI directly to an HTMLDocument using Converter.ConvertMarkdown and save the resulting HTML locally.

public class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string markdown = "# Sample Title\n\nThis is a **markdown** example.";
            string baseUri = "file:///C:/temp/";
            string outputPath = "output.html";

            System.IO.MemoryStream stream = new System.IO.MemoryStream(System.Text.Encoding.UTF8.GetBytes(markdown));
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, baseUri);
            document.Save(outputPath);
            System.Console.WriteLine(document.DocumentElement.OuterHTML);
            System.Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}