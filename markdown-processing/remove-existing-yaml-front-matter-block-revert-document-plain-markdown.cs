// Remove an existing YAML front‑matter block to revert the document to plain Markdown.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Input and output file paths
            string inputPath = "input.md";
            string cleanedPath = "output.md";
            string htmlPath = "output.html";

            // Ensure a sample markdown file exists
            if (!File.Exists(inputPath))
            {
                string sample = @"---
title: Sample Document
author: John Doe
date: 2023-01-01
---
# Hello World

This is a sample markdown file with YAML front‑matter.";
                File.WriteAllText(inputPath, sample);
            }

            // Read the markdown content
            string markdown = File.ReadAllText(inputPath);

            // Remove YAML front‑matter if present
            string cleanedMarkdown = markdown;
            if (markdown.StartsWith("---"))
            {
                int start = 0;
                int end = markdown.IndexOf("\n---", start + 3, StringComparison.Ordinal);
                if (end != -1)
                {
                    // Include the newline after the closing delimiter
                    end += "\n---".Length;
                    cleanedMarkdown = markdown.Substring(end).TrimStart('\r', '\n');
                }
            }

            // Write the cleaned markdown
            File.WriteAllText(cleanedPath, cleanedMarkdown);
            Console.WriteLine($"Cleaned markdown saved to '{cleanedPath}'.");

            // Optional: Convert the original markdown to HTML using Aspose.HTML
            using (FileStream stream = File.OpenRead(inputPath))
            {
                Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");
                htmlDoc.Save(htmlPath);
                Console.WriteLine($"HTML version saved to '{htmlPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}