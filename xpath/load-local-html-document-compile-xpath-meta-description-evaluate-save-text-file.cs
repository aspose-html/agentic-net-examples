// Load a local HTML document, compile an XPath that returns the meta description content, evaluate it, and save the description text to a file.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Dom;
using Aspose.Html.Dom.XPath;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "description.txt";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string sampleHtml = @"<!DOCTYPE html>
<html>
<head>
    <meta name=""description"" content=""This is a sample description."">
    <title>Sample</title>
</head>
<body>
    <p>Hello, world!</p>
</body>
</html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from the local file
            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                // Compile the XPath expression to select the meta description content attribute
                IXPathExpression expression = document.CreateExpression("//meta[@name='description']/@content", null);

                // Evaluate the expression, expecting a string result
                IXPathResult xpathResult = expression.Evaluate(document, XPathResultType.String, null);

                // Retrieve the description text
                string description = xpathResult.StringValue ?? string.Empty;

                // Save the description to a text file
                File.WriteAllText(outputPath, description);
            }

            Console.WriteLine("Meta description extracted and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}