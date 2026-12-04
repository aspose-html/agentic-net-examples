// Load a markdown file, prepend a new unordered list at the top using InsertBefore with the existing first node after creating node, then save.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "# Sample Title\n\nSome content.");
            }

            // Load markdown and convert to HTMLDocument
            var document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Create an unordered list with two items
            var ul = (Aspose.Html.HTMLElement)document.CreateElement("ul");

            var li1 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            li1.AppendChild(document.CreateTextNode("First item"));
            ul.AppendChild(li1);

            var li2 = (Aspose.Html.HTMLElement)document.CreateElement("li");
            li2.AppendChild(document.CreateTextNode("Second item"));
            ul.AppendChild(li2);

            // Insert the list at the top of the body
            var body = document.Body;
            var firstChild = body.FirstChild;
            if (firstChild != null)
                body.InsertBefore(ul, firstChild);
            else
                body.AppendChild(ul);

            // Save the modified document back to markdown
            var mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}