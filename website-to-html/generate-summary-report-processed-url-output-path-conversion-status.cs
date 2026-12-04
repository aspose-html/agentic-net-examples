// Generate a summary report listing each processed URL, output path, and conversion status.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string[] urls = new string[]
            {
                "https://example.com",
                "https://example.org"
            };

            string outputDirectory = "output";
            System.IO.Directory.CreateDirectory(outputDirectory);

            string csvPath = System.IO.Path.Combine(outputDirectory, "report.csv");
            using (System.IO.StreamWriter csvWriter = new System.IO.StreamWriter(csvPath, false))
            {
                csvWriter.WriteLine("URL,OutputPath,Status");
                foreach (string url in urls)
                {
                    string fileName = System.IO.Path.GetFileName(new System.Uri(url).AbsolutePath);
                    if (string.IsNullOrEmpty(fileName))
                    {
                        fileName = "index.html";
                    }
                    else if (!fileName.EndsWith(".html", StringComparison.OrdinalIgnoreCase))
                    {
                        fileName += ".html";
                    }

                    string outputPath = System.IO.Path.Combine(outputDirectory, fileName);
                    string status;
                    try
                    {
                        Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(url);
                        document.Save(outputPath);
                        status = "Success";
                    }
                    catch (Exception ex)
                    {
                        status = "Failed: " + ex.Message;
                    }

                    csvWriter.WriteLine($"{url},{outputPath},{status}");
                }
            }

            Console.WriteLine("Processing completed. Report saved to " + csvPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}