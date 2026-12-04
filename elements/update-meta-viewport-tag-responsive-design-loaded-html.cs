// Update the meta viewport tag for responsive design in a loaded HTML file and save as viewportUpdated.html.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta name=\"viewport\" content=\"initial\"></head><body>Hello World</body></html>";
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(htmlContent);
            using (var inputStream = new System.IO.MemoryStream(bytes))
            using (var document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
            {
                var metaElements = document.GetElementsByTagName("meta");
                foreach (Aspose.Html.Dom.Element meta in metaElements)
                {
                    if (meta.GetAttribute("name") == "viewport")
                    {
                        meta.SetAttribute("content", "width=device-width, initial-scale=1.0");
                    }
                }
                document.Save("viewportUpdated.html");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}