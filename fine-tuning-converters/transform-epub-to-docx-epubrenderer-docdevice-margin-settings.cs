// Transform an EPUB file into DOCX using EpubRenderer and DocDevice with custom margin settings.

using System;
using System.IO;
using Aspose.Html.Rendering;
using Aspose.Html.Rendering.Doc;
using Aspose.Html.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.epub";
            string outputPath = "output.docx";

            using (FileStream stream = File.OpenRead(sourcePath))
            using (EpubRenderer renderer = new EpubRenderer())
            {
                // Create rendering options with custom page size and margins
                DocRenderingOptions options = new DocRenderingOptions();

                // Page size: 8.5 x 11 inches
                Size pageSize = new Size(
                    Length.FromInches(8.5),
                    Length.FromInches(11));

                // Margins: 1 inch on each side
                Margin margins = new Margin(
                    Length.FromInches(1),
                    Length.FromInches(1),
                    Length.FromInches(1),
                    Length.FromInches(1));

                Page page = new Page(pageSize, margins);
                options.PageSetup.AnyPage = page;

                using (DocDevice device = new DocDevice(options, outputPath))
                {
                    renderer.Render(device, stream);
                }
            }

            Console.WriteLine("EPUB converted to DOCX successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}