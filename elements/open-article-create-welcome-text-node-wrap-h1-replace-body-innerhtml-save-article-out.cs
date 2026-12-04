// Open article.html, create a text node 'Welcome', wrap in h1, replace body innerHTML, and save article_out.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "article.html";
            string outputPath = "article_out.html";

            // Create a minimal sample file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                System.IO.File.WriteAllText(inputPath, "<html><head><title>Sample</title></head><body></body></html>");
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);
            Aspose.Html.HTMLElement body = document.Body;

            // Clear existing content
            body.InnerHTML = "";

            // Create <h1>Welcome</h1>
            Aspose.Html.HTMLHeadingElement h1 = (Aspose.Html.HTMLHeadingElement)document.CreateElement("h1");
            Aspose.Html.Dom.Text textNode = document.CreateTextNode("Welcome");
            h1.AppendChild(textNode);
            body.AppendChild(h1);

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}