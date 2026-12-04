// Set PixelsPerInch to 96 globally and verify conversion accuracy across multiple document types.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                const double ppi = 96.0;
                double[] pixelValues = { 96, 192, 300 };
                foreach (double pixels in pixelValues)
                {
                    double millimeters = (pixels / ppi) * 25.4;
                    Console.WriteLine($"Pixel: {pixels} = {millimeters:F2} mm");
                }

                string htmlContent = "<html><body><h1>Hello World</h1></body></html>";
                Aspose.Html.Url baseUri = new Aspose.Html.Url("about:blank");
                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);

                // Convert to PDF with 96 DPI
                Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
                pdfOptions.HorizontalResolution = 96;
                pdfOptions.VerticalResolution = 96;
                string pdfPath = "output.pdf";
                Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, pdfPath);
                Console.WriteLine($"Converted HTML to PDF at {pdfPath} with 96 DPI.");

                // Convert to JPEG image with 96 DPI
                Aspose.Html.Saving.ImageSaveOptions imgOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                imgOptions.HorizontalResolution = 96;
                imgOptions.VerticalResolution = 96;

                double widthPixels = 800;
                double heightPixels = 600;
                double widthMillimeters = (widthPixels / ppi) * 25.4;
                double heightMillimeters = (heightPixels / ppi) * 25.4;
                imgOptions.PageSetup.AnyPage = new Aspose.Html.Drawing.Page(
                    new Aspose.Html.Drawing.Size(
                        Aspose.Html.Drawing.Length.FromMillimeters(widthMillimeters),
                        Aspose.Html.Drawing.Length.FromMillimeters(heightMillimeters)));

                string imgPath = "output.jpg";
                Aspose.Html.Converters.Converter.ConvertHTML(document, imgOptions, imgPath);
                Console.WriteLine($"Converted HTML to JPEG at {imgPath} with 96 DPI.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}