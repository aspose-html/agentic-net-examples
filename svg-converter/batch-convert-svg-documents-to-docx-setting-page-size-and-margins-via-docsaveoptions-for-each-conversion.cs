// Batch convert SVG documents to DOCX, setting page size and margins via DocSaveOptions for each conversion.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputDocs";

            if (!Directory.Exists(outputFolder))
                Directory.CreateDirectory(outputFolder);

            string[] svgFiles = Directory.GetFiles(inputFolder, "*.svg", SearchOption.TopDirectoryOnly);

            foreach (string svgPath in svgFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(svgPath);
                string docxPath = Path.Combine(outputFolder, fileName + ".docx");

                var options = new Aspose.Html.Saving.DocSaveOptions();
                options.DocumentFormat = Aspose.Html.Rendering.Doc.DocumentFormat.DOCX;

                var page = new Aspose.Html.Drawing.Page();

                var width = Aspose.Html.Drawing.Unit.FromInches(8.5);
                var height = Aspose.Html.Drawing.Unit.FromInches(11);
                page.Size = new Aspose.Html.Drawing.Size(width, height);

                var marginLength = Aspose.Html.Drawing.Unit.FromInches(1);
                page.Margin = new Aspose.Html.Drawing.Margin(marginLength);

                options.PageSetup.AnyPage = page;

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, docxPath);
                Console.WriteLine($"Converted '{svgPath}' to '{docxPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}