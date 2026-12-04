// Configure PdfSaveOptions to embed XMP metadata, then convert a canvas‑rich HTML document to PDF.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Canvas PDF</title></head><body></body></html>";
            string baseUri = "about:blank";

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)500;
            canvas.Height = (ulong)300;
            document.Body.AppendChild(canvas);

            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");

            Aspose.Html.Dom.Canvas.ICanvasGradient gradient = context.CreateLinearGradient(0, 0, (double)canvas.Width, 0);
            gradient.AddColorStop(0, "#FF0000");
            gradient.AddColorStop(1, "#0000FF");
            context.FillStyle = gradient;
            context.FillRect(0, 0, (double)canvas.Width, (double)canvas.Height);
            context.FillStyle = "#FFFFFF";
            context.FillText("Hello Canvas", 10, 150, 400);

            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            // XMP metadata embedding is not directly supported; using DocumentInfo as an example
            options.DocumentInfo.Title = "Canvas PDF Document";
            options.JpegQuality = 90;

            string outputPath = "canvas_output.pdf";

            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
            Console.WriteLine("PDF saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}