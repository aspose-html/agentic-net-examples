// Append a disclaimer paragraph at the end of the file to inform readers of usage terms.

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello, Aspose.HTML!</h1></body></html>";
            string baseUri = "about:blank";
            var document = new Aspose.Html.HTMLDocument(htmlContent, baseUri);
            string outputPath = "sample_output.html";
            document.Save(outputPath);
            System.Console.WriteLine("HTML document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}

// Disclaimer: This example code is provided "as is" for educational purposes only.
// It may require a valid Aspose.HTML for .NET license to run without evaluation limitations.
// Users are responsible for complying with Aspose licensing terms and any applicable laws.