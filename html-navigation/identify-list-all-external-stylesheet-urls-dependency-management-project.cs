// Identify and list all external stylesheet URLs for dependency management in the project.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><head>" +
                                 "<link rel=\"stylesheet\" href=\"https://cdn.example.com/style.css\">" +
                                 "<link rel=\"stylesheet\" href=\"/local.css\">" +
                                 "<link rel=\"icon\" href=\"favicon.ico\">" +
                                 "</head><body></body></html>";

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection linkCollection = document.GetElementsByTagName("link");
                for (int i = 0; i < linkCollection.Length; i++)
                {
                    Aspose.Html.Dom.Node node = linkCollection[i];
                    Aspose.Html.HTMLElement element = node as Aspose.Html.HTMLElement;
                    if (element != null)
                    {
                        string rel = element.GetAttribute("rel");
                        if (rel != null && rel.Equals("stylesheet", System.StringComparison.OrdinalIgnoreCase))
                        {
                            string href = element.GetAttribute("href");
                            System.Console.WriteLine(href);
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.Error.WriteLine("Error: " + ex.Message);
        }
    }
}