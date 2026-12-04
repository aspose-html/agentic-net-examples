// Use Unit.GetValue to obtain point values from pixel counts for precise border thickness.

using System;

class Program
{
    static void Main()
    {
        try
        {
            double borderPixels = 5.0;
            var unit = Aspose.Html.Drawing.Unit.FromPixels(borderPixels);
            double borderPoints = unit.GetValue(Aspose.Html.Drawing.UnitType.Pt);

            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"utf-8\"></head><body></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var canvas = (Aspose.Html.HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)100;
            canvas.Style.Border = $"{borderPoints:F2}pt solid red";

            document.Body.AppendChild(canvas);

            string outputPath = "output.html";
            document.Save(outputPath);

            Console.WriteLine($"Canvas with border saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}