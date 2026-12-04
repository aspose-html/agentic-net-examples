// Load multiple HTML documents asynchronously, merge their head sections, and produce a combined document.

using System;

namespace Example
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Define input and output paths
                string[] inputFiles = new string[] { "input1.html", "input2.html" };
                string outputPath = "combined.html";

                // Create minimal sample files if they do not exist
                foreach (string file in inputFiles)
                {
                    if (!System.IO.File.Exists(file))
                    {
                        string sampleContent = "<html><head><title>Sample</title></head><body><p>Content</p></body></html>";
                        System.IO.File.WriteAllText(file, sampleContent);
                    }
                }

                // Load HTML documents asynchronously
                var loadTasks = new System.Collections.Generic.List<System.Threading.Tasks.Task<Aspose.Html.HTMLDocument>>();
                foreach (string file in inputFiles)
                {
                    loadTasks.Add(System.Threading.Tasks.Task.Run(() => new Aspose.Html.HTMLDocument(file)));
                }

                System.Threading.Tasks.Task<Aspose.Html.HTMLDocument[]> whenAllTask = System.Threading.Tasks.Task.WhenAll(loadTasks);
                whenAllTask.Wait();
                Aspose.Html.HTMLDocument[] sourceDocuments = whenAllTask.Result;

                // Create a combined document with an empty head
                Aspose.Html.HTMLDocument combinedDocument = new Aspose.Html.HTMLDocument("<html><head></head><body></body></html>", "about:blank");
                Aspose.Html.HTMLElement combinedHead = (Aspose.Html.HTMLElement)combinedDocument.GetElementsByTagName("head")[0];

                // Merge head sections from each source document
                foreach (Aspose.Html.HTMLDocument sourceDocument in sourceDocuments)
                {
                    Aspose.Html.HTMLElement sourceHead = (Aspose.Html.HTMLElement)sourceDocument.GetElementsByTagName("head")[0];
                    foreach (Aspose.Html.Dom.Node node in sourceHead.ChildNodes)
                    {
                        Aspose.Html.Dom.Node imported = combinedDocument.ImportNode(node, true);
                        combinedHead.AppendChild(imported);
                    }
                }

                // Save the combined document
                combinedDocument.Save(outputPath);
                System.Console.WriteLine("Combined document saved to " + outputPath);
            }
            catch (System.Exception ex)
            {
                System.Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}