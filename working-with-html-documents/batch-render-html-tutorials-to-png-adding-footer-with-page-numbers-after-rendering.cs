// Batch render HTML tutorials to PNG images, adding a footer with page numbers after rendering.

using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents representing tutorials
            string[] htmlContents = new string[]
            {
                "<html><body><h1>Tutorial 1</h1><p>Content of tutorial 1.</p></body></html>",
                "<html><body><h1>Tutorial 2</h1><p>Content of tutorial 2.</p></body></html>",
                "<html><body><h1>Tutorial 3</h1><p>Content of tutorial 3.</p></body></html>"
            };

            // Directory for temporary files
            string tempDir = Path.Combine(Path.GetTempPath(), "AsposeHtmlBatch");
            Directory.CreateDirectory(tempDir);

            for (int i = 0; i < htmlContents.Length; i++)
            {
                // Prepare input HTML file
                string htmlPath = Path.Combine(tempDir, $"tutorial_{i + 1}.html");
                File.WriteAllText(htmlPath, htmlContents[i]);

                // Prepare output PNG file path
                string pngPath = Path.Combine(tempDir, $"tutorial_{i + 1}.png");

                // Set up image rendering options
                var imgOptions = new Aspose.Html.Rendering.Image.ImageRenderingOptions();
                imgOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(new Aspose.Html.Drawing.Size(800, 600));
                imgOptions.BackgroundColor = System.Drawing.Color.White;

                // Create image device for PNG output
                var imgDevice = new Aspose.Html.Rendering.Image.ImageDevice(imgOptions, pngPath);

                // Load HTML document
                var htmlDoc = new Aspose.Html.HTMLDocument(htmlPath);

                // Render HTML to PNG
                htmlDoc.RenderTo(imgDevice);

                // Add footer with page number using System.Drawing
                using (Bitmap bitmap = new Bitmap(pngPath))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        string footerText = $"Page {i + 1}";
                        using (Font font = new Font("Arial", 12, FontStyle.Regular, GraphicsUnit.Point))
                        {
                            SizeF textSize = graphics.MeasureString(footerText, font);
                            float x = (bitmap.Width - textSize.Width) / 2;
                            float y = bitmap.Height - textSize.Height - 10; // 10px margin from bottom
                            graphics.DrawString(footerText, font, Brushes.Black, new PointF(x, y));
                        }
                    }
                    // Overwrite the original PNG with the footer added
                    bitmap.Save(pngPath, ImageFormat.Png);
                }

                Console.WriteLine($"Rendered and saved: {pngPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}