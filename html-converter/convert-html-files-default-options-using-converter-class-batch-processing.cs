// Use the Converter class to convert HTML files with default options in a batch processing scenario.

namespace Example
{
    class Program
    {
        static void Main()
        {
            try
            {
                string inputFolder = "InputHtml";
                string outputFolder = "OutputImages";

                System.IO.Directory.CreateDirectory(inputFolder);
                System.IO.Directory.CreateDirectory(outputFolder);

                // Create a sample HTML file if the input folder is empty
                string[] initialFiles = System.IO.Directory.GetFiles(inputFolder, "*.html");
                if (initialFiles.Length == 0)
                {
                    string samplePath = System.IO.Path.Combine(inputFolder, "sample.html");
                    System.IO.File.WriteAllText(samplePath, "<html><body><h1>Hello World</h1></body></html>");
                }

                foreach (string htmlPath in System.IO.Directory.GetFiles(inputFolder, "*.html"))
                {
                    using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                    {
                        Aspose.Html.Saving.ImageSaveOptions options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Jpeg);
                        string outputPath = System.IO.Path.Combine(outputFolder, System.IO.Path.GetFileNameWithoutExtension(htmlPath) + ".jpg");
                        Aspose.Html.Converters.Converter.ConvertHTML(document, options, outputPath);
                    }
                }

                System.Console.WriteLine("Batch conversion completed successfully.");
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}