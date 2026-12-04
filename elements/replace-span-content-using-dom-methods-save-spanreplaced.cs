// Replace the content of a span element using DOM methods and save as spanReplaced.html.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><span id='target'>Old Content</span></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var elements = document.QuerySelectorAll("span");
                foreach (Aspose.Html.HTMLElement element in elements)
                {
                    element.InnerHTML = "New Content";
                }

                string outputPath = "spanReplaced.html";
                document.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}