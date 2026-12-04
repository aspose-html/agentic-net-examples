// Implement error handling for missing Markdown files during batch conversion to JPEG images.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputMarkdown";
            string outputFolder = "OutputImages";

            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            // Create a sample markdown file if none exist
            string samplePath = System.IO.Path.Combine(inputFolder, "sample.md");
            if (!System.IO.File.Exists(samplePath))
            {
                System.IO.File.WriteAllText(samplePath, "# Sample Markdown\n\nThis is a sample markdown file.");
            }

            foreach (string markdownPath in System.IO.Directory.GetFiles(inputFolder, "*.md"))
            {
                try
                {
                    using (Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath))
                    {
                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                        string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(markdownPath) + ".jpg");
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                        Console.WriteLine($"Converted '{markdownPath}' to '{outputPath}'.");
                    }
                }
                catch (System.IO.FileNotFoundException ex)
                {
                    Console.WriteLine($"Markdown file not found: {markdownPath}. Skipping. Error: {ex.Message}");
                }
                catch (System.Exception ex)
                {
                    Console.WriteLine($"Error converting file '{markdownPath}': {ex.Message}");
                }
            }
        }
        catch (System.Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
        }
    }
}