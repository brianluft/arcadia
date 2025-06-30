# SpreadsheetItem Control Pattern

- 2020-08-19

Feedback

## In this article

Describes guidelines and conventions for implementing
[**ISpreadsheetItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ispreadsheetitemprovider),
including information about properties and methods. The
**SpreadsheetItem** control pattern is used to expose the properties of
a cell in a spreadsheet or other grid-based document.

The **SpreadsheetItem** control pattern is closely related to the
[GridItem](uiauto-implementinggriditem.md) control pattern; controls
that implement the **SpreadsheetItem** control pattern should also
implement the GridItem control pattern. Controls can also implement the
[TableItem](uiauto-implementingtableitem.md) control pattern, if
appropriate. For examples of controls that implement these control
patterns, see [Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **ISpreadsheetItemProvider**](#required-members-for-ispreadsheetitemprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **SpreadsheetItem** control pattern, note the
following guidelines and conventions:

- When implementing the
  [**ISpreadsheetItemProvider::GetAnnotationObjects**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationobjects)
  and
  [**ISpreadsheetItemProvider::GetAnnotationTypes**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationtypes)
  methods, please refer to the
  [**IAnnotationProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iannotationprovider)
  documentation. These methods both return arrays to enable providers to
  support multiple annotations on a single cell.
- Some kinds of annotations do not require a full implementation of the
  [**IAnnotationProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iannotationprovider)
  interface. For example, a simple spelling-error indicator could be
  represented by having
  [**GetAnnotationTypes**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationtypes)
  return a text attribute identifier of
  [**AnnotationType_SpellingError**](uiauto-annotation-type-identifiers.md),
  and having
  [**GetAnnotationObjects**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationobjects)
  return a null value.

## Required Members for **ISpreadsheetItemProvider**

The following properties and methods are required for implementing the
[**ISpreadsheetItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ispreadsheetitemprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**Formula**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-get_formula) | Property | Implementing a separate [**Formula**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-get_formula) property is necessary because a cell’s [Value](value-property.md) property typically returns the computed value of the cell. The **Formula** property should be **NULL** if no formula is set. |
| [**GetAnnotationObjects**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationobjects) | Method | Returns an array of element providers that refer to the annotations linked to this cell. Pointers within the array can be null if an annotation does not have a linked provider. |
| [**GetAnnotationTypes**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationtypes) | Method | Returns an array of annotation type identifiers that describe the annotations on this cell. The array must be the same size as the array returned by [**GetAnnotationObjects**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-ispreadsheetitemprovider-getannotationobjects). |

 

This control pattern has no associated events.

## Related topics

**Conceptual**

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[Spreadsheet Control Pattern](uiauto-implementingspreadsheet.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

