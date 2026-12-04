// Write a Markdown file with fenced code blocks and convert to HTML using Converter.ConvertMarkdown.

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                string sourcePath = "sample.md";
                string savePath = "output.html";
                string markdownContent = "# Sample Markdown\r\n\r\nHere is a code block:\r\n\r\n```csharp\r\nConsole.WriteLine(\"Hello, World!\");\r\n```\r\n";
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
}