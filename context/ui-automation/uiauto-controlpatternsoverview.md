# UI Automation Control Patterns Overview

- 2020-08-19

Feedback

## In this article

A *control pattern* is an interface implementation that exposes a
particular aspect of a control's functionality to Microsoft UI
Automation client applications. Clients use the properties and methods
exposed through a control pattern to retrieve information about a
particular capability of the control, or to manipulate a particular
aspect of the control's behavior. For example, a control that presents a
tabular interface uses the [Grid](uiauto-implementinggrid.md) control
pattern to expose the number of rows and columns in the table, and to
enable a client to retrieve items from the table.

UI Automation uses control patterns to represent common control
behaviors. For example, you use the
[Invoke](uiauto-implementinginvoke.md) control pattern for controls
that can be invoked, such as buttons, and the
[Scroll](uiauto-implementingscroll.md) control pattern for controls
that have scroll bars, such as list boxes, list views, or combo boxes.
Because each control pattern represents a separate functionality,
control patterns can be combined to describe the full set of
functionality supported by a particular control.

Note

An aggregate control is built with child controls that provide the user
interface for functionality that is exposed by the parent, and the
parent should implement all control patterns that are typically
associated with its child controls. In turn, those same control patterns
are not required to be implemented by the child controls.

 

This topic contains the following sections:

