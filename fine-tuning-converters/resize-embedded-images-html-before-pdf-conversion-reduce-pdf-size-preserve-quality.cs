// Resize embedded images in HTML before PDF conversion to reduce final PDF size while preserving quality.

using System;
using System.IO;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Define paths
            string htmlPath = "sample.html";
            string imagePath = "sample.jpg";
            string outputPath = "output.pdf";

            // Create a simple image if it does not exist
            if (!File.Exists(imagePath))
            {
                using (Bitmap bmp = new Bitmap(400, 400))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.LightGray);
                        g.DrawEllipse(Pens.Blue, 50, 50, 300, 300);
                    }
                    bmp.Save(imagePath, System.Drawing.Imaging.ImageFormat.Jpeg);
                }
            }

            // Create a minimal HTML file referencing the image
            if (!File.Exists(htmlPath))
            {
                string htmlContent = "<!DOCTYPE html><html><body><h1>Sample Image</h1><img src=\"sample.jpg\" alt=\"Sample\"/></body></html>";
                File.WriteAllText(htmlPath, htmlContent);
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Resize embedded images by setting width/height attributes
            Aspose.Html.Collections.HTMLCollection images = document.Images;
            for (int i = 0; i < images.Length; i++)
            {
                var img = images[i] as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    // Reduce dimensions to 200x200 pixels
                    img.SetAttribute("width", "200");
                    img.SetAttribute("height", "200");
                }
            }

            // Configure PDF save options
            var options = new Aspose.Html.Saving.PdfSaveOptions();
            options.HorizontalResolution = 96;
            options.VerticalResolution = 96;
            options.BackgroundColor = System.Drawing.Color.White;

            // Define page size (Letter) and zero margins
            var pageSize = new Aspose.Html.Drawing.Size(
                Aspose.Html.Drawing.Length.FromInches(8.5f),
                Aspose.Html.Drawing.Length.FromInches(11f));
            var pageMargin = new Aspose.Html.Drawing.Margin(0, 0, 0, 0);
            var page = new Aspose.Html.Drawing.Page(pageSize, pageMargin);
            options.PageSetup.AnyPage = page;

            // Convert HTML to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}