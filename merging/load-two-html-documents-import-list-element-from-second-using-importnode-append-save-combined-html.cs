// Load two HTML documents, import a list element from the second using ImportNode(node, true), append it, and save the combined HTML.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample HTML contents
            string html1 = "<html><head><title>Doc1</title></head><body><p>First document</p></body></html>";
            string html2 = "<html><head><title>Doc2</title></head><body><ul><li>Item1</li><li>Item2</li></ul></body></html>";

            // Load first document (not used further, but shown for completeness)
            byte[] bytes1 = Encoding.UTF8.GetBytes(html1);
            using (MemoryStream stream1 = new MemoryStream(bytes1))
            using (Aspose.Html.HTMLDocument sourceDocument1 = new Aspose.Html.HTMLDocument(stream1, "about:blank"))
            {
                // Load second document containing the list
                byte[] bytes2 = Encoding.UTF8.GetBytes(html2);
                using (MemoryStream stream2 = new MemoryStream(bytes2))
                using (Aspose.Html.HTMLDocument sourceDocument2 = new Aspose.Html.HTMLDocument(stream2, "about:blank"))
                {
                    // Create combined document
                    Aspose.Html.HTMLDocument combinedDocument = new Aspose.Html.HTMLDocument();
                    Aspose.Html.HTMLElement combinedBody = (Aspose.Html.HTMLElement)combinedDocument.Body;

                    // Find the list element in the second document
                    Aspose.Html.HTMLElement listElement = (Aspose.Html.HTMLElement)sourceDocument2.GetElementsByTagName("ul")[0];

                    // Import the list node into the combined document
                    Aspose.Html.Dom.Node importedNode = combinedDocument.ImportNode(listElement, true);

                    // Append the imported list to the combined document's body
                    combinedBody.AppendChild(importedNode);

                    // Save the combined HTML
                    string outputPath = "combined.html";
                    combinedDocument.Save(outputPath);
                }
            }

            Console.WriteLine("Combined HTML saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}