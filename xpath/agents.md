---
name: xpath
description: C# examples for Xpath using Aspose.HTML for .NET
language: csharp
framework: net10.0
parent: ../AGENTS.md
---

# AGENTS - Xpath

## Persona

You are a C# developer specializing in HTML document conversion and DOM manipulation using Aspose.HTML for .NET,
working within the **Xpath** category.
This folder contains standalone C# examples for Xpath operations.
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
| [evaluate-xpath-a-starts-with-href-in-chapter-html-list-internal-link-hrefs-internal-links.cs](./evaluate-xpath-a-starts-with-href-in-chapter-html-list-internal-link-hrefs-internal-links.cs) | `XPathResult` | Evaluate XPath "//a[starts-with(@href,'#')]" in chapter.html, and list internal link hrefs... |
| [execute-xpath-expression-select-nodes-change-alt-attribute-save-html.cs](./execute-xpath-expression-select-nodes-change-alt-attribute-save-html.cs) | `XPathResult` | Execute an XPath expression to select nodes, change their alt attribute, and save the HTML... |
| [execute-xpath-find-text-nodes-containing-sample-wrap-mark-tags-save.cs](./execute-xpath-find-text-nodes-containing-sample-wrap-mark-tags-save.cs) | `XPathResult` | Execute XPath to find text nodes containing 'sample', wrap them in mark tags, and save. |
| [execute-xpath-select-text-nodes-convert-each-to-uppercase-save-transformed-html.cs](./execute-xpath-select-text-nodes-convert-each-to-uppercase-save-transformed-html.cs) | `XPathResult`, `Converter` | Execute XPath to select text nodes, convert each to uppercase, and save the transformed HT... |
| [extract-section-ids-via-xpath-write-to-sections-ids.cs](./extract-section-ids-via-xpath-write-to-sections-ids.cs) | `XPathResult` | Extract ids of sections with id attributes via XPath and write them to sections_ids.txt. |
| [load-a-local-html-document-compile-an-xpath-that-selects-nodes-with-a-specific-attribute-evaluate-it-and-list-the-attrib.cs](./load-a-local-html-document-compile-an-xpath-that-selects-nodes-with-a-specific-attribute-evaluate-it-and-list-the-attrib.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath that selects nodes with a specific attribute,... |
| [load-an-html-file-evaluate-formidsearchinputtypetextname-xpath-collect-name-attributes-and-save.cs](./load-an-html-file-evaluate-formidsearchinputtypetextname-xpath-collect-name-attributes-and-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//form[@id='search']//input[@type='text']/@name" XPath, colle... |
| [load-html-evaluate-img-alt-logo-xpath-collect-src-save-text-file.cs](./load-html-evaluate-img-alt-logo-xpath-collect-src-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//img[@alt='logo']" XPath, collect Src attributes, and save t... |
| [load-html-evaluate-xpath-string-get-page-title-save.cs](./load-html-evaluate-xpath-string-get-page-title-save.cs) | `HTMLDocument` | Load an HTML file, evaluate XPathResultType.String expression "string(//title)" to get pag... |
| [load-html-file-evaluate-any-xpath-div-class-header-collect-inner-text-save.cs](./load-html-file-evaluate-any-xpath-div-class-header-collect-inner-text-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//div[@class='header']" XPath,... |
| [load-html-file-evaluate-div-featured-xpath-collect-inner-text-save.cs](./load-html-file-evaluate-div-featured-xpath-collect-inner-text-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//div[contains(@class,'featured')]" XPath, collect inner text... |
| [load-html-file-evaluate-footer-a-xpath-collect-href-attributes-save-text-file.cs](./load-html-file-evaluate-footer-a-xpath-collect-href-attributes-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//footer//a" XPath, collect href attributes, and save to a te... |
| [load-html-file-evaluate-h2-xpath-collect-heading-save-text-file.cs](./load-html-file-evaluate-h2-xpath-collect-heading-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//section//h2" XPath, collect heading text, and save to a tex... |
| [load-html-file-evaluate-img-last-xpath-collect-src-image-save.cs](./load-html-file-evaluate-img-last-xpath-collect-src-image-save.cs) | `XPathResult`, `ImageSaveOptions`, `HTMLDocument` | Load an HTML file, evaluate "//img[position()=last()]" XPath, collect Src of last image, a... |
| [load-html-file-evaluate-img-width-greater-200-xpath-collect-src-of-wide-images-save.cs](./load-html-file-evaluate-img-width-greater-200-xpath-collect-src-of-wide-images-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//img[@width>200]" XPath, collect Src of wide images, and sav... |
| [load-html-file-evaluate-img-xpath-collect-src-attributes-save-to-text-file.cs](./load-html-file-evaluate-img-xpath-collect-src-attributes-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//img" XPath, collect Src attributes, and save to a text file... |
| [load-html-file-evaluate-link-stylesheet-href-xpath-collect-href-values-save-to-text-file.cs](./load-html-file-evaluate-link-stylesheet-href-xpath-collect-href-values-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//link[@rel='stylesheet']/@href" XPath, collect href values, ... |
| [load-html-file-evaluate-main-id-xpath-retrieve-tag-name-save-to-text-file.cs](./load-html-file-evaluate-main-id-xpath-retrieve-tag-name-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//*[@id='main']" XPath, retrieve tag name, and save to a text... |
| [load-html-file-evaluate-meta-description-xpath-collect-description-save-text-file.cs](./load-html-file-evaluate-meta-description-xpath-collect-description-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//meta[@name='description']/@content" XPath, collect descript... |
| [load-html-file-evaluate-nav-a-xpath-collect-href-attributes-save-text-file.cs](./load-html-file-evaluate-nav-a-xpath-collect-href-attributes-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//nav//a" XPath, collect href attributes, and save to a text ... |
| [load-html-file-evaluate-p-normalize-space-collect-non-empty-paragraph-text-save.cs](./load-html-file-evaluate-p-normalize-space-collect-non-empty-paragraph-text-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//p[normalize-space()]" XPath, collect non-empty paragraph te... |
| [load-html-file-evaluate-product-div-xpath-collect-inner-text-save-to-text-file.cs](./load-html-file-evaluate-product-div-xpath-collect-inner-text-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//div[@class='product']" XPath, collect inner text, and save ... |
| [load-html-file-evaluate-script-xpath-collect-script-content-save.cs](./load-html-file-evaluate-script-xpath-collect-script-content-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//script[@type='application/ld+json']" XPath, collect script ... |
| [load-html-file-evaluate-span-class-price-xpath-collect-text-save-text-file.cs](./load-html-file-evaluate-span-class-price-xpath-collect-text-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//span[@class='price']" XPath, collect text, and save to a te... |
| [load-html-file-evaluate-table-th-xpath-collect-header-text-save-to-text-file.cs](./load-html-file-evaluate-table-th-xpath-collect-header-text-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//table//th" XPath, collect header text, and save to a text f... |
| [load-html-file-evaluate-table-tr-position-2-xpath-count-cells-per-row-save-counts.cs](./load-html-file-evaluate-table-tr-position-2-xpath-count-cells-per-row-save-counts.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//table/tr[position()=2]" XPath, count cells per row, and sav... |
| [load-html-file-evaluate-xpath-any-div-id-content-p1-collect-text-save-text-file.cs](./load-html-file-evaluate-xpath-any-div-id-content-p1-collect-text-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//div[@id='content']//p[1]" XP... |
| [load-html-file-evaluate-xpath-any-footer-paragraph-collect-text-save-to-text-file.cs](./load-html-file-evaluate-xpath-any-footer-paragraph-collect-text-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//footer//p" XPath, collect te... |
| [load-html-file-evaluate-xpath-any-script-count-nodes-save-count-to-text-file.cs](./load-html-file-evaluate-xpath-any-script-count-nodes-save-count-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//script" XPath, count nodes, ... |
| [load-html-file-evaluate-xpath-any-section-data-section-intro-collect-inner-html-save.cs](./load-html-file-evaluate-xpath-any-section-data-section-intro-collect-inner-html-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//section[@data-section='intro... |
| [load-html-file-evaluate-xpath-article-img-data-lazy-true-collect-src-save-text-file.cs](./load-html-file-evaluate-xpath-article-img-data-lazy-true-collect-src-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//article//img[@data-lazy='tru... |
| [load-html-file-evaluate-xpath-audio-source-urls-collect-and-save.cs](./load-html-file-evaluate-xpath-audio-source-urls-collect-and-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//audio/source/@src" XPath, co... |
| [load-html-file-evaluate-xpath-collect-first-list-items-text-save.cs](./load-html-file-evaluate-xpath-collect-first-list-items-text-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate "//ul/li[1]" XPath, collect text of first list items, and save... |
| [load-html-file-evaluate-xpath-form-input-checkbox-collect-name-attributes-save.cs](./load-html-file-evaluate-xpath-form-input-checkbox-collect-name-attributes-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//form//input[@type='checkbox'... |
| [load-html-file-evaluate-xpath-header-h1-collect-text-save-to-text-file.cs](./load-html-file-evaluate-xpath-header-h1-collect-text-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//header//h1" XPath, collect t... |
| [load-html-file-evaluate-xpath-link-rel-icon-href-collect-href-values-save-text-file.cs](./load-html-file-evaluate-xpath-link-rel-icon-href-collect-href-values-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//link[@rel='icon']/@href" XPa... |
| [load-html-file-evaluate-xpath-meta-content-collect-each-content-value-save.cs](./load-html-file-evaluate-xpath-meta-content-collect-each-content-value-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//meta/@content" XPath, collec... |
| [load-html-file-evaluate-xpath-nav-ul-li-a-collect-hrefs-save-to-text-file.cs](./load-html-file-evaluate-xpath-nav-ul-li-a-collect-hrefs-save-to-text-file.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//nav//ul/li/a" XPath, collect... |
| [load-html-file-evaluate-xpath-table-tr-position-3-collect-cell-values-save.cs](./load-html-file-evaluate-xpath-table-tr-position-3-collect-cell-values-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//table//tr[position()=3]" XPa... |
| [load-html-file-evaluate-xpath-ul-li-last-collect-last-item-text-save.cs](./load-html-file-evaluate-xpath-ul-li-last-collect-last-item-text-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//ul/li[last()]" XPath, collec... |
| [load-html-file-evaluate-xpath-video-source-src-collect-video-source-urls-save.cs](./load-html-file-evaluate-xpath-video-source-src-collect-video-source-urls-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, evaluate XPathResultType.Any expression "//video/source/@src" XPath, co... |
| [load-html-file-select-first-table-contextnode-evaluate-xpath-collect-cell-texts-save.cs](./load-html-file-select-first-table-contextnode-evaluate-xpath-collect-cell-texts-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, select the first table as contextNode, evaluate ".//tr/td" XPath, colle... |
| [load-html-file-select-form-element-contextnode-evaluate-input-text-name-xpath-collect-names-save.cs](./load-html-file-select-form-element-contextnode-evaluate-input-text-name-xpath-collect-names-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, select a form element as contextNode, evaluate ".//input[@type='text']/... |
| [load-html-select-specific-div-contextnode-evaluate-relative-xpath-collect-hrefs-save.cs](./load-html-select-specific-div-contextnode-evaluate-relative-xpath-collect-hrefs-save.cs) | `XPathResult`, `HTMLDocument` | Load an HTML file, select a specific div as contextNode, evaluate ".//a" relative XPath, c... |
| [load-local-html-compile-xpath-select-data-id-nodes-evaluate-list-data-id-values-csv.cs](./load-local-html-compile-xpath-select-data-id-nodes-evaluate-list-data-id-values-csv.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting nodes with a data-id attribute, eva... |
| [load-local-html-document-compile-xpath-expression-evaluate-write-node-count-file.cs](./load-local-html-document-compile-xpath-expression-evaluate-write-node-count-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath expression '//a' with CreateExpression, evalu... |
| [load-local-html-document-compile-xpath-first-heading-evaluate-save-heading-text-to-file.cs](./load-local-html-document-compile-xpath-first-heading-evaluate-save-heading-text-to-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath expression that returns the first heading ele... |
| [load-local-html-document-compile-xpath-meta-description-evaluate-save-text-file.cs](./load-local-html-document-compile-xpath-meta-description-evaluate-save-text-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath that returns the meta description content, ev... |
| [load-local-html-document-compile-xpath-return-document-title-evaluate-save-title-text-file.cs](./load-local-html-document-compile-xpath-return-document-title-evaluate-save-title-text-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath that returns the document title, evaluate it,... |
| [load-local-html-document-compile-xpath-select-active-elements-evaluate-write-ids-to-csv.cs](./load-local-html-document-compile-xpath-select-active-elements-evaluate-write-ids-to-csv.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting elements with class 'active', evalu... |
| [load-local-html-document-compile-xpath-select-all-bold-tags-evaluate-write-concatenated-inner-texts-file.cs](./load-local-html-document-compile-xpath-select-all-bold-tags-evaluate-write-concatenated-inner-texts-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath that selects all bold tags, evaluate it, and ... |
| [load-local-html-document-compile-xpath-select-all-strong-tags-evaluate-write-concatenated-strong-texts-to-file.cs](./load-local-html-document-compile-xpath-select-all-strong-tags-evaluate-write-concatenated-strong-texts-to-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting all strong tags, evaluate it, and w... |
| [load-local-html-document-compile-xpath-select-data-role-elements-attribute-evaluate-list-data-role-values-file.cs](./load-local-html-document-compile-xpath-select-data-role-elements-attribute-evaluate-list-data-role-values-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting elements with a data-role attribute... |
| [load-local-html-document-compile-xpath-select-specific-class-evaluate-write-ids-to-csv.cs](./load-local-html-document-compile-xpath-select-specific-class-evaluate-write-ids-to-csv.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath expression selecting elements with a specific... |
| [load-local-html-document-compile-xpath-selecting-all-img-tags-evaluate-write-src-attributes-to-csv.cs](./load-local-html-document-compile-xpath-selecting-all-img-tags-evaluate-write-src-attributes-to-csv.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting all img tags, evaluate it, and writ... |
| [load-local-html-document-compile-xpath-selecting-elements-with-title-attribute-evaluate-and-write-titles-to-csv-file.cs](./load-local-html-document-compile-xpath-selecting-elements-with-title-attribute-evaluate-and-write-titles-to-csv-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath selecting elements with title attribute, eval... |
| [load-local-html-document-compile-xpath-text-expression-evaluate-save-concatenated-text-content-to-file.cs](./load-local-html-document-compile-xpath-text-expression-evaluate-save-concatenated-text-content-to-file.cs) | `XPathResult`, `HTMLDocument` | Load a local HTML document, compile an XPath expression '//text()' with CreateExpression, ... |
| [load-page-html-evaluate-xpath-iterate-results-write-outer-html-to-spans-html.cs](./load-page-html-evaluate-xpath-iterate-results-write-outer-html-to-spans-html.cs) | `XPathResult`, `HTMLDocument` | Load page.html, evaluate XPath "//*[@class='happy']//span", iterate results, and write eac... |
| [load-supplied-namespace-aware-xml-dom-bind-default-namespace-to-ns-evaluate-ns-dealer-save-selected-names-local-text-rep.cs](./load-supplied-namespace-aware-xml-dom-bind-default-namespace-to-ns-evaluate-ns-dealer-save-selected-names-local-text-rep.cs) |  | Load the supplied namespace-aware XML DOM, bind its default namespace to prefix ns, evalua... |
| [load-xml-evaluate-carid-xpath-model-gt-2005-relative-each-dealer-collect-carids-save.cs](./load-xml-evaluate-carid-xpath-model-gt-2005-relative-each-dealer-collect-carids-save.cs) |  | Load an XML file, evaluate ".//Car[descendant::Model > 2005]/@CarID" relative to each Deal... |
| [load-xml-evaluate-dealer-car-model-greater-2005-price-less-25000-collect-carid-attributes-save.cs](./load-xml-evaluate-dealer-car-model-greater-2005-price-less-25000-collect-carid-attributes-save.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Model > 2005 and descenda... |
| [load-xml-evaluate-dealer-contains-name-auto-collect-name-attributes-save-to-text-file.cs](./load-xml-evaluate-dealer-contains-name-auto-collect-name-attributes-save-to-text-file.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[contains(@Name,'Auto')]" XPath, collect Name attribut... |
| [load-xml-evaluate-xpath-car-model-greater-2010-parent-cars-category-collect-values-save.cs](./load-xml-evaluate-xpath-car-model-greater-2010-parent-cars-category-collect-values-save.cs) | `XPathResult` | Load an XML file, evaluate "//Car[descendant::Model > 2010]/parent::Cars/@Category" XPath,... |
| [load-xml-file-evaluate-car-model-greater-2010-xpath-collect-carids-save.cs](./load-xml-file-evaluate-car-model-greater-2010-xpath-collect-carids-save.cs) | `XPathResult` | Load an XML file, evaluate "//Car[descendant::Model > 2010]/self::Car/@CarID" XPath, colle... |
| [load-xml-file-evaluate-car-modelx-carid-xpath-collect-carids-save.cs](./load-xml-file-evaluate-car-modelx-carid-xpath-collect-carids-save.cs) | `XPathResult` | Load an XML file, evaluate "//Car[descendant::Model = 'ModelX']/@CarID" XPath, collect Car... |
| [load-xml-file-evaluate-car-price-xpath-collect-carids-save-text-file.cs](./load-xml-file-evaluate-car-price-xpath-collect-carids-save-text-file.cs) | `XPathResult` | Load an XML file, evaluate "//Car[descendant::Price > 30000]/@CarID" XPath, collect CarIDs... |
| [load-xml-file-evaluate-car-xpath-feature-count-greater-than-two-collect-car-ids-save.cs](./load-xml-file-evaluate-car-xpath-feature-count-greater-than-two-collect-car-ids-save.cs) | `XPathResult` | Load an XML file, evaluate "//Car[count(descendant::Feature)>2]/@CarID" XPath, collect Car... |
| [load-xml-file-evaluate-dealer-car-model-xpath-collect-dealer-id-save.cs](./load-xml-file-evaluate-dealer-car-model-xpath-collect-dealer-id-save.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Model > 2005]]" XPath, co... |
| [load-xml-file-evaluate-dealer-location-xpath-collect-locations-save-to-text-file.cs](./load-xml-file-evaluate-dealer-location-xpath-collect-locations-save-to-text-file.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer/@Location" XPath, collect locations, and save to a te... |
| [load-xml-file-evaluate-dealer-not-closed-xpath-collect-id-attributes-save.cs](./load-xml-file-evaluate-dealer-not-closed-xpath-collect-id-attributes-save.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[not(@Closed='true')]" XPath, collect ID attributes, a... |
| [load-xml-file-evaluate-dealer-starts-with-name-a-xpath-collect-name-attributes-save.cs](./load-xml-file-evaluate-dealer-starts-with-name-a-xpath-collect-name-attributes-save.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[starts-with(@Name,'A')]" XPath, collect Name attribut... |
| [load-xml-file-evaluate-dealer-xpath-collect-dealer-ids-save.cs](./load-xml-file-evaluate-dealer-xpath-collect-dealer-ids-save.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer[descendant::Car[descendant::Price > 50000]]" XPath, c... |
| [load-xml-file-evaluate-dealer-xpath-collect-dealer-name-attribute-save-to-text-file.cs](./load-xml-file-evaluate-dealer-xpath-collect-dealer-name-attribute-save-to-text-file.cs) | `XPathResult` | Load an XML file, evaluate "//Dealer" XPath, collect Dealer/@Name, and save to a text file... |
| [load-xml-file-evaluate-xpath-collect-dealer-names-save.cs](./load-xml-file-evaluate-xpath-collect-dealer-names-save.cs) | `XPathResult` | Load an XML file, evaluate "//Car[descendant::Model > 2010]/ancestor::Dealer/@Name" XPath,... |
| [load-xml-file-multiple-namespaces-create-resolver-evaluate-ns1-car-ns2-feature-xpath-collect-feature-values-save.cs](./load-xml-file-multiple-namespaces-create-resolver-evaluate-ns1-car-ns2-feature-xpath-collect-feature-values-save.cs) | `XPathResult` | Load an XML file with multiple namespaces, create resolver, evaluate "//ns1:Car/ns2:Featur... |
| [load-xml-file-namespace-prefix-ns-create-resolver-evaluate-ns-dealer-xpath-collect-ids-save.cs](./load-xml-file-namespace-prefix-ns-create-resolver-evaluate-ns-dealer-xpath-collect-ids-save.cs) | `XPathResult` | Load an XML file with namespace prefix "ns", create resolver, evaluate "//ns:Dealer" XPath... |
| [load-xml-file-select-car-node-as-contextnode-evaluate-feature-xpath-collect-feature-values-save.cs](./load-xml-file-select-car-node-as-contextnode-evaluate-feature-xpath-collect-feature-values-save.cs) | `XPathResult` | Load an XML file, select a Car node as contextNode, evaluate ".//Feature" XPath, collect f... |
| [load-xml-select-dealer-node-evaluate-car-model-greater-2005-collect-carids-save.cs](./load-xml-select-dealer-node-evaluate-car-model-greater-2005-collect-carids-save.cs) |  | Load XML, select Dealer node as context, evaluate ".//Car[descendant::Model > 2005]/@CarID... |
| [locate-paragraphs-containing-chapter-in-page-html-via-xpath-and-write-text-to-chapters-txt.cs](./locate-paragraphs-containing-chapter-in-page-html-via-xpath-and-write-text-to-chapters-txt.cs) | `XPathResult` | Locate paragraphs containing "Chapter" in page.html via XPath and write their text to chap... |
| [obtain-ixpathresult-by-calling-document-evaluate-for-img-reuse-for-div-class-product-and-save-each-count.cs](./obtain-ixpathresult-by-calling-document-evaluate-for-img-reuse-for-div-class-product-and-save-each-count.cs) |  | Obtain an IXPathResult by calling Document.Evaluate for "//img", reuse it for "//div[@clas... |
| [obtain-ixpathresult-calling-document-evaluate-dealer-xml-reuse-car-save-total-count.cs](./obtain-ixpathresult-calling-document-evaluate-dealer-xml-reuse-car-save-total-count.cs) |  | Obtain an IXPathResult by calling Document.Evaluate for "//Dealer" in XML, reuse for "//Ca... |
| [run-xpath-find-nodes-with-class-active-add-data-status-attribute-save-html.cs](./run-xpath-find-nodes-with-class-active-add-data-status-attribute-save-html.cs) | `XPathResult` | Run XPath to find nodes with class 'active', add data-status attribute, and save the HTML. |
| [run-xpath-select-elements-id-starting-item-rename-ids-prefix-new-and-save.cs](./run-xpath-select-elements-id-starting-item-rename-ids-prefix-new-and-save.cs) | `XPathResult` | Run XPath to select elements with id starting 'item', rename ids with prefix 'new_', and s... |
| [run-xpath-select-table-rows-assign-class-row-each-save-html.cs](./run-xpath-select-table-rows-assign-class-row-each-save-html.cs) | `XPathResult` | Run XPath to select table rows, assign class 'row' to each, and save the HTML. |
| [use-xpath-find-elements-with-title-attribute-copy-title-to-data-title-attribute-save.cs](./use-xpath-find-elements-with-title-attribute-copy-title-to-data-title-attribute-save.cs) | `XPathResult` | Use XPath to find elements with title attribute, copy title to data-title attribute, and s... |
| [use-xpath-find-span-elements-containing-important-wrap-strong-tags-save.cs](./use-xpath-find-span-elements-containing-important-wrap-strong-tags-save.cs) | `XPathResult` | Use XPath to find span elements containing 'important', wrap them in strong tags, and save... |
| [use-xpath-select-divs-without-data-loaded-attribute-set-true-save.cs](./use-xpath-select-divs-without-data-loaded-attribute-set-true-save.cs) | `XPathResult` | Use XPath to select divs without data-loaded attribute, set it to true, and save. |

## Category Statistics
- Total examples: 87
- Failed: 0
- Pass rate: 100.0%

## Key API Surface

- `Converter`
- `HTMLDocument`
- `HTMLSaveOptions`

## Failed Tasks

All tasks passed ✅

<!-- AUTOGENERATED:START -->
Updated: 2026-12-09 | Examples: 87
<!-- AUTOGENERATED:END -->
