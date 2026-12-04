// Batch process HTML files, apply a watermark div overlay, and save each modified file.

class Program
{
    static void Main()
    {
        try
        {
            // Define output directory
            string outputDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "output");
            System.IO.Directory.CreateDirectory(outputDir);

            // Input HTML files (create sample files if they do not exist)
            string[] inputs = new string[] { "sample1.html", "sample2.html" };
            string sampleContent = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";

            for (int i = 0; i < inputs.Length; i++)
            {
                if (!System.IO.File.Exists(inputs[i]))
                {
                    System.IO.File.WriteAllText(inputs[i], sampleContent);
                }
            }

            // Process each file
            for (int i = 0; i < inputs.Length; i++)
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputs[i]))
                {
                    // Create watermark div
                    Aspose.Html.Dom.Element div = document.CreateElement("div");
                    div.SetAttribute("style", "position:fixed;top:0;left:0;width:100%;height:100%;pointer-events:none;color:red;font-size:48px;opacity:0.3;display:flex;align-items:center;justify-content:center;");
                    div.TextContent = "Watermark";

                    // Append watermark to body
                    document.Body.AppendChild(div);

                    // Save modified HTML
                    string outputPath = System.IO.Path.Combine(outputDir, System.IO.Path.GetFileName(inputs[i]));
                    document.Save(outputPath);
                }
            }

            System.Console.WriteLine("Processing completed. Modified files are saved in: " + outputDir);
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}