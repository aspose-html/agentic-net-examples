---
name: merging
description: C# examples for Merging using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Merging

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Merging** category.
This folder contains standalone C# examples for Merging operations.
See the root [AGENTS.md](../AGENTS.md) for repository-wide conventions and boundaries.

## Required Namespaces

- `using System;`
- `using System.IO;`
- `using Aspose.Html;`
- `using Aspose.Html.Dom;`
- `using Aspose.Html.Converters;`

## Files in this folder

| File | Key APIs | Description |
|------|----------|-------------|
| [combine-html-documents-into-single-pdf-specifying-rendering-timeout-60-seconds-using-timespan.cs](./combine-html-documents-into-single-pdf-specifying-rendering-timeout-60-seconds-using-timespan.cs) | `PdfSaveOptions`, `HTMLDocument` | Combine HTML documents into a single PDF specifying a rendering timeout of 60 seconds usin... |
| [combine-multiple-epub-files-into-single-pdf-using-epubrenderer-pdfdevice-custom-page-size.cs](./combine-multiple-epub-files-into-single-pdf-using-epubrenderer-pdfdevice-custom-page-size.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Combine multiple EPUB files into a single PDF using EpubRenderer and PdfDevice with custom... |
| [combine-multiple-html-documents-into-single-pdf-keeping-original-document-order-during-rendering.cs](./combine-multiple-html-documents-into-single-pdf-keeping-original-document-order-during-rendering.cs) | `PdfSaveOptions`, `HTMLDocument` | Combine multiple HTML documents into a single PDF, keeping the original document order dur... |
| [combine-multiple-html-files-into-one-pdf-set-background-color-ivory-uniform-background.cs](./combine-multiple-html-files-into-one-pdf-set-background-color-ivory-uniform-background.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Combine multiple HTML files into one PDF and set PdfRenderingOptions.BackgroundColor to iv... |
| [combine-multiple-html-files-into-one-pdf-set-background-color-lavender-uniform-background.cs](./combine-multiple-html-files-into-one-pdf-set-background-color-lavender-uniform-background.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Combine multiple HTML files into one PDF and set PdfRenderingOptions.BackgroundColor to la... |
| [combine-multiple-html-files-into-single-pdf-with-background-color-coral-enhanced-visual-contrast.cs](./combine-multiple-html-files-into-single-pdf-with-background-color-coral-enhanced-visual-contrast.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Combine multiple HTML files into a single PDF and apply PdfRenderingOptions.BackgroundColo... |
| [combine-multiple-html-files-single-pdf-configure-page-setup-any-page-custom-size.cs](./combine-multiple-html-files-single-pdf-configure-page-setup-any-page-custom-size.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Combine multiple HTML files into a single PDF and configure PdfRenderingOptions.PageSetup.... |
| [combine-multiple-svg-files-into-single-xps-document-using-svgrenderer-xpsdevice-apply-custom-page-size.cs](./combine-multiple-svg-files-into-single-xps-document-using-svgrenderer-xpsdevice-apply-custom-page-size.cs) | `SVGDocument`, `XpsSaveOptions`, `PdfRenderingOptions` | Combine multiple SVG files into a single XPS document using SvgRenderer and XpsDevice, app... |
| [combine-three-mhtml-documents-into-single-pdf-white-background-color.cs](./combine-three-mhtml-documents-into-single-pdf-white-background-color.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Combine three MHTML documents into a single PDF, specifying PdfRenderingOptions.Background... |
| [combine-three-mhtml-files-into-single-pdf-with-mint-green-background-color-visual-consistency.cs](./combine-three-mhtml-files-into-single-pdf-with-mint-green-background-color-visual-consistency.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Combine three MHTML files into a single PDF, applying PdfRenderingOptions.BackgroundColor ... |
| [combine-three-svg-documents-into-a-single-pdf-specifying-a-custom-page-size.cs](./combine-three-svg-documents-into-a-single-pdf-specifying-a-custom-page-size.cs) | `SVGDocument`, `PdfSaveOptions`, `PdfRenderingOptions` | Combine three SVG documents into a single PDF while specifying a custom page size via PdfR... |
| [import-clippath-node-from-another-document-attach-to-root-save-clipped.cs](./import-clippath-node-from-another-document-attach-to-root-save-clipped.cs) | `SVGDocument` | Import a <clipPath> node from another document, attach to root, and save as clipped.svg. |
| [import-defs-node-from-template-svgdocument-merge-into-main-document-save-mergeddefs.cs](./import-defs-node-from-template-svgdocument-merge-into-main-document-save-mergeddefs.cs) | `SVGDocument` | Import a <defs> node from a template SVGDocument, merge into main document, and save to me... |
| [import-g-group-node-from-another-svgdocument-using-importnode-append-to-root-save-as-importedg.cs](./import-g-group-node-from-another-svgdocument-using-importnode-append-to-root-save-as-importedg.cs) | `SVGDocument` | Import a <g> group node from another SVGDocument using ImportNode, append to root, then sa... |
| [import-node-rename-id-append-to-current-svg-save-importednode.cs](./import-node-rename-id-append-to-current-svg-save-importednode.cs) | `SVGDocument` | Import a node from another SVGDocument, rename its id, append to current SVG, and save to ... |
| [load-local-html-document-import-list-item-from-another-document-deeply-append-to-existing-list-save-combined-html.cs](./load-local-html-document-import-list-item-from-another-document-deeply-append-to-existing-list-save-combined-html.cs) | `HTMLDocument` | Load a local HTML document, import a list item from another document deeply, append it to ... |
| [load-local-html-document-import-table-cell-from-another-document-deeply-append-to-row-save-combined-html.cs](./load-local-html-document-import-table-cell-from-another-document-deeply-append-to-row-save-combined-html.cs) | `HTMLDocument` | Load a local HTML document, import a table cell from another document deeply, append to a ... |
| [load-local-html-document-import-table-row-from-another-document-deeply-append-to-table-save-combined-html.cs](./load-local-html-document-import-table-row-from-another-document-deeply-append-to-table-save-combined-html.cs) | `HTMLDocument` | Load a local HTML document, import a table row from another document deeply, append to a t... |
| [load-three-html-files-merge-into-single-pdf-htmlrenderer-pdfdevice.cs](./load-three-html-files-merge-into-single-pdf-htmlrenderer-pdfdevice.cs) | `PdfSaveOptions`, `HTMLDocument` | Load three HTML files, merge them into a single PDF using HtmlRenderer and PdfDevice. |
| [load-two-html-documents-import-list-element-from-second-using-importnode-append-save-combined-html.cs](./load-two-html-documents-import-list-element-from-second-using-importnode-append-save-combined-html.cs) | `HTMLDocument` | Load two HTML documents, import a list element from the second using ImportNode(node, true... |
| [load-two-html-documents-import-span-element-shallowly-attach-and-save-combined-html.cs](./load-two-html-documents-import-span-element-shallowly-attach-and-save-combined-html.cs) | `HTMLDocument` | Load two HTML documents, import a span element shallowly with ImportNode(node, false), att... |
| [merge-four-epub-files-into-single-docx-apply-custom-page-size.cs](./merge-four-epub-files-into-single-docx-apply-custom-page-size.cs) | `EpubSaveOptions`, `PdfRenderingOptions` | Merge four EPUB files into a single DOCX document, applying custom page size via DocRender... |
| [merge-html-documents-into-one-pdf-using-htmlrenderer-pdfdevice-set-rendering-timeout-10-seconds.cs](./merge-html-documents-into-one-pdf-using-htmlrenderer-pdfdevice-set-rendering-timeout-10-seconds.cs) | `PdfSaveOptions`, `HTMLDocument` | Merge HTML documents into one PDF using HtmlRenderer and PdfDevice and set a rendering tim... |
| [merge-html-files-into-one-pdf-set-rendering-timeout-45-seconds-using-htmlrenderer-render-timespan.cs](./merge-html-files-into-one-pdf-set-rendering-timeout-45-seconds-using-htmlrenderer-render-timespan.cs) | `PdfSaveOptions` | Merge HTML files into one PDF and set a rendering timeout of 45 seconds using HtmlRenderer... |
| [merge-local-svg-documents-into-pdf-with-encryption-passwords-disallow-copying-printing.cs](./merge-local-svg-documents-into-pdf-with-encryption-passwords-disallow-copying-printing.cs) | `SVGDocument`, `PdfSaveOptions`, `PdfRenderingOptions` | Merge supplied local SVG documents into one PDF after configuring PdfRenderingOptions.Encr... |
| [merge-mhtml-streams-into-pdf-set-background-color-light-gray.cs](./merge-mhtml-streams-into-pdf-set-background-color-light-gray.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Merge several MHTML streams into one PDF, setting PdfRenderingOptions.BackgroundColor to a... |
| [merge-multiple-epub-files-into-single-docx-document-using-custom-page-size.cs](./merge-multiple-epub-files-into-single-docx-document-using-custom-page-size.cs) | `EpubSaveOptions`, `PdfRenderingOptions` | Merge multiple EPUB files into a single DOCX document using EpubRenderer and DocDevice wit... |
| [merge-multiple-epub-files-into-single-pdf-using-anypage-page-setup-for-custom-page-size.cs](./merge-multiple-epub-files-into-single-pdf-using-anypage-page-setup-for-custom-page-size.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Merge multiple EPUB files into one PDF while using PdfRenderingOptions.PageSetup.AnyPage t... |
| [merge-multiple-html-documents-into-pdf-using-pdfdevice-default-settings-preserving-original-document-order.cs](./merge-multiple-html-documents-into-pdf-using-pdfdevice-default-settings-preserving-original-document-order.cs) | `PdfSaveOptions`, `HTMLDocument` | Merge multiple HTML documents into one PDF, using PdfDevice with default settings and pres... |
| [merge-multiple-html-documents-into-single-pdf-apply-custom-page-size.cs](./merge-multiple-html-documents-into-single-pdf-apply-custom-page-size.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Merge multiple HTML documents into one PDF while applying a custom page size via PdfRender... |
| [merge-multiple-html-documents-into-single-pdf-set-owner-and-user-encryption-passwords.cs](./merge-multiple-html-documents-into-single-pdf-set-owner-and-user-encryption-passwords.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Merge several HTML documents into one PDF and set PdfRenderingOptions.Encryption passwords... |
| [merge-multiple-html-documents-into-single-pdf-with-htmlrenderer-enable-pdf-encryption-save.cs](./merge-multiple-html-documents-into-single-pdf-with-htmlrenderer-enable-pdf-encryption-save.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Merge multiple HTML documents into a single PDF with HtmlRenderer, enable encryption via P... |
| [merge-multiple-html-documents-single-pdf-set-custom-page-size-save.cs](./merge-multiple-html-documents-single-pdf-set-custom-page-size-save.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Merge multiple HTML documents into a single PDF, set a custom page size via PdfRenderingOp... |
| [merge-several-epub-files-into-pdf-with-custom-page-size-and-15-seconds-rendering-timeout.cs](./merge-several-epub-files-into-pdf-with-custom-page-size-and-15-seconds-rendering-timeout.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Merge several EPUB files into one PDF, applying custom page size and a rendering timeout o... |
| [merge-several-html-documents-into-one-pdf-using-htmlrenderer-pdfdevice-preserve-original-document-order.cs](./merge-several-html-documents-into-one-pdf-using-htmlrenderer-pdfdevice-preserve-original-document-order.cs) | `PdfSaveOptions`, `HTMLDocument` | Merge several HTML documents into one PDF, using HtmlRenderer and PdfDevice, and preserve ... |
| [merge-several-html-files-into-one-pdf-set-rendering-timeout-30-seconds-htmlrenderer-render-overload.cs](./merge-several-html-files-into-one-pdf-set-rendering-timeout-30-seconds-htmlrenderer-render-overload.cs) | `PdfSaveOptions` | Merge several HTML files into one PDF and set a rendering timeout of 30 seconds using Html... |
| [merge-several-svg-files-into-one-pdf-and-set-background-color-to-transparent.cs](./merge-several-svg-files-into-one-pdf-and-set-background-color-to-transparent.cs) | `SVGDocument`, `PdfSaveOptions`, `PdfRenderingOptions` | Merge several SVG files into one PDF and set PdfRenderingOptions.BackgroundColor to transp... |
| [merge-several-svg-files-into-single-pdf-with-encryption-to-restrict-editing.cs](./merge-several-svg-files-into-single-pdf-with-encryption-to-restrict-editing.cs) | `SVGDocument`, `PdfSaveOptions`, `PdfRenderingOptions` | Merge several SVG files into a single PDF and set PdfRenderingOptions.Encryption to restri... |
| [merge-three-html-documents-into-one-pdf-and-encrypt-output.cs](./merge-three-html-documents-into-one-pdf-and-encrypt-output.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Merge three HTML documents into one PDF and encrypt the output using PdfRenderingOptions.E... |
| [merge-three-html-documents-into-one-pdf-with-htmlrenderer-pdfdevice-using-default-settings-before-saving.cs](./merge-three-html-documents-into-one-pdf-with-htmlrenderer-pdfdevice-using-default-settings-before-saving.cs) | `PdfSaveOptions`, `HTMLDocument` | Merge three HTML documents into one PDF with HtmlRenderer and PdfDevice, applying default ... |
| [merge-three-html-documents-into-one-xps-file-using-htmlrenderer-xpsdevice-default-options.cs](./merge-three-html-documents-into-one-xps-file-using-htmlrenderer-xpsdevice-default-options.cs) | `XpsSaveOptions`, `HTMLDocument` | Merge three HTML documents into one XPS file using HtmlRenderer and XpsDevice with default... |
| [merge-three-mhtml-files-into-single-pdf-set-background-color-dark-gray.cs](./merge-three-mhtml-files-into-single-pdf-set-background-color-dark-gray.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Merge three MHTML files into a single PDF and set PdfRenderingOptions.BackgroundColor to d... |
| [merge-three-mhtml-streams-into-one-pdf-ensure-filestream-open-until-rendering-completes.cs](./merge-three-mhtml-streams-into-one-pdf-ensure-filestream-open-until-rendering-completes.cs) | `PdfSaveOptions` | Merge three MHTML streams into one PDF, ensuring the FileStream remains open until renderi... |
| [merge-three-mhtml-streams-into-single-pdf-with-beige-background.cs](./merge-three-mhtml-streams-into-single-pdf-with-beige-background.cs) | `PdfSaveOptions`, `PdfRenderingOptions` | Merge three MHTML streams into a single PDF while setting PdfRenderingOptions.BackgroundCo... |
| [merge-two-html-documents-into-single-pdf-using-htmlrenderer-pdfdevice-save-combined-pdf.cs](./merge-two-html-documents-into-single-pdf-using-htmlrenderer-pdfdevice-save-combined-pdf.cs) | `PdfSaveOptions`, `HTMLDocument` | Merge two HTML documents into a single PDF using HtmlRenderer and PdfDevice, then save the... |
| [render-collection-html-documents-into-single-pdf-custom-page-size-encryption.cs](./render-collection-html-documents-into-single-pdf-custom-page-size-encryption.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Render a collection of HTML documents into a single PDF and apply custom page size and enc... |
| [render-four-epub-files-single-pdf-custom-page-size-background-color-light-yellow.cs](./render-four-epub-files-single-pdf-custom-page-size-background-color-light-yellow.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Render four EPUB files into a single PDF, applying custom page size and setting PdfRenderi... |
| [render-multiple-epub-files-into-single-pdf-applying-custom-page-size-encrypting-output.cs](./render-multiple-epub-files-into-single-pdf-applying-custom-page-size-encrypting-output.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Render multiple EPUB files into a single PDF, applying custom page size and encrypting the... |
| [render-multiple-epub-files-into-single-pdf-applying-custom-page-size.cs](./render-multiple-epub-files-into-single-pdf-applying-custom-page-size.cs) | `PdfSaveOptions`, `EpubSaveOptions`, `PdfRenderingOptions` | Render multiple EPUB files into a single PDF using EpubRenderer and PdfDevice, applying cu... |
| [render-multiple-svg-documents-into-single-pdf-with-custom-dimensions-anypage.cs](./render-multiple-svg-documents-into-single-pdf-with-custom-dimensions-anypage.cs) | `SVGDocument`, `PdfSaveOptions`, `PdfRenderingOptions` | Render multiple SVG documents into a single PDF while applying PdfRenderingOptions.PageSet... |
| [render-three-mhtml-documents-into-single-pdf-applying-background-color-light-blue.cs](./render-three-mhtml-documents-into-single-pdf-applying-background-color-light-blue.cs) | `PdfSaveOptions`, `PdfRenderingOptions`, `HTMLDocument` | Render three MHTML documents into a single PDF, applying PdfRenderingOptions.BackgroundCol... |
| [render-three-mhtml-files-into-pdf-with-20-second-timeout-using-mhtmlrenderer-render-overload.cs](./render-three-mhtml-files-into-pdf-with-20-second-timeout-using-mhtmlrenderer-render-overload.cs) | `PdfSaveOptions` | Render three MHTML files into a PDF while setting a rendering timeout of 20 seconds using ... |
| [render-three-svg-files-single-pdf-custom-page-dimensions-svgrenderer-pdfdevice.cs](./render-three-svg-files-single-pdf-custom-page-dimensions-svgrenderer-pdfdevice.cs) | `SVGDocument`, `PdfSaveOptions` | Render three SVG files into a single PDF with custom page dimensions using SvgRenderer and... |

## Category Statistics
- Total examples: 53
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 53
<!-- AUTOGENERATED:END -->
