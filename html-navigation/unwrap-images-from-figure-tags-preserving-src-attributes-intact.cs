// Unwrap images from surrounding figure tags while preserving their src attributes intact.

using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<html><body><figure><img src='image1.png' alt='test'></figure></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                Aspose.Html.Collections.HTMLCollection figures = document.GetElementsByTagName("figure");

                // Iterate backwards because we will modify the DOM
                for (int i = figures.Length - 1; i >= 0; i--)
                {
                    Aspose.Html.Dom.Element figure = (Aspose.Html.Dom.Element)figures[i];
                    Aspose.Html.Collections.HTMLCollection imgs = figure.GetElementsByTagName("img");

                    if (imgs.Length > 0)
                    {
                        Aspose.Html.Dom.Element img = (Aspose.Html.Dom.Element)imgs[0];
                        Aspose.Html.Dom.Node parent = figure.ParentNode;

                        // Move the <img> before the <figure> and remove the <figure>
                        parent.InsertBefore(img, figure);
                        parent.RemoveChild(figure);
                    }
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Images have been unwrapped and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}