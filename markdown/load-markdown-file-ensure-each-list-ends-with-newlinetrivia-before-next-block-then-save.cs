// Load a markdown file, ensure each list ends with NewLineTrivia before the next block, then save.

class Program
{
    static void Main()
    {
        try
        {
            string markdownPath = "sample.md";
            string outputPath = "output.md";

            // Create a sample markdown file if it does not exist
            if (!System.IO.File.Exists(markdownPath))
            {
                string sampleContent = "# Sample\n\n- Item 1\n- Item 2\n\nParagraph after list.";
                System.IO.File.WriteAllText(markdownPath, sampleContent);
            }

            // Convert markdown file to an HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(markdownPath);

            // Ensure each list ends with a newline before the next block
            Aspose.Html.Collections.NodeList listNodes = document.QuerySelectorAll("ul, ol");
            for (int i = 0; i < listNodes.Length; i++)
            {
                Aspose.Html.Dom.Node listNode = listNodes[i] as Aspose.Html.Dom.Node;
                if (listNode != null)
                {
                    Aspose.Html.Dom.Node nextSibling = listNode.NextSibling;
                    bool needNewline = true;

                    if (nextSibling != null && nextSibling.NodeType == Aspose.Html.Dom.Node.TEXT_NODE)
                    {
                        string text = nextSibling.TextContent;
                        if (!string.IsNullOrEmpty(text) && text.Contains("\n"))
                        {
                            needNewline = false;
                        }
                    }

                    if (needNewline)
                    {
                        Aspose.Html.Dom.Text newlineText = document.CreateTextNode("\n");
                        if (nextSibling != null)
                        {
                            listNode.ParentNode.InsertBefore(newlineText, nextSibling);
                        }
                        else
                        {
                            listNode.ParentNode.AppendChild(newlineText);
                        }
                    }
                }
            }

            // Save the modified document back to markdown
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);

            System.Console.WriteLine("Conversion completed. Markdown saved at " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}