// Save supplied local HTML asynchronously with HTMLDocument.SaveAsync, HTMLSaveOptions and a CancellationToken, awaiting completion before disposal.

class Program
{
    static async System.Threading.Tasks.Task Main()
    {
        try
        {
            string sourcePath = "input.html";
            string outputPath = "output.html";

            // Create a minimal sample HTML file if it does not exist
            if (!System.IO.File.Exists(sourcePath))
            {
                System.IO.File.WriteAllText(sourcePath, "<!DOCTYPE html><html><head><title>Sample</title></head><body><h1>Hello World</h1></body></html>");
            }

            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath))
            {
                Aspose.Html.Saving.HTMLSaveOptions options = new Aspose.Html.Saving.HTMLSaveOptions();
                System.Threading.CancellationTokenSource cts = new System.Threading.CancellationTokenSource();

                await document.SaveAsync(outputPath, options, cts.Token);
            }

            System.Console.WriteLine("HTML saved asynchronously.");
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}