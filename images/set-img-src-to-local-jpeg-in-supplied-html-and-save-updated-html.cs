// In supplied local HTML, set the src attribute of the <img> element to a local JPEG file using SetAttribute and save the updated HTML.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlPath = "input.html";
            string outputPath = "output.html";
            string newImagePath = "sample.jpg";

            // Create a minimal HTML file if it does not exist
            if (!System.IO.File.Exists(htmlPath))
            {
                string sampleHtml = "<html><body><img></img></body></html>";
                System.IO.File.WriteAllText(htmlPath, sampleHtml);
            }

            // Create a dummy JPEG file (optional, just to have the file present)
            if (!System.IO.File.Exists(newImagePath))
            {
                System.IO.File.WriteAllBytes(newImagePath, new byte[0]);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imgElement = (Aspose.Html.Dom.Element)images[i];
                    imgElement.SetAttribute("src", newImagePath);
                }

                document.Save(outputPath);
            }

            System.Console.WriteLine("Updated HTML saved to: " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}