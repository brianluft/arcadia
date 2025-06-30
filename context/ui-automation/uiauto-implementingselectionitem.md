# SelectionItem Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**ISelectionItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionitemprovider),
including information about properties, methods, and events. The
**SelectionItem** control pattern is used to support controls that act
as individual, selectable child items of container controls that
implement
[**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider).

For examples of controls that implement this control pattern, see
[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **ISelectionItemProvider**](#required-members-for-iselectionitemprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **SelectionItem** control pattern, note the
following guidelines and conventions:

- Single-selection controls that manage child controls that implement
  [**IRawElementProviderFragmentRoot**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementproviderfragmentroot),
  such as the **Screen Resolution** slider in the **Display Properties**
  dialog for Windows, should implement
  [**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider);
  their children should implement both
  [**IRawElementProviderFragment**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementproviderfragment)
  and
  [**ISelectionItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionitemprovider).

## Required Members for **ISelectionItemProvider**

The following properties, methods, and events are required for
implementing the
[**ISelectionItemProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionitemprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**AddToSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionitemprovider-addtoselection) | Method | None |
| [**IsSelected**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionitemprovider-get_isselected) | Property | None |
| [**RemoveFromSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionitemprovider-removefromselection) | Method | None |
| [**Select**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionitemprovider-select) | Method | None |
| [**SelectionContainer**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionitemprovider-get_selectioncontainer) | Property | None |
| [**UIA_SelectionItem_ElementAddedToSelectionEventId**](uiauto-event-ids.md) | Event | None |
| [**UIA_SelectionItem_ElementRemovedFromSelectionEventId**](uiauto-event-ids.md) | Event | None |
| [**UIA_SelectionItem_ElementSelectedEventId**](uiauto-event-ids.md) | Event | None |

 

If the result of a
[**Select**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-select),
an
[**AddToSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-addtoselection),
or a
[**RemoveFromSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-removefromselection)
is a single selected item, an **ElementSelected** event
([**UIA_SelectionItem_ElementSelectedEventId**](uiauto-event-ids.md))
should be raised; otherwise raise **ElementAddedToSelection**
([**UIA_SelectionItem_ElementAddedToSelectionEventId**](uiauto-event-ids.md))
or **ElementRemovedFromSelection**
([**UIA_SelectionItem_ElementRemovedFromSelectionEventId**](uiauto-event-ids.md))
events as appropriate.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

