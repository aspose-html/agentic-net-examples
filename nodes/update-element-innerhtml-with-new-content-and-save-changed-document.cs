// Update an element's InnerHTML with new content and save the changed document.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><div id=\"target\">Old content</div></body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var element = document.GetElementById("target");
                if (element != null)
                {
                    var htmlElement = element as Aspose.Html.HTMLElement;
                    if (htmlElement != null)
                    {
                        htmlElement.InnerHTML = "New <b>content</b>";
                    }
                }
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine("Document saved to " + outputPath);
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}