- [UI Automation Control Pattern
  Components](#ui-automation-control-pattern-components)
- [Control Patterns in Providers and
  Clients](#control-patterns-in-providers-and-clients)
- [Dynamic Control Patterns](#dynamic-control-patterns)
- [Control Patterns and Related
  Interfaces](#control-patterns-and-related-interfaces)
- [Related topics](#related-topics)

## UI Automation Control Pattern Components

Control patterns support methods, properties, events, and relationships
that are required to define a discrete piece of functionality available
in a control.

- The methods allow UI Automation clients to manipulate the control.
- The properties and events provide information about the functionality
  and state of the control.
- The relationship between a UI Automation element and its parent,
  children, and siblings describes the element structure in the UI
  Automation tree.

Control patterns relate to controls similar to the way interfaces relate
to Component Object Model (COM) objects. In COM, you can query an object
to ask what interfaces it supports, and then use those interfaces to
access functionality. In UI Automation, clients can ask a control which
control patterns it supports, and then interact with the control through
the properties, methods, events, and structures exposed by the supported
control patterns.

## Control Patterns in Providers and Clients

UI Automation providers implement control pattern interfaces to expose
the appropriate behavior for a specific piece of functionality that is
supported by the control. These interfaces are not directly exposed to
clients, but are used by the UI Automation core to implement another set
of client interfaces. For example, a provider exposes scrolling
functionality to UI Automation through
[**IScrollProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollprovider),
and UI Automation exposes the functionality to clients through
[**IUIAutomationScrollPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationscrollpattern).

## Dynamic Control Patterns

Some controls do not always support the same set of control patterns.
For example, a multiline edit control enables vertical scrolling only
when it contains more lines of text than can be displayed in its
viewable area. Scrolling is disabled when enough text is removed so that
scrolling is no longer required. For this example,
[**IUIAutomationScrollPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationscrollpattern)
is supported dynamically, depending on the how much text is in the edit
box.

## Control Patterns and Related Interfaces

The following table describes the UI Automation control patterns. The
table also lists the provider interfaces used to implement the control
patterns, and the client interfaces used to access them.

| Name | Provider interface | Client interface | Description |
|----|----|----|----|
| [Annotation](uiauto-implementingannotation.md) | [**IAnnotationProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iannotationprovider) | [**IUIAutomationAnnotationPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationannotationpattern) | Used to expose the properties of an annotation in a document, for example comments in the margin that are connected to document text. |
| [Dock](uiauto-implementingdock.md) | [**IDockProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-idockprovider) | [**IUIAutomationDockPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationdockpattern) | Used for controls that can be docked in a docking container, for example, toolbars or tool palettes. |
| [Drag](https://learn.microsoft.com/en-us/windows/desktop/WinAuto/uiauto-implementingdrag) | [**IDragProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-idragprovider) | [**IUIAutomationDragPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationdragpattern) | Used to support draggable controls, or controls with draggable items. |
| [DropTarget](https://learn.microsoft.com/en-us/windows/desktop/WinAuto/uiauto-implementingdroptarget) | [**IDropTargetProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-idroptargetprovider) | [**IUIAutomationDropTargetPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationdroptargetpattern) | Used to support controls that can be the target of a drag-and-drop operation. |
| [ExpandCollapse](uiauto-implementingexpandcollapse.md) | [**IExpandCollapseProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iexpandcollapseprovider) | [**IUIAutomationExpandCollapsePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationexpandcollapsepattern) | Used for controls that can be expanded or collapsed, for example, menu items in an application, such as the File menu. |
| [Grid](uiauto-implementinggrid.md) | [**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider) | [**IUIAutomationGridPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationgridpattern) | Used for controls that support grid functionality, such as sizing and moving to a specified cell, for example, the large icon view in Windows Explorer or simple tables in Microsoft Office Word. |
| [GridItem](uiauto-implementinggriditem.md) | [**IGridItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igriditemprovider) | [**IUIAutomationGridItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationgriditempattern) | Used for controls that have cells in grids. The individual cells should support the GridItem pattern, for example, each cell in Windows Explorer detail view. |
| [Invoke](uiauto-implementinginvoke.md) | [**IInvokeProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iinvokeprovider) | [**IUIAutomationInvokePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationinvokepattern) | Used for controls that can be invoked, such as buttons. |
| [ItemContainer](uiauto-implementingitemcontainer.md) | [**IItemContainerProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iitemcontainerprovider) | [**IUIAutomationItemContainerPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationitemcontainerpattern) | Used for controls that can contain other items. |
| [LegacyIAccessible](uiauto-implementinglegacyiaccessible.md) | [**ILegacyIAccessibleProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ilegacyiaccessibleprovider) | [**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern) | Used to expose Microsoft Active Accessibility properties and methods to UI Automation clients. |
| [MultipleView](uiauto-implementingmultipleview.md) | [**IMultipleViewProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-imultipleviewprovider) | [**IUIAutomationMultipleViewPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationmultipleviewpattern) | Used for controls that can switch between multiple representations of the same set of information, data, or children, for example, a list-view control where data is available in thumbnail, tile, icon, list, or detail views. |
| [ObjectModel](uiauto-implementingobjectmodel.md) | [**IObjectModelProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-iobjectmodelprovider) | [**IUIAutomationObjectModelPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationobjectmodelpattern) | Used to expose a pointer to the underlying object model of a document. This control pattern allows a client to navigate from a UI Automation element into the underlying object model. |
| [RangeValue](uiauto-implementingrangevalue.md) | [**IRangeValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irangevalueprovider) | [**IUIAutomationRangeValuePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationrangevaluepattern) | Used for controls that have a range of values. For example, a spinner control that displays years might have a range of 1900—2010, while a spinner control that displays months would have a range of 1—12. |
| [Scroll](uiauto-implementingscroll.md) | [**IScrollProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollprovider) | [**IUIAutomationScrollPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationscrollpattern) | Used for controls that can scroll when there is more information than can be displayed in the viewable area of the control. |
| [ScrollItem](uiauto-implementingscrollitem.md) | [**IScrollItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollitemprovider) | [**IUIAutomationScrollItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationscrollitempattern) | Used for controls that have individual items in a list that scrolls, for example, a list control in a combo box control. |
| [Selection](uiauto-implementingselection.md) | [**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider) | [**IUIAutomationSelectionPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationselectionpattern) | Used for selection container controls, for example, list boxes and combo boxes. |
| [SelectionItem](uiauto-implementingselectionitem.md) | [**ISelectionItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionitemprovider) | [**IUIAutomationSelectionItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationselectionitempattern) | Used for individual items in selection container controls, such as list boxes and combo boxes. |
| [Spreadsheet](uiauto-implementingspreadsheet.md) | [**ISpreadsheetProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-ispreadsheetprovider) | [**IUIAutomationSpreadsheetPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationspreadsheetpattern) | Used to expose the contents of a spreadsheet or other grid-based document. Controls that implement the Spreadsheet control pattern should also implement the Grid control pattern. |
| [SpreadsheetItem](uiauto-implementingspreadsheetitem.md) | [**ISpreadsheetItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-ispreadsheetitemprovider) | [**IUIAutomationSpreadsheetItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationspreadsheetitempattern) | Used to expose the properties of a cell in a spreadsheet or other grid-based document. Controls that implement the SpreadsheetItem control pattern should also implement the GridItem control pattern. |
| [Styles](https://learn.microsoft.com/en-us/windows/desktop/WinAuto/uiauto-implementingstyles) | [**IStylesProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-istylesprovider) | [**IUIAutomationStylesPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationstylespattern) | Used to describe a UI element that has a specific style, fill color, fill pattern, or shape. |
| [SynchronizedInput](uiauto-implementingsynchronizedinput.md) | [**ISynchronizedInputProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-isynchronizedinputprovider) | [**IUIAutomationSynchronizedInputPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationsynchronizedinputpattern) | Used for controls that accept keyboard or mouse input. |
| [Table](uiauto-implementingtable.md) | [**ITableProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableprovider) | [**IUIAutomationTablePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtablepattern) | Used for controls that have a grid and header information. |
| [TableItem](uiauto-implementingtableitem.md) | [**ITableItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableitemprovider) | [**IUIAutomationTableItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtableitempattern) | Used for items in a table. |
| [Text](uiauto-implementingtextandtextrange.md) | [**ITextProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itextprovider) | [**IUIAutomationTextPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtextpattern) | Used for edit controls and documents that expose textual information. |
| TextEdit | [**ITextEditProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itexteditprovider) | [**IUIAutomationTextEditPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtexteditpattern) | Used for edit controls that modify text programmatically, for example a control that performs auto-correction or enables input composition. |
| [TextChild](textchild-control-pattern.md) | [**ITextChildProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nn-uiautomationcore-itextchildprovider) | [**IUIAutomationTextChildPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationclient/nn-uiautomationclient-iuiautomationtextchildpattern) | Used to access an element’s nearest ancestor that supports the Text control pattern. |
| [TextRange](uiauto-implementingtextandtextrange.md) | [**ITextRangeProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itextrangeprovider) | [**IUIAutomationTextRange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtextrange) | Used for retrieving textual content, text attributes, and embedded objects from text-based controls such as edit controls and documents. |
| [Toggle](uiauto-implementingtoggle.md) | [**IToggleProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itoggleprovider) | [**IUIAutomationTogglePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtogglepattern) | Used for controls where the state can be toggled, for example, check boxes and checkable menu items. |
| [Transform](uiauto-implementingtransform.md) | [**ITransformProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itransformprovider) | [**IUIAutomationTransformPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtransformpattern) | Used for controls that can be resized, moved, and rotated. Typical uses for the Transform control pattern are in designers, forms, graphical editors, and drawing applications. |
| [Value](uiauto-implementingvalue.md) | [**IValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ivalueprovider) | [**IUIAutomationValuePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationvaluepattern) | Used for controls that have a value that does not lie within a specified range, for example, a date-time picker. |
| [VirtualizedItem](uiauto-implementingvirtualizeditem.md) | [**IVirtualizedItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ivirtualizeditemprovider) | [**IUIAutomationVirtualizedItemPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationvirtualizeditempattern) | Used for controls that work with items in a virtual list. |
| [Window](uiauto-implementingwindow.md) | [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider) | [**IUIAutomationWindowPattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationwindowpattern) | Used for windows. Examples are top-level application windows, multiple-document interface (MDI) child windows, and dialog boxes. |

 

## Related topics

**Conceptual**

[Implementing UI Automation Control
Patterns](uiauto-implementinguiautocontrolpatterns.md)

[Control Pattern Mapping for UI Automation
Clients](uiauto-controlpatternmapping.md)

 

 

------------------------------------------------------------------------

