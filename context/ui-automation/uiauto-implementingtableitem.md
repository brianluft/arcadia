# TableItem Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**ITableItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableitemprovider),
including information about methods. The **TableItem** control pattern
is used to support child controls of containers that implement
[**ITableProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableprovider).

Access to individual cell functionality is provided by the required,
concurrent implementation of
[**IGridItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igriditemprovider).
This control pattern is analogous to **IGridItemProvider** with the
distinction that any control implementing
[**ITableItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableitemprovider)
must programmatically expose the relationship between the individual
cell and its row and column information. For examples of controls that
implement this control pattern, see [Control Types and Their Supported
Control Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **ITableItemProvider**](#required-members-for-itableitemprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **TableItem** control pattern, note the following
guidelines and conventions:

- For related grid item functionality, see [GridItem Control
  Pattern](uiauto-implementinggriditem.md).

## Required Members for **ITableItemProvider**

The following methods are required for implementing the
[**ITableItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableitemprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**GetColumnHeaderItems**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itableitemprovider-getcolumnheaderitems) | Method | None |
| [**GetRowHeaderItems**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-itableitemprovider-getrowheaderitems) | Method | None |

 

This control pattern has no associated properties or events.

## Related topics

**Conceptual**

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[Table Control Pattern](uiauto-implementingtable.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

