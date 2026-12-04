// Load a local HTML document, create a DocumentFragment, add a heading and a paragraph, append to main, and write the main's HTML to a file.

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "output.html";

            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            var document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.Dom.DocumentFragment fragment = document.CreateDocumentFragment();

            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            Aspose.Html.Dom.Text txtH1 = document.CreateTextNode("Hello World");
            h1.AppendChild(txtH1);

            Aspose.Html.HTMLParagraphElement p = (Aspose.Html.HTMLParagraphElement)document.CreateElement("p");
            Aspose.Html.Dom.Text txtP = document.CreateTextNode("This is a paragraph.");
            p.AppendChild(txtP);

            fragment.AppendChild(h1);
            fragment.AppendChild(p);

            Aspose.Html.HTMLElement body = document.Body;
            body.AppendChild(fragment);

            document.Save(outputPath);
            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}