// Extract text from ".pricing table td" elements using document.QuerySelectorAll('.pricing table td') and save to pricing_details.txt.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string html = "<html><body><div class='pricing'><table><tr><td>Plan A</td><td>$10</td></tr><tr><td>Plan B</td><td>$20</td></tr></table></div></body></html>";
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, "about:blank"))
                {
                    Aspose.Html.Collections.NodeList nodes = document.QuerySelectorAll(".pricing table td");
                    var lines = new System.Collections.Generic.List<string>();
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        var element = nodes[i] as Aspose.Html.Dom.Element;
                        if (element != null)
                        {
                            string text = element.TextContent?.Trim();
                            if (!string.IsNullOrEmpty(text))
                            {
                                lines.Add(text);
                            }
                        }
                    }
                    System.IO.File.WriteAllLines("pricing_details.txt", lines);
                }
                System.Console.WriteLine("Extraction completed.");
            }
            catch (System.Exception ex)
            {
                System.Console.Error.WriteLine("Error: " + ex.Message);
            }
        }
    }
}