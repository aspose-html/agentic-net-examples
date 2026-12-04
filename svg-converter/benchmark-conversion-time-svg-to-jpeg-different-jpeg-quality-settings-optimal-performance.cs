// Benchmark conversion time for SVG to JPEG with different JPEG quality settings to find optimal performance.

using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample SVG file
            string svgPath = "sample.svg";
            if (!File.Exists(svgPath))
            {
                string svgContent = @"<svg width='200' height='200' xmlns='http://www.w3.org/2000/svg'>
  <rect width='200' height='200' fill='lightblue'/>
  <circle cx='100' cy='100' r='80' fill='orange'/>
</svg>";
                File.WriteAllText(svgPath, svgContent);
            }

            // Output paths
            string highOutputPath = "high_res.jpg";
            string lowOutputPath = "low_res.jpg";

            // High resolution options (simulating higher quality)
            Aspose.Html.Saving.ImageSaveOptions highOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            highOptions.HorizontalResolution = 300;
            highOptions.VerticalResolution = 300;

            // Low resolution options (simulating lower quality)
            Aspose.Html.Saving.ImageSaveOptions lowOptions = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            lowOptions.HorizontalResolution = 72;
            lowOptions.VerticalResolution = 72;

            // Benchmark high resolution conversion
            Stopwatch swHigh = Stopwatch.StartNew();
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, highOptions, highOutputPath);
            swHigh.Stop();

            // Benchmark low resolution conversion
            Stopwatch swLow = Stopwatch.StartNew();
            Aspose.Html.Converters.Converter.ConvertSVG(svgPath, lowOptions, lowOutputPath);
            swLow.Stop();

            // File sizes
            long highSize = new FileInfo(highOutputPath).Length;
            long lowSize = new FileInfo(lowOutputPath).Length;

            // Output results
            Console.WriteLine($"High resolution conversion time: {swHigh.ElapsedMilliseconds} ms");
            Console.WriteLine($"Low resolution conversion time: {swLow.ElapsedMilliseconds} ms");
            Console.WriteLine($"High resolution file size: {highSize} bytes");
            Console.WriteLine($"Low resolution file size: {lowSize} bytes");

            if (highSize > lowSize)
            {
                Console.WriteLine("High resolution JPEG is larger than low resolution JPEG.");
                Console.WriteLine("Consider using lower resolution for better performance and smaller size.");
            }
            else
            {
                Console.WriteLine("Low resolution JPEG is larger or equal in size to high resolution JPEG.");
                Console.WriteLine("Resolution settings may need adjustment.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred:");
            Console.WriteLine(ex.Message);
        }
    }
}