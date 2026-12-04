// Load HTML, read DocumentElement.OuterHTML and write it to a plain text file for inspection.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "sample.html";
                string outputPath = "output.txt";

                if (!System.IO.File.Exists(inputPath))
                {
                    string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello, Aspose!</p></body></html>";
                    System.IO.File.WriteAllText(inputPath, sampleHtml);
                }

                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
                {
                    string html = document.DocumentElement.OuterHTML;
                    System.IO.File.WriteAllText(outputPath, html);
                }

                System.Console.WriteLine("OuterHTML saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}