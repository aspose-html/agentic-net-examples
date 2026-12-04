// Collect all <img> elements with document.GetElementsByTagName('img') and write their src attributes to image_srcs.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a minimal HTML file with <img> elements
            string htmlPath = "sample.html";
            string htmlContent = "<html><body><img src=\"image1.png\"/><img src=\"image2.jpg\"/></body></html>";
            System.IO.File.WriteAllText(htmlPath, htmlContent);

            // Load the HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
            {
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");
                var srcList = new System.Collections.Generic.List<string>();

                foreach (Aspose.Html.Dom.Element img in images)
                {
                    string src = img.GetAttribute("src");
                    if (!string.IsNullOrEmpty(src))
                    {
                        srcList.Add(src);
                    }
                }

                // Write the src attributes to a text file
                string outputPath = "image_srcs.txt";
                System.IO.File.WriteAllLines(outputPath, srcList);
            }

            Console.WriteLine("Image src attributes have been written to image_srcs.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}