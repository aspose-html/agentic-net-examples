---
name: tables
description: C# examples for Tables using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Tables

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Tables** category.
This folder contains standalone C# examples for Tables operations.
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
| [add-new-row-to-existing-table-using-appendchild-and-save-updated-document.cs](./add-new-row-to-existing-table-using-appendchild-and-save-updated-document.cs) |  | Add a new row to existing table using AppendChild and save the updated document. |
| [after-loading-html-verify-at-least-one-table-exists-with-queryselectorall-then-export-first-table-to-csv.cs](./after-loading-html-verify-at-least-one-table-exists-with-queryselectorall-then-export-first-table-to-csv.cs) | `HTMLDocument` | After loading HTML, verify at least one table exists with QuerySelectorAll, then export th... |
| [apply-xpath-table-tr-select-rows-when-css-selectors-fail-save-extracted-data-csv.cs](./apply-xpath-table-tr-select-rows-when-css-selectors-fail-save-extracted-data-csv.cs) | `XPathResult` | Apply XPath "//table//tr" to select rows when CSS selectors fail, and save extracted data ... |
| [convert-extracted-table-data-to-json-array-objects-using-column-names-as-keys-save.cs](./convert-extracted-table-data-to-json-array-objects-using-column-names-as-keys-save.cs) | `Converter` | Convert extracted table data to a JSON array of objects using column names as keys, then s... |
| [create-table-element-add-header-row-populate-cells-from-local-data-save-html.cs](./create-table-element-add-header-row-populate-cells-from-local-data-save-html.cs) |  | Create a table element, add header row, populate cells from local data, and save HTML. |
| [export-each-table-data-separate-txt-file-tab-separated-values-naming-by-table-index.cs](./export-each-table-data-separate-txt-file-tab-separated-values-naming-by-table-index.cs) |  | Export each table's data to a separate TXT file with tab-separated values, naming files by... |
| [export-table-data-normalized-whitespace-trimmed-linebreak-removed-json.cs](./export-table-data-normalized-whitespace-trimmed-linebreak-removed-json.cs) |  | Export table data with normalized whitespace-trimmed and line-break removed-to a JSON file... |
| [extract-anchor-text-and-href-attributes-from-links-in-table-cells-to-txt-report.cs](./extract-anchor-text-and-href-attributes-from-links-in-table-cells-to-txt-report.cs) |  | Extract anchor text and href attributes from links inside table cells, writing each pair t... |
| [extract-cell-text-replace-multiple-spaces-single-space-write-cleaned-rows-csv-file.cs](./extract-cell-text-replace-multiple-spaces-single-space-write-cleaned-rows-csv-file.cs) |  | Extract cell text, replace multiple spaces with a single space, and write cleaned rows to ... |
| [extract-header-cells-using-queryselectorall-th-write-header-row-first-line-csv.cs](./extract-header-cells-using-queryselectorall-th-write-header-row-first-line-csv.cs) |  | Extract header cells using QuerySelectorAll("th") and write the header row as the first li... |
| [extract-hyperlink-urls-from-table-cells-create-json-array-saved-json-file.cs](./extract-hyperlink-urls-from-table-cells-create-json-array-saved-json-file.cs) |  | Extract all hyperlink URLs from table cells and create a JSON array saved to a JSON file. |
| [extract-table-header-rows-using-queryselectorall-th-save-headers-alone-to-csv.cs](./extract-table-header-rows-using-queryselectorall-th-save-headers-alone-to-csv.cs) |  | Extract table header rows using QuerySelectorAll("th") and save the headers alone to a CSV... |
| [extract-textcontent-from-local-html-table-cells-normalize-whitespace-preserve-inline-text-save-csv.cs](./extract-textcontent-from-local-html-table-cells-normalize-whitespace-preserve-inline-text-save-csv.cs) |  | Extract TextContent from supplied local HTML table cells, normalize whitespace while prese... |
| [identify-cells-with-colspan-and-rowspan-generate-txt-report-listing-table-indices-and-positions.cs](./identify-cells-with-colspan-and-rowspan-generate-txt-report-listing-table-indices-and-positions.cs) |  | Identify cells with both colspan and rowspan, and generate a TXT report listing their tabl... |
| [identify-cells-with-colspan-attributes-expand-into-multiple-columns-export-normalized-grid-to-csv.cs](./identify-cells-with-colspan-attributes-expand-into-multiple-columns-export-normalized-grid-to-csv.cs) |  | Identify cells with colspan attributes, expand them into multiple columns, and export the ... |
| [identify-cells-with-rowspan-duplicate-content-across-rows-save-adjusted-table-json.cs](./identify-cells-with-rowspan-duplicate-content-across-rows-save-adjusted-table-json.cs) |  | Identify cells with rowspan attributes, duplicate their content across rows, and save the ... |
| [insert-table-with-three-rows-into-html-document-using-dom-methods.cs](./insert-table-with-three-rows-into-html-document-using-dom-methods.cs) | `HTMLDocument` | Insert a table with three rows into an HTML document using DOM methods and save as tableAd... |
| [iterate-rows-of-selected-table-getelementsbytagname-tr-write-each-row-to-txt.cs](./iterate-rows-of-selected-table-getelementsbytagname-tr-write-each-row-to-txt.cs) |  | Iterate rows of a selected table with GetElementsByTagName("tr"), writing each row as a li... |
| [load-html-create-table-two-rows-three-cells-each-append-body-save.cs](./load-html-create-table-two-rows-three-cells-each-append-body-save.cs) | `HTMLDocument` | Load HTML, create a table with two rows and three cells each, append to body, and save. |
| [load-html-document-filter-tables-article-table-css-selector-save-filtered-data-json.cs](./load-html-document-filter-tables-article-table-css-selector-save-filtered-data-json.cs) | `HTMLDocument` | Load an HTML document, filter tables with CSS selector "article table", and save filtered ... |
| [load-html-document-select-all-tables-save-each-as-separate-json-files.cs](./load-html-document-select-all-tables-save-each-as-separate-json-files.cs) | `HTMLDocument` | Load an HTML document, select all tables using QuerySelectorAll("table"), and save each as... |
| [load-html-document-select-tables-css-selector-main-table-export-to-separate-txt-files.cs](./load-html-document-select-tables-css-selector-main-table-export-to-separate-txt-files.cs) | `HTMLDocument` | Load an HTML document, select tables using CSS selector "main table", and export each to s... |
| [load-html-file-use-xpath-select-rows-export-to-json.cs](./load-html-file-use-xpath-select-rows-export-to-json.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, use XPath "//table[@id='summary']//tr" to select rows, and export them ... |
| [load-local-html-select-first-table-export-csv.cs](./load-local-html-select-first-table-export-csv.cs) | `HTMLDocument` | Load a local HTML file, select the first table with QuerySelector("table"), and export to ... |
| [load-page-prepend-data-table-caption-first-table-save.cs](./load-page-prepend-data-table-caption-first-table-save.cs) | `HTMLDocument` | Load page.html, prepend a caption 'Data Table' to first table, and save table_caption.html... |
| [load-supplied-local-html-sandbox-scripts-restrictions-applied-before-load-export-existing-static-tables-to-csv.cs](./load-supplied-local-html-sandbox-scripts-restrictions-applied-before-load-export-existing-static-tables-to-csv.cs) | `HTMLDocument` | Load supplied local HTML with Sandbox.Scripts restrictions applied before loading and expo... |
| [load-supplied-local-html-sandbox-scripts-restrictions-export-static-tables-json.cs](./load-supplied-local-html-sandbox-scripts-restrictions-export-static-tables-json.cs) | `HTMLDocument` | Load supplied local HTML with Sandbox.Scripts restrictions applied before loading and expo... |
| [read-textcontent-trim-each-table-row-cell-store-csv-output.cs](./read-textcontent-trim-each-table-row-cell-store-csv-output.cs) |  | For each cell in a table row, read TextContent, apply Trim(), and store values in a CSV ou... |
| [remove-last-row-of-table-using-removechild-save-cleaned-html-file.cs](./remove-last-row-of-table-using-removechild-save-cleaned-html-file.cs) |  | Remove the last row of a table using RemoveChild and save the cleaned HTML file. |
| [select-all-table-elements-queryselectorall-add-border-attribute-set-to-1-save.cs](./select-all-table-elements-queryselectorall-add-border-attribute-set-to-1-save.cs) |  | Select all table elements via QuerySelectorAll, add border attribute set to 1, and save. |
| [use-custom-css-selector-data-table-locate-table-export-contents-json.cs](./use-custom-css-selector-data-table-locate-table-export-contents-json.cs) |  | Use custom CSS selector "#dataTable" to locate a specific table and export its contents to... |
| [use-queryselectorall-table-td-a-href-table-th-a-href-locate-links-inside-cells-output-urls-txt.cs](./use-queryselectorall-table-td-a-href-table-th-a-href-locate-links-inside-cells-output-urls-txt.cs) |  | Use QuerySelectorAll("table td a[href], table th a[href]") to locate links inside cells an... |
| [use-queryselectorall-tables-generate-csv-file-each-table-index-position.cs](./use-queryselectorall-tables-generate-csv-file-each-table-index-position.cs) |  | Use QuerySelectorAll to locate tables, then generate a CSV file for each table named by it... |
| [xpath-select-rows-containing-link-element-export-to-txt.cs](./xpath-select-rows-containing-link-element-export-to-txt.cs) | `XPathResult` | Use XPath to select rows containing a link element and export those rows to a TXT file. |

## Category Statistics
- Total examples: 34
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 34
<!-- AUTOGENERATED:END -->
