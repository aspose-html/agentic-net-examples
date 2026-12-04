// Create a new HTML document, set its language attribute to French, and save as UTF-8 HTML.

class Program
{
    static void Main()
    {
        try
        {
            // Create a new empty HTML document
            var document = new Aspose.Html.HTMLDocument();

            // Set the language attribute to French on the <html> element
            document.DocumentElement.SetAttribute("lang", "fr");

            // Define the output file path
            string outputPath = "output.html";

            // Save the document (UTF-8 is the default encoding)
            document.Save(outputPath);

            System.Console.WriteLine("HTML document saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine(ex.Message);
        }
    }
}