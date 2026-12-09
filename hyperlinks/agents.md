---
name: hyperlinks
description: C# examples for Hyperlinks using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Hyperlinks

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Hyperlinks** category.
This folder contains standalone C# examples for Hyperlinks operations.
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
| [add-header-element-with-navigation-links-to-empty-html-document.cs](./add-header-element-with-navigation-links-to-empty-html-document.cs) | `HTMLDocument` | Add a header element with navigation links to an empty HTMLDocument and save as headerNav.... |
| [add-target-blank-to-external-class-links-using-queryselectorall-save-updated-html.cs](./add-target-blank-to-external-class-links-using-queryselectorall-save-updated-html.cs) |  | Add target="_blank" to external class links using QuerySelectorAll and save updated HTML. |
| [assign-sequential-ids-h2-headings-missing-ids-xpath-save-updated-html.cs](./assign-sequential-ids-h2-headings-missing-ids-xpath-save-updated-html.cs) | `XPathResult` | Assign sequential ids to h2 headings missing ids via XPath and save updated HTML. |
| [assign-sequential-ids-to-h2-elements-lacking-id-using-setattribute-save-updated-html.cs](./assign-sequential-ids-to-h2-elements-lacking-id-using-setattribute-save-updated-html.cs) |  | Assign sequential ids to h2 elements lacking an id using SetAttribute, then save updated H... |
| [build-nodeiterator-filter-href-collect-href-values-write-hrefs-txt.cs](./build-nodeiterator-filter-href-collect-href-values-write-hrefs-txt.cs) | `NodeIterator` | Build a NodeIterator with a filter for href attributes, collect href values, and write to ... |
| [change-href-attributes-of-all-anchor-tags-to-absolute-urls.cs](./change-href-attributes-of-all-anchor-tags-to-absolute-urls.cs) |  | Change href attributes of all anchor tags to absolute URLs and save as anchorsAbsolute.htm... |
| [collect-body-h2-h3-headings-assign-ids-setattribute-save-modified.cs](./collect-body-h2-h3-headings-assign-ids-setattribute-save-modified.cs) |  | Use document.QuerySelectorAll("body h2, body h3") to collect headings, assign IDs with Set... |
| [count-elements-src-attribute-nodeiterator-save-total.cs](./count-elements-src-attribute-nodeiterator-save-total.cs) | `NodeIterator` | Count elements with src attribute using a NodeIterator and save total to src_element_count... |
| [create-div-toc-container-before-first-h1-save-updated-html.cs](./create-div-toc-container-before-first-h1-save-updated-html.cs) |  | Create a <div class="toc-container"> before the first h1 element and save updated HTML. |
| [create-new-a-element-with-href-section1-set-text-append-to-body-save-html.cs](./create-new-a-element-with-href-section1-set-text-append-to-body-save-html.cs) |  | Create a new <a href="#section1"> element, set its text, append to body, and save HTML. |
| [create-nodefilter-for-navigation-role-elements-traverse-with-treewalker-save-ids-to-navigation-ids-txt.cs](./create-nodefilter-for-navigation-role-elements-traverse-with-treewalker-save-ids-to-navigation-ids-txt.cs) | `NodeIterator` | Create a NodeFilter for elements with role="navigation", traverse with TreeWalker, and sav... |
| [create-top-link-to-first-heading-prepend-to-body-save-html.cs](./create-top-link-to-first-heading-prepend-to-body-save-html.cs) |  | Create a top link <a> to the first heading, prepend to body, and save HTML. |
| [duplicate-each-link-element-in-links-collection-and-save.cs](./duplicate-each-link-element-in-links-collection-and-save.cs) |  | Duplicate each link element in Links collection and save as links_duplicated.html. |
| [ensure-back-to-top-links-title-back-to-top-setattribute-save-html.cs](./ensure-back-to-top-links-title-back-to-top-setattribute-save-html.cs) |  | Ensure back-to-top links have title="Back to top" using SetAttribute and save HTML. |
| [ensure-headings-task-local-dom-collector-unique-ids-assign-missing-save-updated-html.cs](./ensure-headings-task-local-dom-collector-unique-ids-assign-missing-save-updated-html.cs) |  | Ensure headings from a task-local DOM heading collector have unique ids, assign missing on... |
| [export-href-values-navigation-links-role-navigation-a.cs](./export-href-values-navigation-links-role-navigation-a.cs) |  | Export href values of navigation links selected by [role='navigation'] a to navigation_lin... |
| [extract-href-attributes-list-item-links-via-xpath-write-to-list-links.cs](./extract-href-attributes-list-item-links-via-xpath-write-to-list-links.cs) | `XPathResult` | Extract href attributes of list item links via XPath and write them to list_links.txt. |
| [find-links-with-title-attribute-via-xpath-write-each-title-to-link-titles.cs](./find-links-with-title-attribute-via-xpath-write-each-title-to-link-titles.cs) | `XPathResult` | Find links with a title attribute via XPath and write each title to link_titles.txt. |
| [generate-a-href-pn-links-each-paragraph-prepend-to-paragraph-save-html.cs](./generate-a-href-pn-links-each-paragraph-prepend-to-paragraph-save-html.cs) |  | Generate <a href="#pN"> links for each paragraph, prepend to paragraph, and save HTML. |
| [generate-nested-ordered-list-headings-insert-nav-body-save-html.cs](./generate-nested-ordered-list-headings-insert-nav-body-save-html.cs) |  | Generate a nested ordered list of headings, insert as <nav> inside body, and save HTML. |
| [generate-table-of-contents-for-sections-insert-with-task-local-dom-builder-save-html.cs](./generate-table-of-contents-for-sections-insert-with-task-local-dom-builder-save-html.cs) |  | Generate a table of contents for sections and insert it with a task-local DOM table-of-con... |
| [insert-back-to-top-link-before-footer-content-and-save-html.cs](./insert-back-to-top-link-before-footer-content-and-save-html.cs) |  | Insert a back-to-top <a href="#top"> link before footer content and save HTML. |
| [insert-table-of-contents-at-placeholder-id-toc-using-task-local-dom-builder-and-save-html.cs](./insert-table-of-contents-at-placeholder-id-toc-using-task-local-dom-builder-and-save-html.cs) |  | Insert a table of contents at placeholder id "toc" using a task-local DOM table-of-content... |
| [insert-visible-table-of-contents-add-css-break-after-page-to-placeholder-save.cs](./insert-visible-table-of-contents-add-css-break-after-page-to-placeholder-save.cs) |  | Insert visible table of contents and add CSS break-after: page to placeholder, then save. |
| [insert-visible-table-of-contents-after-generating-heading-ids-save.cs](./insert-visible-table-of-contents-after-generating-heading-ids-save.cs) |  | Insert visible table of contents after generating heading IDs, then save. |
| [insert-visible-table-of-contents-at-toc-placeholder-using-task-local-dom-builder-save-html.cs](./insert-visible-table-of-contents-at-toc-placeholder-using-task-local-dom-builder-save-html.cs) |  | Insert a visible table of contents at element id "toc-placeholder" using a task-local DOM ... |
| [insert-visible-table-of-contents-into-toc-placeholder-and-save.cs](./insert-visible-table-of-contents-into-toc-placeholder-and-save.cs) |  | Insert visible table of contents into element with id "toc-placeholder" and save. |
| [iterate-htmlcollection-getelementsbytagname-a-add-rel-noopener-to-links-and-save.cs](./iterate-htmlcollection-getelementsbytagname-a-add-rel-noopener-to-links-and-save.cs) |  | Iterate over HTMLCollection returned by GetElementsByTagName('a'), add rel='noopener' attr... |
| [load-html-collect-h2-h3-headings-assign-ids-using-setattribute-save.cs](./load-html-collect-h2-h3-headings-assign-ids-using-setattribute-save.cs) | `HTMLDocument` | Load HTML, collect h2 and h3 headings, assign IDs using SetAttribute, and save. |
| [load-html-collect-headings-ensure-unique-ids-save.cs](./load-html-collect-headings-ensure-unique-ids-save.cs) | `HTMLDocument` | Load HTML, collect headings, ensure each ID is unique, and save. |
| [load-html-collect-headings-generate-ids-insert-toc-placeholder-save.cs](./load-html-collect-headings-generate-ids-insert-toc-placeholder-save.cs) | `HTMLDocument` | Load HTML, collect headings, generate IDs, insert TOC placeholder, and save. |
| [load-html-create-anchor-set-href-assign-link-text-using-textcontent-append-to-body-save.cs](./load-html-create-anchor-set-href-assign-link-text-using-textcontent-append-to-body-save.cs) | `HTMLDocument` | Load HTML, create an anchor element, set href attribute, assign link text via TextContent,... |
| [load-html-create-navigation-list-add-list-items-linking-to-sections-append-to-body-save.cs](./load-html-create-navigation-list-add-list-items-linking-to-sections-append-to-body-save.cs) | `HTMLDocument` | Load HTML, create a navigation list, add list items linking to sections, append to body, t... |
| [load-html-headings-queryselectorall-generate-missing-ids-save-html.cs](./load-html-headings-queryselectorall-generate-missing-ids-save-html.cs) | `HTMLDocument` | Load HTML, collect headings with QuerySelectorAll, generate missing IDs, and save modified... |
| [load-local-html-document-create-link-element-set-href-append-to-footer-export-footer-html.cs](./load-local-html-document-create-link-element-set-href-append-to-footer-export-footer-html.cs) | `HTMLDocument` | Load a local HTML document, create a new link element with CreateElement('a'), set href at... |
| [load-local-html-document-remove-navigation-link-by-id-and-write-remaining-link-count-to-report.cs](./load-local-html-document-remove-navigation-link-by-id-and-write-remaining-link-count-to-report.cs) | `HTMLDocument` | Load a local HTML document, remove a navigation link by ID using GetElementById and Remove... |
| [load-local-html-document-select-anchor-tags-external-queryselectorall-removechild-save-removed-anchors-count.cs](./load-local-html-document-select-anchor-tags-external-queryselectorall-removechild-save-removed-anchors-count.cs) | `HTMLDocument` | Load a local HTML document, select all anchor tags with QuerySelectorAll('a.external'), re... |
| [load-local-html-replace-placeholder-href-fragments-using-mapping-to-unique-target-ids-save-html.cs](./load-local-html-replace-placeholder-href-fragments-using-mapping-to-unique-target-ids-save-html.cs) | `HTMLDocument` | Load supplied local HTML, replace placeholder href fragments using a supplied mapping to e... |
| [locate-first-nav-using-firstchild-nextsibling-set-data-generated-true-attribute-save-html.cs](./locate-first-nav-using-firstchild-nextsibling-set-data-generated-true-attribute-save-html.cs) |  | Locate first <nav> using FirstChild/NextSibling, set data-generated="true" attribute, and ... |
| [populate-new-toc-container-links-using-task-local-dom-table-of-contents-builder-save-html.cs](./populate-new-toc-container-links-using-task-local-dom-table-of-contents-builder-save-html.cs) |  | Populate the new toc-container with links using a task-local DOM table-of-contents builder... |
| [replace-name-attributes-with-id-attributes-on-all-a-elements-and-save-updated-html.cs](./replace-name-attributes-with-id-attributes-on-all-a-elements-and-save-updated-html.cs) |  | Replace name attributes with id attributes on all <a> elements and save updated HTML. |
| [select-all-anchor-elements-queryselectorall-set-target-blank-save.cs](./select-all-anchor-elements-queryselectorall-set-target-blank-save.cs) |  | Select all anchor elements with QuerySelectorAll, set target attribute to '_blank', and sa... |
| [select-list-item-links-via-xpath-write-link-text-to-list-items.cs](./select-list-item-links-via-xpath-write-link-text-to-list-items.cs) | `XPathResult` | Select list item links via XPath and write each link's text to list_items.txt. |
| [select-section-h2-headings-assign-missing-ids-export-id-list.cs](./select-section-h2-headings-assign-missing-ids-export-id-list.cs) |  | Select section > h2 headings, assign missing ids, and export id list to ids.txt. |
| [sort-headings-by-level-generate-nested-ordered-list-insert-nav-toc-save-html.cs](./sort-headings-by-level-generate-nested-ordered-list-insert-nav-toc-save-html.cs) |  | Sort headings by level, generate a nested ordered list, insert as <nav id="toc">, and save... |
| [traverse-dom-from-documentelement-list-anchor-href-attributes-write-to-links-txt.cs](./traverse-dom-from-documentelement-list-anchor-href-attributes-write-to-links-txt.cs) |  | Traverse DOM from DocumentElement, list all anchor href attributes, and write them to link... |
| [update-toc-a-href-using-setattribute-to-match-heading-id-save-html.cs](./update-toc-a-href-using-setattribute-to-match-heading-id-save-html.cs) |  | Update each TOC <a> href to match its heading id using SetAttribute, then save HTML. |
| [use-document-queryselectorall-collect-headings-generate-ids-based-on-heading-text-save-generated-ids.cs](./use-document-queryselectorall-collect-headings-generate-ids-based-on-heading-text-save-generated-ids.cs) |  | Use document.QuerySelectorAll to collect headings, generate IDs based on heading text, and... |
| [use-document-queryselectorall-collect-headings-verify-no-duplicate-ids-save-no-duplicates.cs](./use-document-queryselectorall-collect-headings-verify-no-duplicate-ids-save-no-duplicates.cs) |  | Use document.QuerySelectorAll to collect headings, verify no duplicate IDs, and save as no... |

## Category Statistics
- Total examples: 49
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 49
<!-- AUTOGENERATED:END -->
