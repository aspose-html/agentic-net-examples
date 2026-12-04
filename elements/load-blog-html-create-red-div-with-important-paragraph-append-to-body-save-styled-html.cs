// Load blog.html, create a div with style 'color:red' and innerHTML '<p>Important</p>', append to body, and save styled.html.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Ensure input file exists
            string inputPath = "blog.html";
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Blog</title></head><body><h1>Welcome</h1></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Get the <body> element
            Aspose.Html.Collections.HTMLCollection bodies = document.GetElementsByTagName("body");
            Aspose.Html.HTMLElement body = (Aspose.Html.HTMLElement)bodies[0];

            // Create a new <div> with style and inner HTML
            Aspose.Html.HTMLElement div = (Aspose.Html.HTMLElement)document.CreateElement("div");
            div.Style.Color = "red";
            div.InnerHTML = "<p>Important</p>";

            // Append the <div> to the body
            body.AppendChild(div);

            // Save the modified document
            string outputPath = "styled.html";
            document.Save(outputPath);

            System.Console.WriteLine("Document saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}