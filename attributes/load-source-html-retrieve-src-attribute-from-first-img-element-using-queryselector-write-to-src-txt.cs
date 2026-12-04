// Load source.html, retrieve 'src' attribute from first 'img' element using QuerySelector and write to src.txt.

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "source.html";
                string outputPath = "src.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<html><body><img src=\"image.png\" /></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                var document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                if (images.Length > 0)
                {
                    Aspose.Html.HTMLImageElement imgElement = (Aspose.Html.HTMLImageElement)images[0];
                    string src = imgElement.GetAttribute("src");
                    System.IO.File.WriteAllText(outputPath, src ?? string.Empty);
                    System.Console.WriteLine($"Image src saved to {outputPath}");
                }
                else
                {
                    System.Console.WriteLine("No img element found.");
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}