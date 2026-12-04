// Load source.html, update 'alt' attribute of first 'img' element to 'Sample image', and save as result21.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><body><img src=\"image.png\" /></body></html>");
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
            if (images.Length > 0)
            {
                Aspose.Html.HTMLImageElement img = images[0] as Aspose.Html.HTMLImageElement;
                if (img != null)
                {
                    img.SetAttribute("alt", "Sample image");
                }
            }

            document.Save("result21.html");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}