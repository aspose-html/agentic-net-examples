// Retrieve the value of the viewport meta tag to determine mobile rendering settings.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string html = "<!DOCTYPE html><html><head><meta name=\"viewport\" content=\"width=device-width, initial-scale=1.0\"></head><body></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection metas = document.GetElementsByTagName("meta");
                for (int i = 0; i < metas.Length; i++)
                {
                    Aspose.Html.HTMLElement meta = (Aspose.Html.HTMLElement)metas[i];
                    string name = meta.GetAttribute("name");
                    if (!string.IsNullOrEmpty(name) && name.Equals("viewport", StringComparison.OrdinalIgnoreCase))
                    {
                        string content = meta.GetAttribute("content");
                        Console.WriteLine("Viewport meta content: " + content);
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}