# List Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **List** control type.

The **List** control type provides a way to organize a flat group or
groups of items and allows a user to select one or more of those items.
The **List** control type has a loose restriction on what types of child
elements it may contain. This enables UI Automation providers to support
a well-known element for selection containers.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **List** control type.
The UI Automation requirements apply to all list controls where the UI
framework/platform integrates UI Automation support for control types
and control patterns.

This topic contains the following sections.

- [Typical Tree Structure](#typical-tree-structure)
- [Relevant Properties](#relevant-properties)
- [Required Control Patterns and
  Properties](#required-control-patterns-and-properties)
- [Required Events](#required-events)
- [Related topics](#related-topics)

## Typical Tree Structure

The following table depicts a typical control and content view of the UI
Automation tree that pertains to list controls, and describes what can
be contained in each view. For more information about the UI Automation
tree, see [UI Automation Tree Overview](uiauto-treeoverview.md).

[TABLE]

The control view for a control that implements the List control type
(such as a list control) consists of:

- Zero or more items within the list control (items can be based on the
  [ListItem](uiauto-supportlistitemcontroltype.md) or
  [DataItem](uiauto-supportdataitemcontroltype.md) control types)
- Zero or more group controls within a list control
- Zero, one, or two scroll bar controls

The content view of a control that implements the List control type
(such as a list control) consists of:

- Zero or more items within the list control (items can be based on the
  [ListItem](uiauto-supportlistitemcontroltype.md) or
  [DataItem](uiauto-supportdataitemcontroltype.md) control types)
- Zero or more groups within the list control

A list control must not have items that have a hierarchical relationship
other than being grouped together. If the items have children in the UI
Automation tree, then the list container should be based on the
[Tree](uiauto-supporttreecontroltype.md) control type.

The selectable items within the list control will be available from the
descendants in the UI Automation tree of the list control. All items
within the list control must belong to the same selection group. The
selectable items in the list should be exposed as
[ListItem](uiauto-supportlistitemcontroltype.md) (instead of
[DataItem](uiauto-supportdataitemcontroltype.md)) control types.

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to the **List** control type. For more
information about UI Automation properties, see [Retrieving Properties
from UI Automation Elements](uiauto-propertiesforclients.md).

[TABLE]

## Required Control Patterns and Properties

The following table lists the UI Automation control patterns required to
be supported by all list controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern/Pattern Property | Support/Value | Notes |
|----|----|----|
| [**IGridProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-igridprovider) | Depends | Implement the [Grid](uiauto-implementinggrid.md) control pattern when grid navigation needs to be available on an item by item basis. |
| [**IMultipleViewProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-imultipleviewprovider) | Depends | Implement the [MultipleView](uiauto-implementingmultipleview.md) control pattern if the control can support multiple views of the items in the container. |
| [**IScrollProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollprovider) | Depends | Implement the [Scroll](uiauto-implementingscroll.md) control pattern if items in the container are scrollable. |
| [**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider) | Depends | If a control supports the List control type that supports selection, the control must implement the [Selection](uiauto-implementingselection.md) control pattern when a selection state is maintained between the items contained in the control. If the items within the control are not selectable, the [Group](uiauto-supportgroupcontroltype.md) control type can be used. |
| [**CanSelectMultiple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionprovider-get_canselectmultiple) | Depends | List controls can be single or multiple-selection containers. |
| [**IsSelectionRequired**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionprovider-get_isselectionrequired) | Depends | List controls do not always require that an item be selected. |
| [**ITableProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itableprovider) | Never | The [Table](uiauto-implementingtable.md) control pattern is never supported for the **List** control type. If the control needs to support this control pattern, the control should be based on the [DataGrid](uiauto-supportdatagridcontroltype.md) control type. |

## Required Events

The following table lists the UI Automation events that list controls
are required to support. For more information on events, see [UI
Automation Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_LayoutInvalidatedEventId**](uiauto-event-ids.md) | If the layout of child items can be changed, the control must support this event. |
| [**UIA_MultipleViewCurrentViewPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [MultipleView](uiauto-implementingmultipleview.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_Selection_InvalidatedEventId**](uiauto-event-ids.md) | If the control supports the [Selection](uiauto-implementingselection.md) control pattern, it must support this event. |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

------------------------------------------------------------------------

