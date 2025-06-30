# Window Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **Window** control type.

The window control consists of the window frame, which contains child
objects such as title bar, client, and other objects.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **Window** control
type. The UI Automation requirements apply to all window controls where
the UI framework/platform integrates UI Automation support for control
types and control patterns.

This topic contains the following sections.

- [Typical Tree Structure](#typical-tree-structure)
- [Relevant Properties](#relevant-properties)
- [Required Control Patterns](#required-control-patterns)
- [Required Events](#required-events)
- [Related topics](#related-topics)

## Typical Tree Structure

The following table depicts a typical control and content view of the UI
Automation tree that pertains to window controls and describes what can
be contained in each view. For more information about the UI Automation
tree, see [UI Automation Tree Overview](uiauto-treeoverview.md).

[TABLE]

 

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to window controls. For more
information about UI Automation properties, see [Retrieving Properties
from UI Automation Elements](uiauto-propertiesforclients.md).

| UI Automation Property | Value | Notes |
|----|----|----|
| [**UIA_AutomationIdPropertyId**](uiauto-automation-element-propids.md) | See notes. | The value of this property must be unique among all peer elements in the raw view of the UI Automation tree. |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) | See notes. | The outermost rectangle that contains the whole control. |
| [**UIA_ClickablePointPropertyId**](uiauto-automation-element-propids.md) | See notes. | The window control must have a clickable point that causes the window to become selected or unselected. |
| [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | **Window** | This value is the same for all UI frameworks. |
| [**UIA_IsContentElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The window control is always included in the content view of the UI Automation tree. |
| [**UIA_IsControlElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The window control is always included in the control view of the UI Automation tree. |
| [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md) | See notes. | If the control can receive keyboard focus, it must support this property. |
| [**UIA_LabeledByPropertyId**](uiauto-automation-element-propids.md) | NULL | Window controls do not have a static window label. |
| [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) | See notes. | Localized string corresponding to the **Window** control type. The default value is "window" for en-US or English (United States). |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) | See notes. | The window control always contains a primary window element that relates to what the user would associate as the most semantic identifier for the item. |

 

## Required Control Patterns

The following table lists the UI Automation control patterns required to
be supported by window controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern/Pattern Property | Support/Value | Notes |
|----|----|----|
| [**IDockProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-idockprovider) | Conditional | The [Dock](uiauto-implementingdock.md) control pattern must be supported if the window can be docked. |
| [**ITransformProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itransformprovider) | Required | The [Transform](uiauto-implementingtransform.md) control pattern enables the window to be moved, resized, or rotated on the screen. (Does not apply to Windows Store apps.) |
| [**IWindowProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iwindowprovider) | Required | The [Window](uiauto-implementingwindow.md) control pattern enables specific operations for the window. |

 

## Required Events

The following table lists the UI Automation events that **Window**
controls are required to support. For more information on events, see
[UI Automation Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AsyncContentLoadedEventId**](uiauto-event-ids.md) |  |
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_LayoutInvalidatedEventId**](uiauto-event-ids.md) |  |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_ScrollHorizontallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollHorizontalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_ScrollVerticalViewSizePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Scroll](uiauto-implementingscroll.md) control pattern, it must support this event. |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_Window_WindowClosedEventId**](uiauto-event-ids.md) |  |
| [**UIA_Window_WindowOpenedEventId**](uiauto-event-ids.md) |  |
| [**UIA_WindowWindowVisualStatePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [**WindowVisualState**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationwindowpattern-get_cachedwindowvisualstate) property of the [Window](uiauto-implementingwindow.md) control pattern, this event must be supported. |

 

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

 

 

------------------------------------------------------------------------

