// Load HTML, set inline text-transform uppercase on title element, then save HTML.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample Title</title></head><body><p>Hello World</p></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                Aspose.Html.HTMLElement title = (Aspose.Html.HTMLElement)document.GetElementsByTagName("title")[0];
                title.SetAttribute("style", "text-transform: uppercase;");
                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine("HTML saved to " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}