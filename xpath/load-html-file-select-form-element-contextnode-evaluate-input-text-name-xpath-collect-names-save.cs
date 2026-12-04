// Load an HTML file, select a form element as contextNode, evaluate ".//input[@type='text']/@name" XPath, collect names, and save.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><body><form id=\"myForm\"><input type=\"text\" name=\"firstName\"/><input type=\"text\" name=\"lastName\"/><input type=\"password\" name=\"pwd\"/></form></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the first <form> element to use as the context node
            Aspose.Html.Collections.HTMLCollection forms = document.GetElementsByTagName("form");
            if (forms.Length == 0)
            {
                System.Console.WriteLine("No <form> element found in the document.");
                return;
            }
            Aspose.Html.Dom.Element formElement = (Aspose.Html.Dom.Element)forms[0];

            // Evaluate XPath to select name attributes of text inputs
            string xpath = ".//input[@type='text']/@name";
            Aspose.Html.Dom.XPath.IXPathResult xpathResult = document.Evaluate(
                xpath,
                formElement,
                null,
                Aspose.Html.Dom.XPath.XPathResultType.UnorderedNodeIterator,
                null);

            // Collect the attribute values
            System.Collections.Generic.List<string> inputNames = new System.Collections.Generic.List<string>();
            Aspose.Html.Dom.Node node;
            while ((node = xpathResult.IterateNext()) != null)
            {
                Aspose.Html.Dom.Attr attr = node as Aspose.Html.Dom.Attr;
                if (attr != null)
                {
                    inputNames.Add(attr.Value);
                }
            }

            // Output the collected names
            System.Console.WriteLine("Collected input names:");
            foreach (string name in inputNames)
            {
                System.Console.WriteLine(name);
            }

            // Save the (unchanged) document to a new file
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}