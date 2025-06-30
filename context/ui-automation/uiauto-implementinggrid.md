# Grid Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider),
including information about properties and methods. The **Grid** control
pattern is used to support controls that act as containers for a
collection of child elements.

The children of this element must implement
[**IGridItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igriditemprovider)
and be organized in a two-dimensional logical coordinate system that can
be traversed by row and column. For examples of controls that implement
this control pattern, see [Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **IGridProvider**](#required-members-for-igridprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **Grid** control pattern, note the following
guidelines and conventions:

- Grid coordinates are zero-based with the upper left (or upper right
  cell depending on locale) having coordinates (0,0).

- If a cell is empty, a Microsoft UI Automation element must still be
  returned in order to support the
  [**IGridItemProvider::ContainingGrid**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igriditemprovider-get_containinggrid)
  property for that cell. This is possible when the layout of child
  elements in the grid is similar to a ragged array (see example below).

  ![example of a grid control with empty
  coordinates](https://learn.microsoft.com/en-us/windows/win32/winauto/images/grid.png)

- A grid with a single item is still required to implement
  [**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider)
  if it is logically considered to be a grid. The number of child items
  in the grid is immaterial.

- Hidden rows and columns, depending on the provider implementation, may
  be loaded in the UI Automation tree and will therefore be reflected in
  the
  [**IGridProvider::RowCount**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igridprovider-get_rowcount)
  and
  [**ColumnCount**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igridprovider-get_columncount)
  properties. If the hidden rows and columns have not yet been loaded,
  they should not be counted.

- [**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider)
  does not enable active manipulation of a grid;
  [**ITransformProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itransformprovider)
  must be implemented to enable this functionality.

- Use a
  [**IUIAutomationStructureChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationstructurechangedeventhandler)
  to listen for structural or layout changes to the grid such as cells
  that have been added, removed, or merged.

- Use a
  [**IUIAutomationFocusChangedEventHandler**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationfocuschangedeventhandler)
  to track traversal through the items or cells of a grid.

## Required Members for **IGridProvider**

The following properties and methods are required for implementing the
[**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**RowCount**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igridprovider-get_rowcount) | Property | None |
| [**ColumnCount**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igridprovider-get_columncount) | Property | None |
| [**GetItem**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-igridprovider-getitem) | Method | None |

 

This control pattern has no associated events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[GridItem Control Pattern](uiauto-implementinggriditem.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

