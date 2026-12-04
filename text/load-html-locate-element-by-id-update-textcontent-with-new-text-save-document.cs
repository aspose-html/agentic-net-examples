// Load HTML, locate element by ID, update its TextContent with new text, and save the document.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><div id='myElement'>Old Text</div></body></html>";
            byte[] bytes = Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new MemoryStream(bytes))
            {
                using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
                {
                    var element = document.GetElementById("myElement");
                    if (element != null)
                    {
                        element.TextContent = "New Text";
                    }
                    document.Save("output.html");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}