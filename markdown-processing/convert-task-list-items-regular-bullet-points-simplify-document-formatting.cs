// Convert task list items to regular bullet points to simplify document formatting.

using System;
using System.IO;
using System.Text;
using Aspose.Html.Converters;
using Aspose.Html.Dom;
using Aspose.Html.Collections;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown with task list items
            string markdown = "- [ ] Task 1\n- [x] Task 2\n- Normal item";

            // Convert markdown to HTMLDocument
            using (MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(markdown)))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Find all checkbox inputs inside list items and remove them
                Aspose.Html.Collections.NodeList inputs = document.QuerySelectorAll("li input[type=checkbox]");
                for (int i = 0; i < inputs.Length; i++)
                {
                    Element input = inputs[i] as Element;
                    if (input != null && input.ParentNode != null)
                    {
                        input.ParentNode.RemoveChild(input);
                    }
                }

                // Output the resulting HTML
                Console.WriteLine(document.DocumentElement.OuterHTML);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}