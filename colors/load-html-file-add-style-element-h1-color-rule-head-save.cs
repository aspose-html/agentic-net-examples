// Load an HTML file, add a <style> element with rule "h1 { color:#00FA9A }" to head, and save.

namespace AsposeHtmlExample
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
                    string sampleContent = "<!DOCTYPE html><html><head></head><body><h1>Sample</h1></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleContent);
                }

                Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
                Aspose.Html.Dom.Element head = System.Linq.Enumerable.First(document.GetElementsByTagName("head"));
                Aspose.Html.Dom.Element style = document.CreateElement("style");
                style.TextContent = "h1 { color:#00FA9A }";
                head.AppendChild(style);
                document.Save(outputPath);
                System.Console.WriteLine("Saved modified HTML to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}