// Batch convert a collection of SVG files to PDF, preserving vector fidelity for printing.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            string inputFolder = "InputSvgs";
            string outputFolder = "OutputPdfs";

            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Ensure at least one SVG file exists for demonstration
            string[] existingSvgs = System.IO.Directory.GetFiles(inputFolder, "*.svg", System.IO.SearchOption.TopDirectoryOnly);
            if (existingSvgs.Length == 0)
            {
                string sampleSvgPath = System.IO.Path.Combine(inputFolder, "sample.svg");
                string sampleSvgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"blue\"/></svg>";
                System.IO.File.WriteAllText(sampleSvgPath, sampleSvgContent);
            }

            string[] svgFiles = System.IO.Directory.GetFiles(inputFolder, "*.svg", System.IO.SearchOption.TopDirectoryOnly);
            foreach (string svgPath in svgFiles)
            {
                string fileName = System.IO.Path.GetFileNameWithoutExtension(svgPath);
                string pdfPath = System.IO.Path.Combine(outputFolder, fileName + ".pdf");

                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(options.PageSetup.AnyPage.Size, new Aspose.Html.Drawing.Margin(0, 0, 0, 0));

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);
                System.Console.WriteLine($"Converted '{svgPath}' to '{pdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            System.Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}