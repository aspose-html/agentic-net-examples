// Perform batch conversion of HTML files to BMP using Task.Run for each file and awaiting all tasks.

using System;
using System.IO;
using System.Collections.Generic;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "OutputBmp";

            Directory.CreateDirectory(outputFolder);

            var tasks = new List<Task>();

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                tasks.Add(Task.Run(() =>
                {
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                    {
                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
                        string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + ".bmp");
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    }
                }));
            }

            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}