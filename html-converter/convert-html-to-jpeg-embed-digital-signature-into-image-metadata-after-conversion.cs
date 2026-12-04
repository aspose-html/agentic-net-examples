// Convert HTML to JPEG and embed a digital signature into the image metadata after conversion.

using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Serialization;

class Program
{
    static void Main()
    {
        try
        {
            // Define input HTML and output JPEG paths
            string htmlPath = "sample.html";
            string jpegPath = "output.jpg";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Hello World</h1></body></html>");
            }

            // Load the HTML document
            var document = new Aspose.Html.HTMLDocument(htmlPath);

            // Configure image save options for JPEG
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
            options.HorizontalResolution = 300;
            options.VerticalResolution = 300;

            // Convert HTML to JPEG
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, jpegPath);

            // Embed a digital signature into JPEG metadata
            string signature = "SignedBy=MyApp";

            using (var image = Image.FromFile(jpegPath))
            {
                // Create a PropertyItem for UserComment (0x9286)
                var prop = (PropertyItem)FormatterServices.GetUninitializedObject(typeof(PropertyItem));
                prop.Id = 0x9286; // UserComment tag
                prop.Type = 2; // ASCII
                byte[] valueBytes = Encoding.ASCII.GetBytes(signature + '\0');
                prop.Value = valueBytes;
                prop.Len = valueBytes.Length;

                image.SetPropertyItem(prop);
                image.Save(jpegPath, ImageFormat.Jpeg);
            }

            Console.WriteLine("HTML converted to JPEG and signed successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}