// Locate paragraphs containing "Chapter" in page.html via XPath and write their text to chapters.txt.

class Program
{
    static void Main(string[] args)
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "chapters.txt";

            // Load the HTML document from file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Evaluate XPath to select <p> elements containing the word "Chapter"
            var result = document.Evaluate("//p[contains(., 'Chapter')]", document, null, Aspose.Html.Dom.XPath.XPathResultType.Any, null);

            var lines = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node = result.IterateNext();
            while (node != null)
            {
                var element = node as Aspose.Html.HTMLElement;
                if (element != null)
                {
                    lines.Add(element.TextContent);
                }
                node = result.IterateNext();
            }

            // Write the extracted paragraph texts to a text file
            System.IO.File.WriteAllLines(outputPath, lines);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}