// Select all list items via QuerySelectorAll, prepend index number to TextContent, and save file.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string htmlContent = "<!DOCTYPE html><html><body><ul><li>Apple</li><li>Banana</li><li>Cherry</li></ul></body></html>";
                var document = new Aspose.Html.HTMLDocument(htmlContent, "about:blank");
                var nodes = document.QuerySelectorAll("li");
                for (int i = 0; i < nodes.Length; i++)
                {
                    var element = (Aspose.Html.Dom.Element)nodes[i];
                    element.TextContent = (i + 1).ToString() + ". " + element.TextContent;
                }
                string outputPath = "output.html";
                document.Save(outputPath);
                System.Console.WriteLine("Saved modified HTML to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine(ex.Message);
            }
        }
    }
}