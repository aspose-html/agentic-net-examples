// Load an HTML file, if text is empty, add a <div> with text "Body is empty", and save.

using System;

public class Program
{
    public static void Main()
    {
        try
        {
            // Define input and output file paths
            string inputPath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<html><head><title>Sample</title></head><body></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the file
            var document = new Aspose.Html.HTMLDocument(inputPath);

            // Access the body element
            var body = document.Body;

            // Check if the body text is empty
            string content = body.TextContent;
            if (System.String.IsNullOrEmpty(content))
            {
                // Create a new <div> element with the required text
                var div = document.CreateElement("div");
                div.TextContent = "Body is empty";
                body.AppendChild(div);
            }

            // Save the modified document to the output file
            document.Save(outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}