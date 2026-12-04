// Convert an EPUB to XPS using EpubRenderer and XpsDevice while specifying 1‑inch page margins.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "sample.epub";
            string outputPath = "output.xps";

            // Create a placeholder EPUB file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllBytes(inputPath, new byte[0]);
            }

            Stream stream = File.OpenRead(inputPath);

            var options = new Aspose.Html.Saving.XpsSaveOptions();

            var page = new Aspose.Html.Drawing.Page(
                new Aspose.Html.Drawing.Size(
                    Aspose.Html.Drawing.Length.FromInches(8.5),
                    Aspose.Html.Drawing.Length.FromInches(11)),
                new Aspose.Html.Drawing.Margin(
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1),
                    Aspose.Html.Drawing.Length.FromInches(1)));

            options.PageSetup.AnyPage = page;

            var device = new Aspose.Html.Rendering.Xps.XpsDevice(options, outputPath);
            var renderer = new Aspose.Html.Rendering.EpubRenderer();

            renderer.Render(device, stream);

            stream.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}