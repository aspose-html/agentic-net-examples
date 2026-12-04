// Convert a Markdown stream to HTMLDocument, then save the HTML to disk without adding any CSS.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "sample.md";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample Markdown\n\nThis is a **test** markdown file.");
            }

            using (System.IO.FileStream fileStream = new System.IO.FileStream(inputPath, System.IO.FileMode.Open, System.IO.FileAccess.Read))
            {
                using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(fileStream, "about:blank"))
                {
                    document.Save(outputPath);
                    System.Console.WriteLine(document.DocumentElement.OuterHTML);
                    System.Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}