// Use MutationObserver to detect canvas element changes, then trigger automatic PDF regeneration.

using System;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Rendering.Pdf;

class Program
{
    static void Main()
    {
        try
        {
            // Define output PDF paths
            string outputPath1 = "canvas_initial.pdf";
            string outputPath2 = "canvas_updated.pdf";

            // Create a new HTML document
            HTMLDocument document = new HTMLDocument();

            // Create a canvas element
            HTMLCanvasElement canvas = (HTMLCanvasElement)document.CreateElement("canvas");
            canvas.Width = (ulong)200;
            canvas.Height = (ulong)200;
            document.Body.AppendChild(canvas);

            // Get 2D rendering context and draw initial content
            ICanvasRenderingContext2D context = (ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "red";
            context.FillRect(0, 0, 200, 200);

            // Add a script that sets up a MutationObserver on the canvas
            HTMLElement script = (HTMLElement)document.CreateElement("script");
            script.SetAttribute("type", "text/javascript");
            script.TextContent = @"
                var canvas = document.getElementsByTagName('canvas')[0];
                var observer = new MutationObserver(function(mutations) {
                    // In a real scenario, this could trigger server‑side PDF regeneration.
                    console.log('Canvas mutated');
                });
                observer.observe(canvas, { attributes: true, childList: true, subtree: true });
            ";
            document.Body.AppendChild(script);

            // Render the initial PDF
            using (PdfDevice device1 = new PdfDevice(outputPath1))
            {
                document.RenderTo(device1);
            }

            // Modify the canvas (simulating a change detected by MutationObserver)
            context.FillStyle = "blue";
            context.FillRect(0, 0, 200, 200);

            // Render the updated PDF
            using (PdfDevice device2 = new PdfDevice(outputPath2))
            {
                document.RenderTo(device2);
            }

            Console.WriteLine("PDF files generated successfully:");
            Console.WriteLine(outputPath1);
            Console.WriteLine(outputPath2);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}