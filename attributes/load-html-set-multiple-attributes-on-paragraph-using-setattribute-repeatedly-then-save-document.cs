// Load HTML, set multiple attributes on a paragraph using SetAttribute repeatedly, then save the document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p id=\"mypara\">Hello World</p></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");

            var paragraph = document.GetElementById("mypara");
            if (paragraph != null)
            {
                paragraph.SetAttribute("class", "highlight");
                paragraph.SetAttribute("style", "color:red;");
                paragraph.SetAttribute("data-info", "example");
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}