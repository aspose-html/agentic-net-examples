// Load a markdown file, duplicate the first unordered list by cloning its items into a new list, append, and save.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom;
using Aspose.Html.Saving;
using Aspose.Html.Converters;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Input and output markdown file paths
            string inputPath = "sample.md";
            string outputPath = "output.md";

            // Create a minimal markdown file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleMarkdown = "# Sample Document\n\n- Item 1\n- Item 2\n- Item 3\n\nSome additional text.";
                File.WriteAllText(inputPath, sampleMarkdown);
            }

            // Convert markdown to HTMLDocument
            Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(inputPath);

            // Find the first unordered list (<ul>)
            Aspose.Html.HTMLElement firstUl = (Aspose.Html.HTMLElement)document.QuerySelector("ul");
            if (firstUl != null)
            {
                // Create a new <ul> element
                Aspose.Html.HTMLElement newUl = (Aspose.Html.HTMLElement)document.CreateElement("ul");

                // Clone each <li> from the original list and append to the new list
                Aspose.Html.Collections.HTMLCollection liCollection = firstUl.GetElementsByTagName("li");
                for (int i = 0; i < liCollection.Length; i++)
                {
                    Aspose.Html.HTMLElement li = (Aspose.Html.HTMLElement)liCollection[i];
                    Aspose.Html.HTMLElement clonedLi = (Aspose.Html.HTMLElement)li.CloneNode(true);
                    newUl.AppendChild(clonedLi);
                }

                // Insert the new list after the original list
                Aspose.Html.Dom.Node parent = firstUl.ParentNode;
                Aspose.Html.Dom.Node nextSibling = firstUl.NextSibling;
                if (nextSibling != null)
                {
                    parent.InsertBefore(newUl, nextSibling);
                }
                else
                {
                    parent.AppendChild(newUl);
                }
            }

            // Convert the modified HTMLDocument back to markdown and save
            Aspose.Html.Saving.MarkdownSaveOptions mdOptions = new Aspose.Html.Saving.MarkdownSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, mdOptions, outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}