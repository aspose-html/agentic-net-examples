// Write a Markdown file containing a table and convert it to HTML using Converter.ConvertMarkdown.

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.html";

            string markdownContent = "| Header1 | Header2 |\n|---------|---------|\n| Cell1   | Cell2   |\n| Cell3   | Cell4   |";
            System.IO.File.WriteAllText(sourcePath, markdownContent);

            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, savePath);

            System.Console.WriteLine("Conversion completed. HTML saved at " + savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}