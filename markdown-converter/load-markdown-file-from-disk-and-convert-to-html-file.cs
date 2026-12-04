// Load a Markdown file from disk and convert it to an HTML file using ConvertMarkdown.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string sourcePath = "sample.md";
            string savePath = "output.html";

            if (!File.Exists(sourcePath))
            {
                string sampleContent = "# Hello, World!\n\nThis is a sample markdown file.";
                File.WriteAllText(sourcePath, sampleContent);
            }

            Aspose.Html.Converters.Converter.ConvertMarkdown(sourcePath, savePath);
            Console.WriteLine("Conversion completed. HTML saved at " + savePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}