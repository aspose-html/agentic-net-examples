// Render an EPUB document to DOCX using EpubRenderer with default DocRenderingOptions and write the DOCX file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.epub";
            string outputPath = "output.docx";

            using (System.IO.Stream inputStream = System.IO.File.OpenRead(inputPath))
            {
                Aspose.Html.Rendering.Doc.DocRenderingOptions options = new Aspose.Html.Rendering.Doc.DocRenderingOptions();

                using (Aspose.Html.Rendering.Doc.DocDevice device = new Aspose.Html.Rendering.Doc.DocDevice(options, outputPath))
                {
                    Aspose.Html.Rendering.EpubRenderer renderer = new Aspose.Html.Rendering.EpubRenderer();
                    renderer.Render(device, inputStream);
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