// Skip duplicate images by comparing SHA256 hashes before saving new files.

using System;
using System.IO;
using System.Collections.Generic;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static async System.Threading.Tasks.Task Main(string[] args)
    {
        try
        {
            string inputPath = "sample.html";
            string outputDir = "output_images";

            // Ensure output directory exists
            System.IO.Directory.CreateDirectory(outputDir);

            // Load HTML document
            using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath))
            using (System.Net.Http.HttpClient httpClient = new System.Net.Http.HttpClient())
            {
                // Get all <img> elements
                Aspose.Html.Collections.HTMLCollection images = document.GetElementsByTagName("img");

                // Set to track seen image hashes
                System.Collections.Generic.HashSet<string> seenHashes = new System.Collections.Generic.HashSet<string>();

                for (int i = 0; i < images.Length; i++)
                {
                    Aspose.Html.Dom.Element imageElement = (Aspose.Html.Dom.Element)images[i];
                    string src = imageElement.GetAttribute("src");
                    if (string.IsNullOrWhiteSpace(src))
                    {
                        continue;
                    }

                    // Resolve absolute URI
                    System.Uri baseUri = new System.Uri(document.BaseURI, System.UriKind.Absolute);
                    System.Uri resolvedUri = new System.Uri(baseUri, src);

                    // Download image bytes
                    byte[] imageBytes = await httpClient.GetByteArrayAsync(resolvedUri.AbsoluteUri);

                    // Compute SHA-256 hash
                    string hash;
                    using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
                    {
                        byte[] hashBytes = sha.ComputeHash(imageBytes);
                        hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                    }

                    // Skip if duplicate
                    if (!seenHashes.Add(hash))
                    {
                        continue;
                    }

                    // Determine output file path
                    string extension = System.IO.Path.GetExtension(resolvedUri.AbsolutePath);
                    if (string.IsNullOrEmpty(extension))
                    {
                        extension = ".bin";
                    }
                    string outputPath = System.IO.Path.Combine(outputDir, hash + extension);

                    // Save image file
                    System.IO.File.WriteAllBytes(outputPath, imageBytes);

                    // Print details
                    System.Console.WriteLine($"Saved: {outputPath}");
                    System.Console.WriteLine($"SHA-256: {hash}");
                }
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}