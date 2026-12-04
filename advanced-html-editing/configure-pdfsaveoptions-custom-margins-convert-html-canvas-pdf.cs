// Configure PdfSaveOptions with custom margins, then convert an HTML file containing canvas to PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Drawing;
using Aspose.Html.Saving;
using Aspose.Html.Dom.Canvas;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string sourcePath = "sample.html";
            string htmlContent = "<!DOCTYPE html><html><head><title>Canvas Sample</title></head><body></body></html>";
            File.WriteAllText(sourcePath, htmlContent);

            // Load HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);

            // Create canvas element and draw on it
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)100;
            document.Body.AppendChild(canvas);
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "red";
            context.FillRect(0, 0, 200, 100);

            // Configure PDF save options with custom margins
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Drawing.Margin margin = new Aspose.Html.Drawing.Margin(1, 1, 1, 1);
            Aspose.Html.Drawing.Size size = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5f),
                Aspose.Html.Drawing.Length.FromInches(11f));
            Aspose.Html.Drawing.Page page = new Aspose.Html.Drawing.Page(size, margin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            string savePath = "output.pdf";
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}