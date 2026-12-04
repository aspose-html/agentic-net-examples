// Load an HTML file, find images whose alt contains only whitespace, clear the alt attribute, and save.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Test</title></head><body><img src='image.png' alt='   '/><img src='image2.png' alt='Description'></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                foreach (Aspose.Html.Dom.Element node in images)
                {
                    Aspose.Html.HTMLImageElement img = node as Aspose.Html.HTMLImageElement;
                    if (img != null)
                    {
                        string alt = img.GetAttribute("alt");
                        if (string.IsNullOrWhiteSpace(alt))
                        {
                            string autoAlt = "";
                            img.SetAttribute("alt", autoAlt);
                        }
                    }
                }

                document.Save(outputPath);
                System.Console.WriteLine("Processing completed. Output saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}