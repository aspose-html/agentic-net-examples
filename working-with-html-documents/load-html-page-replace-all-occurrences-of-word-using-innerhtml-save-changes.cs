// Load an HTML page, replace all occurrences of a word using innerHTML, and save changes.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><p>Hello world! Hello again.</p></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var bodyElement = document.Body as Aspose.Html.HTMLElement;
                if (bodyElement != null)
                {
                    string inner = bodyElement.InnerHTML;
                    bodyElement.InnerHTML = inner.Replace("Hello", "Hi");
                }

                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}