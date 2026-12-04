// Implement a file watcher that triggers MHTML to GIF conversion whenever a new file appears in a directory.

using System;
using System.IO;
using System.Threading;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "Input";
            string outputFolder = "Output";

            System.IO.Directory.CreateDirectory(inputFolder);
            System.IO.Directory.CreateDirectory(outputFolder);

            System.Collections.Generic.HashSet<string> processedFiles = new System.Collections.Generic.HashSet<string>();

            for (int i = 0; i < 5; i++)
            {
                string[] files = System.IO.Directory.GetFiles(inputFolder, "*.mhtml");
                foreach (string file in files)
                {
                    if (!processedFiles.Contains(file))
                    {
                        try
                        {
                            using (System.IO.FileStream stream = System.IO.File.OpenRead(file))
                            {
                                Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
                                string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(file) + ".gif");
                                Aspose.Html.Converters.Converter.ConvertMHTML(stream, options, outputPath);
                                Console.WriteLine($"Converted '{file}' to '{outputPath}'.");
                            }
                            processedFiles.Add(file);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error converting '{file}': {ex.Message}");
                        }
                    }
                }
                System.Threading.Thread.Sleep(200);
            }
        }
        catch (Exception e)
        {
            Console.WriteLine($"Unexpected error: {e.Message}");
        }
    }
}