// Create a TreeWalker starting at body, write each node's tag name to tags.txt.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Output file for tag names
            string outputPath = "tags.txt";

            // Create a new HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Get the body element
            var body = document.Body;

            // Create sample elements: <h1>Hello</h1> and <p>World</p>
            var h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            var txtH1 = document.CreateTextNode("Hello");
            h1.AppendChild(txtH1);

            var p = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            var txtP = document.CreateTextNode("World");
            p.AppendChild(txtP);

            // Append elements to the body
            body.AppendChild(h1);
            body.AppendChild(p);

            // Create a TreeWalker starting at the body element
            var walker = document.CreateTreeWalker(body);

            // Write each element's tag name to the output file
            using (var writer = new System.IO.StreamWriter(outputPath, false))
            {
                // Write the root (body) tag name
                if (walker.CurrentNode != null && walker.CurrentNode.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                {
                    var elem = (Aspose.Html.Dom.Element)walker.CurrentNode;
                    writer.WriteLine(elem.TagName);
                }

                // Walk through all descendant nodes
                Aspose.Html.Dom.Node nextNode;
                while ((nextNode = walker.NextNode()) != null)
                {
                    if (nextNode.NodeType == Aspose.Html.Dom.Node.ELEMENT_NODE)
                    {
                        var elem = (Aspose.Html.Dom.Element)nextNode;
                        writer.WriteLine(elem.TagName);
                    }
                }
            }

            Console.WriteLine($"Tag names have been written to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}