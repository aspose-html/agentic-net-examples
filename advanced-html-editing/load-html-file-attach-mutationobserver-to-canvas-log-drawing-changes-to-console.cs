// Load an HTML file, attach a MutationObserver to the canvas, and log drawing changes to console.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.Canvas;
using Aspose.Html.Dom.Mutations;
using Aspose.Html.Saving;
using Aspose.Html.Rendering.Image;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "output.jpg";

            // Create a minimal HTML file with a canvas if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = @"<!DOCTYPE html><html><head><title>Canvas Test</title></head><body><canvas id='myCanvas' width='200' height='200'></canvas></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the canvas element
            Aspose.Html.HTMLCanvasElement canvas = (Aspose.Html.HTMLCanvasElement)document.GetElementsByTagName("canvas")[0];

            // Set up a MutationObserver to log mutations
            Aspose.Html.Dom.Mutations.MutationObserver observer = new Aspose.Html.Dom.Mutations.MutationObserver(
                (IList<Aspose.Html.Dom.Mutations.MutationRecord> mutations, Aspose.Html.Dom.Mutations.MutationObserver obs) =>
                {
                    foreach (Aspose.Html.Dom.Mutations.MutationRecord record in mutations)
                    {
                        Console.WriteLine($"Mutation observed: Type = {record.Type}");
                    }
                });

            // Configure the observer to watch attribute changes and subtree modifications
            Aspose.Html.Dom.Mutations.MutationObserverInit config = new Aspose.Html.Dom.Mutations.MutationObserverInit
            {
                ChildList = true,
                Subtree = true,
                Attributes = true,
                CharacterData = true
            };

            // Start observing the document body
            observer.Observe(document.Body, config);

            // Get 2D rendering context and perform drawing
            Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D context = (Aspose.Html.Dom.Canvas.ICanvasRenderingContext2D)canvas.GetContext("2d");
            context.FillStyle = "#FF0000";
            context.FillRect(10, 10, 100, 100);

            // Modify an attribute to trigger a mutation event
            canvas.SetAttribute("data-drawn", "true");

            // Render the document (including the canvas) to a JPEG image
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            Aspose.Html.Rendering.Image.ImageDevice device = new Aspose.Html.Rendering.Image.ImageDevice(options, outputPath);
            document.RenderTo(device);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}