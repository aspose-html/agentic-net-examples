// Read the lang attribute from the html element and write its value to language.txt.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html lang=\"en\"><head><title>Sample</title></head><body>Hello World</body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                Aspose.Html.Dom.Element htmlElement = document.DocumentElement;
                string lang = htmlElement.GetAttribute("lang");
                File.WriteAllText("language.txt", lang ?? string.Empty);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}