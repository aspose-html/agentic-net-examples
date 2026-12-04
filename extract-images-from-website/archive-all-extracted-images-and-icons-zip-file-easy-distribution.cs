// Archive all extracted images and icons into a ZIP file for easy distribution.

using System;
using System.IO;
using System.IO.Compression;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string sourceZipPath = "source.zip";
            string extractDir = Path.Combine(Path.GetTempPath(), "ExtractedImages");
            string outputZipPath = "images_archive.zip";

            // Ensure extraction directory exists
            Directory.CreateDirectory(extractDir);

            // Create a sample source zip if it does not exist
            if (!File.Exists(sourceZipPath))
            {
                using (FileStream fs = new FileStream(sourceZipPath, FileMode.Create, FileAccess.Write))
                using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Create))
                {
                    ZipArchiveEntry imgEntry = zip.CreateEntry("sample1.png");
                    using (Stream s = imgEntry.Open()) { /* empty placeholder */ }

                    ZipArchiveEntry icoEntry = zip.CreateEntry("icons/sample2.ico");
                    using (Stream s = icoEntry.Open()) { /* empty placeholder */ }

                    ZipArchiveEntry txtEntry = zip.CreateEntry("readme.txt");
                    using (Stream s = txtEntry.Open())
                    using (StreamWriter writer = new StreamWriter(s))
                    {
                        writer.WriteLine("This is a sample text file.");
                    }
                }
            }

            // Extract image and icon files from the source zip
            using (FileStream zipStream = File.OpenRead(sourceZipPath))
            using (ZipArchive archive = new ZipArchive(zipStream, ZipArchiveMode.Read))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string lowerName = entry.FullName.ToLowerInvariant();
                    if (lowerName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                        lowerName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                        lowerName.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                        lowerName.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
                    {
                        string destinationPath = Path.Combine(extractDir, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
                        entry.ExtractToFile(destinationPath, true);
                    }
                }
            }

            // Create a new zip containing only the extracted images and icons
            using (FileStream outStream = new FileStream(outputZipPath, FileMode.Create, FileAccess.Write))
            using (ZipArchive outArchive = new ZipArchive(outStream, ZipArchiveMode.Create))
            {
                string[] files = Directory.GetFiles(extractDir, "*.*", SearchOption.AllDirectories);
                foreach (string filePath in files)
                {
                    string relativePath = Path.GetRelativePath(extractDir, filePath);
                    ZipArchiveEntry newEntry = outArchive.CreateEntry(relativePath, CompressionLevel.Optimal);
                    using (Stream entryStream = newEntry.Open())
                    using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                    {
                        fileStream.CopyTo(entryStream);
                    }
                }
            }

            Console.WriteLine($"Images and icons have been archived to '{outputZipPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}