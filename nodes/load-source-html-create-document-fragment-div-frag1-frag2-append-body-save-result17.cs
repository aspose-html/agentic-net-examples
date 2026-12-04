// Load source.html, create a document fragment containing two 'div' elements with IDs 'frag1' and 'frag2', append to body, and save as result17.html.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "source.html";
            string outputPath = "result17.html";

            // Create a minimal source file if it does not exist
            if (!File.Exists(inputPath))
            {
                File.WriteAllText(inputPath, "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>");
            }

            // Load the HTML document
            var doc = new Aspose.Html.HTMLDocument(inputPath);
            var body = doc.Body;

            // Create a document fragment
            var fragment = doc.CreateDocumentFragment();

            // Create first div element
            var div1 = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div1.SetAttribute("id", "frag1");

            // Create second div element
            var div2 = (Aspose.Html.HTMLElement)doc.CreateElement("div");
            div2.SetAttribute("id", "frag2");

            // Append divs to the fragment
            fragment.AppendChild(div1);
            fragment.AppendChild(div2);

            // Append the fragment to the body
            body.AppendChild(fragment);

            // Save the modified document
            doc.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}