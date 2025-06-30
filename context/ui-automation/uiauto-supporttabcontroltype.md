# Tab Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **Tab** control type.

A tab control is analogous to the dividers in a notebook or the labels
in a file cabinet. By using a tab control, an application can define
multiple pages for the same area of a window or dialog box.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **Tab** control type.
The UI Automation requirements apply to all tab controls where the UI
framework/platform integrates UI Automation support for control types
and control patterns.

This topic contains the following sections.

- [Typical Tree Structure](#typical-tree-structure)
- [Relevant Properties](#relevant-properties)
- [Required Control Patterns](#required-control-patterns)
- [Required Events](#required-events)
- [Related topics](#related-topics)

## Typical Tree Structure

The following table depicts a typical control and content view of the UI
Automation tree that pertains to tab controls and describes what can be
contained in each view. For more information about the UI Automation
tree, see [UI Automation Tree Overview](uiauto-treeoverview.md).

[TABLE]

 

Tab controls have child UI Automation elements based on the
[TabItem](uiauto-supporttabitemcontroltype.md) control type. When tab
items are grouped (for example, as in Microsoft Office applications) the
**Tab** control type can also host **Groups** control types for the
grouped tab items, as the following tree structure shows.

[TABLE]

 

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to tab controls. For more information
about UI Automation properties, see [Retrieving Properties from UI
Automation Elements](uiauto-propertiesforclients.md).

| UI Automation Property | Value | Notes |
|----|----|----|
| [**UIA_AutomationIdPropertyId**](uiauto-automation-element-propids.md) | See notes. | The value of this property must be unique among all peer elements in the raw view of the UI Automation tree. |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) | See notes. | The outermost rectangle that contains the whole control. |
| [**UIA_ClickablePointPropertyId**](uiauto-automation-element-propids.md) | No | The tab control does not have clickable points. |
| [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | **Tab** |  |
| [**UIA_IsContentElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The tab control is always included in the content view of the UI Automation tree. |
| [**UIA_IsControlElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The tab control is always included in the control view of the UI Automation tree. |
| [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md) | TRUE | The Tab control type must be able to receive keyboard focus. Typically, a UI Automation client calls [**IUIAutomationElement::SetFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-setfocus) on a tab control and one of its items will forward the keyboard focus to the tab control. It is possible for some tab containers to take focus without setting focus to one of its items. |
| [**UIA_LabeledByPropertyId**](uiauto-automation-element-propids.md) | See notes. | Tab controls typically have a static text label that is exposed through this property. |
| [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) | See notes. | Localized string corresponding to the **Tab** control type. The default value is "tab" for en-US or English (United States). |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) | See notes. | The tab control rarely requires a **Name** property. |
| [**UIA_OrientationPropertyId**](uiauto-automation-element-propids.md) | See notes. | The tab control must always indicate whether it is positioned horizontally or vertically. |

 

## Required Control Patterns

The following table lists the UI Automation control patterns required to
be supported by all tab controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern/Pattern Property | Support/Value | Notes |
|----|----|----|
| [**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider) | Required | All tab controls must support the [Selection](uiauto-implementingselection.md) control pattern. |
| [**IsSelectionRequired**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionprovider-get_isselectionrequired) | TRUE | Tab controls always require that a selection be made. |
| [**CanSelectMultiple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-iselectionprovider-get_canselectmultiple) | FALSE | Tab controls are always single-selection containers. |
| [**IScrollProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iscrollprovider) | Depends | The [Scroll](uiauto-implementingscroll.md) control pattern must be supported if the tab control has widgets that allow for a set of tab items to be scrolled through. |

 

## Required Events

The following table lists the UI Automation events that tab controls are
required to support. For more information on events, see [UI Automation
Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_ScrollHorizontallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |

 

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

 

 

------------------------------------------------------------------------

