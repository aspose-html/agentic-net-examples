// Insert a base tag with a specified URL to resolve relative links correctly.

using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";
            string baseUrl = "https://example.com/";

            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath,
                    "<html><head></head><body><img src=\"images/pic.png\"/></body></html>");
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            {
                // Create <base href="..."> element
                Aspose.Html.Dom.Element baseElement = (Aspose.Html.Dom.Element)document.CreateElement("base");
                baseElement.SetAttribute("href", baseUrl);

                // Find <head> element
                Aspose.Html.Collections.HTMLCollection heads = document.GetElementsByTagName("head");
                if (heads.Length > 0)
                {
                    Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)heads[0];
                    // Insert <base> as the first child of <head>
                    head.InsertBefore(baseElement, head.FirstChild);
                }
                else
                {
                    // If <head> does not exist, create it and append <base>
                    Aspose.Html.Dom.Element head = (Aspose.Html.Dom.Element)document.CreateElement("head");
                    document.DocumentElement.AppendChild(head);
                    head.AppendChild(baseElement);
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Base tag inserted and document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}