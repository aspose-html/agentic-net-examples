// Convert an SVG file to PDF with custom margins via PageSetup and save the PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputSvg";
            string outputFolder = "OutputPdf";

            if (!System.IO.Directory.Exists(inputFolder))
                System.IO.Directory.CreateDirectory(inputFolder);
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);

            // Create a sample SVG if none exist
            string[] existingSvgs = System.IO.Directory.GetFiles(inputFolder, "*.svg", System.IO.SearchOption.TopDirectoryOnly);
            if (existingSvgs.Length == 0)
            {
                string samplePath = System.IO.Path.Combine(inputFolder, "sample.svg");
                string svgContent = "<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"200\" height=\"200\"><rect width=\"200\" height=\"200\" fill=\"lightblue\"/></svg>";
                System.IO.File.WriteAllText(samplePath, svgContent);
            }

            string[] svgFiles = System.IO.Directory.GetFiles(inputFolder, "*.svg", System.IO.SearchOption.TopDirectoryOnly);
            foreach (string svgPath in svgFiles)
            {
                string fileName = System.IO.Path.GetFileNameWithoutExtension(svgPath);
                string pdfPath = System.IO.Path.Combine(outputFolder, fileName + ".pdf");

                Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
                Aspose.Html.Drawing.Length marginLength = Aspose.Html.Drawing.Unit.FromInches(0.2);
                options.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(options.PageSetup.AnyPage.Size, new Aspose.Html.Drawing.Margin(marginLength));

                Aspose.Html.Converters.Converter.ConvertSVG(svgPath, options, pdfPath);
                Console.WriteLine($"Converted '{svgPath}' to '{pdfPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}