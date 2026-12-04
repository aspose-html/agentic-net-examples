// Load an HTML file, add a new <h3> element with inline color #20B2AA, append to body, and save.

using System;

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.html";
                string outputPath = "output.html";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                var document = new Aspose.Html.HTMLDocument(inputPath);
                var body = (Aspose.Html.HTMLElement)document.GetElementsByTagName("body")[0];

                var h3 = (Aspose.Html.HTMLElement)document.CreateElement("h3");
                h3.TextContent = "New Header";
                h3.Style.Color = "#20B2AA";

                body.AppendChild(h3);
                document.Save(outputPath);

                Console.WriteLine("HTML file saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}