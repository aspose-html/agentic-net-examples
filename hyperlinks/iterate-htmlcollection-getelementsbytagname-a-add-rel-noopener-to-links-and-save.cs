// Iterate over HTMLCollection returned by GetElementsByTagName('a'), add rel='noopener' attribute to each link, and save.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<html><body><a href=\"https://example.com\">Example</a><a href=\"https://test.com\">Test</a></body></html>";
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank"))
            {
                Aspose.Html.Collections.HTMLCollection links = document.GetElementsByTagName("a");
                for (int i = 0; i < links.Length; i++)
                {
                    Aspose.Html.Dom.Element link = links[i] as Aspose.Html.Dom.Element;
                    if (link != null)
                    {
                        link.SetAttribute("rel", "noopener");
                    }
                }

                string outputPath = "output.html";
                document.Save(outputPath);
                Console.WriteLine($"Modified HTML saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}