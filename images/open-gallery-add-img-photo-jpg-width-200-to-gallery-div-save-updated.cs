// Open gallery.html, add an img with src 'photo.jpg' and width '200' to div id 'gallery', and save gallery_updated.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string htmlPath = "gallery.html";
            string outputPath = "gallery_updated.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Gallery</title></head><body><div id=\"gallery\"></div></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Load the existing HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath);

            // Locate the target <div id="gallery">
            Aspose.Html.Dom.Element galleryDiv = document.QuerySelector("#gallery");

            // Create a new <img> element
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)document.CreateElement("img");
            img.Src = "photo.jpg";
            img.Width = 200;

            // Append the image to the gallery div
            galleryDiv.AppendChild(img);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}