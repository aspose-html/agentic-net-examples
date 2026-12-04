// Test SVG to XPS conversion quickly by sending the file to the online converter endpoint.

using System;
using System.IO;
using System.Net.Sockets;
using Aspose.Html.Converters;
using Aspose.Html.Dom.Svg;
using Aspose.Html.Saving;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Prepare sample SVG file
            string sourcePath = "sample.svg";
            if (!File.Exists(sourcePath))
            {
                string svgContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<svg width=""200"" height=""200"" xmlns=""http://www.w3.org/2000/svg"">
  <rect width=""200"" height=""200"" fill=""lightblue""/>
  <circle cx=""100"" cy=""100"" r=""80"" fill=""orange""/>
</svg>";
                File.WriteAllText(sourcePath, svgContent);
            }

            // Define output XPS path
            string outputPath = "output.xps";

            // Convert SVG to XPS
            XpsSaveOptions options = new XpsSaveOptions();
            Aspose.Html.Converters.Converter.ConvertSVG(sourcePath, options, outputPath);

            // Read the generated XPS file
            byte[] payload = File.ReadAllBytes(outputPath);

            // Send the XPS file to an online converter endpoint (example host and port)
            using (TcpClient client = new TcpClient("localhost", 8080))
            using (NetworkStream networkStream = client.GetStream())
            {
                networkStream.Write(payload, 0, payload.Length);
                networkStream.Flush();
            }

            Console.WriteLine("SVG successfully converted to XPS and sent to the endpoint.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}