// Open catalog.html, create a document fragment with three li items, insert before ul, and save fragmented.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "catalog.html";
            string outputPath = "fragmented.html";

            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the first <ul> element
            Aspose.Html.Collections.HTMLCollection uls = document.GetElementsByTagName("ul");
            if (uls.Length == 0)
                throw new InvalidOperationException("No <ul> element found in the document.");

            var ul = (Aspose.Html.HTMLElement)uls[0];

            // Create a document fragment
            var fragment = document.CreateDocumentFragment();

            // Add three <li> items to the fragment
            string[] items = new string[] { "Item 1", "Item 2", "Item 3" };
            foreach (var item in items)
            {
                var li = (Aspose.Html.HTMLElement)document.CreateElement("li");
                var textNode = document.CreateTextNode(item);
                li.AppendChild(textNode);
                fragment.AppendChild(li);
            }

            // Insert the fragment before the <ul>
            ul.ParentNode.InsertBefore(fragment, ul);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}