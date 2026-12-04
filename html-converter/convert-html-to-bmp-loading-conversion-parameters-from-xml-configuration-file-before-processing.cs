// Convert HTML to BMP by loading conversion parameters from an XML configuration file before processing.

using System;
using System.IO;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string inputPath = "sample.html";
            string outputPath = "output.bmp";
            string configPath = "config.xml";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, World!</h1></body></html>";
                File.WriteAllText(inputPath, htmlContent);
            }

            // Create a sample XML configuration if it does not exist
            if (!File.Exists(configPath))
            {
                XDocument defaultConfig = new XDocument(
                    new XElement("ConversionSettings",
                        new XElement("UseAntialiasing", "false"),
                        new XElement("HorizontalResolution", "96"),
                        new XElement("VerticalResolution", "96"),
                        new XElement("BackgroundColor", "Beige")
                    )
                );
                defaultConfig.Save(configPath);
            }

            // Load conversion parameters from XML
            XDocument configDoc = XDocument.Load(configPath);
            XElement root = configDoc.Element("ConversionSettings");
            bool useAntialiasing = bool.Parse(root.Element("UseAntialiasing").Value);
            int horizontalResolution = int.Parse(root.Element("HorizontalResolution").Value);
            int verticalResolution = int.Parse(root.Element("VerticalResolution").Value);
            string backgroundColorName = root.Element("BackgroundColor").Value;

            // Prepare ImageSaveOptions for BMP format
            Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Bmp);
            options.UseAntialiasing = useAntialiasing;
            options.HorizontalResolution = horizontalResolution;
            options.VerticalResolution = verticalResolution;
            options.BackgroundColor = System.Drawing.Color.FromName(backgroundColorName);

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Perform conversion
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            Console.WriteLine("Conversion completed successfully. Output saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}