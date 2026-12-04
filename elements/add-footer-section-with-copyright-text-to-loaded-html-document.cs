// Add a footer section with copyright text to a loaded HTML document and save as footerAdded.html.

using System;
using System.IO;
using System.Text;
using Aspose.Html;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string htmlContent = "<html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (MemoryStream inputStream = new MemoryStream(bytes))
            using (HTMLDocument document = new HTMLDocument(inputStream, "about:blank"))
            {
                HTMLElement footer = (HTMLElement)document.CreateElement("footer");
                footer.InnerHTML = "&copy; 2026 My Company";
                document.Body.AppendChild(footer);
                document.Save("footerAdded.html");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}