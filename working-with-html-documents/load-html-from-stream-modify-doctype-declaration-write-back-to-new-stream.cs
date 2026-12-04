// Load HTML from a stream, modify its DOCTYPE declaration, and write back to a new stream.

using System;

namespace AsposeHtmlExample
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputPath = "input.html";
                string outputPath = "output.html";
                string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><p>Hello</p></body></html>";

                if (!System.IO.File.Exists(inputPath))
                {
                    System.IO.File.WriteAllText(inputPath, htmlContent);
                }

                using (System.IO.Stream inputStream = System.IO.File.OpenRead(inputPath))
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputStream, "about:blank"))
                {
                    // Create a new DOCTYPE
                    var newDoctype = document.CreateDocumentType(
                        "html",
                        "-//W3C//DTD XHTML 1.0 Transitional//EN",
                        "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd",
                        "");

                    if (document.Doctype != null)
                    {
                        document.ReplaceChild(newDoctype, document.Doctype);
                    }
                    else
                    {
                        document.AppendChild(newDoctype);
                    }

                    // Save modified HTML to a file
                    document.Save(outputPath);
                }

                // Read the saved file into a new memory stream
                using (System.IO.Stream outFile = System.IO.File.OpenRead(outputPath))
                using (System.IO.MemoryStream outputStream = new System.IO.MemoryStream())
                {
                    outFile.CopyTo(outputStream);
                    outputStream.Position = 0;
                    System.Console.WriteLine($"Output stream length: {outputStream.Length} bytes");
                }
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}