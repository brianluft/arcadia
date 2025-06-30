# ProgressBar Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **ProgressBar** control type.

Progress bar controls indicate the progress of a lengthy operation. The
control consists of a rectangle that is gradually filled with the system
highlight color as an operation progresses.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **ProgressBar** control
type. The UI Automation requirements apply to all progress bar controls
where the UI framework/platform integrates UI Automation support for
control types and control patterns.

This topic contains the following sections.

- [Typical Tree Structure](#typical-tree-structure)
- [Relevant Properties](#relevant-properties)
- [Required Control Patterns](#required-control-patterns)
- [Required Events](#required-events)
- [Related topics](#related-topics)

## Typical Tree Structure

The following table depicts a typical control and content view of the UI
Automation tree that pertains to progress bar controls and describes
what can be contained in each view. For more information about the UI
Automation tree, see [UI Automation Tree
Overview](uiauto-treeoverview.md).

[TABLE]

The progress bar controls do not have any children in the control or
content view of the UI Automation tree.

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to progress bars. For more information
about UI Automation properties, see [Retrieving Properties from UI
Automation Elements](uiauto-propertiesforclients.md).

| UI Automation Property | Value | Notes |
|----|----|----|
| [**UIA_AutomationIdPropertyId**](uiauto-automation-element-propids.md) | See notes. | The value of this property must be unique among all peer elements in the raw view of the UI Automation tree. |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) | See notes. | The outermost rectangle that contains the whole control. |
| [**UIA_ClickablePointPropertyId**](uiauto-automation-element-propids.md) | See notes. | Supported if there is a bounding rectangle. If not every point within the bounding rectangle is clickable, and the element performs specialized hit testing, override and provide a clickable point. |
| [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | **ProgressBar** |  |
| [**UIA_IsContentElementPropertyId**](uiauto-automation-element-propids.md) | **TRUE** | The progress bar control is always included in the content view of the UI Automation tree. |
| [**UIA_IsControlElementPropertyId**](uiauto-automation-element-propids.md) | **TRUE** | The progress bar control is always included in the control view of the UI Automation tree. |
| [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md) | See notes. | If the control can receive keyboard focus, it must support this property. |
| [**UIA_LabeledByPropertyId**](uiauto-automation-element-propids.md) | See notes. | If there is a static text label, this property must expose a reference to that control. |
| [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) | See notes. | Localized string corresponding to the **ProgressBar** control type. The default value is "progress bar" for en-US or English (United States). |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) | See notes. | The progress bar control typically gets its name from a static text label. If there is not a static text label the application developer must expose a value for the Name property. |

 

## Required Control Patterns

The following table lists the UI Automation control patterns required to
be supported by progress bar controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern/Pattern Property | Support/Value | Notes |
|----|----|----|
| [**IRangeValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irangevalueprovider) | Depends | Progress bar controls that take a numeric range must implement the [RangeValue](uiauto-implementingrangevalue.md) control pattern. |
| [**Minimum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_minimum) | Depends | The value of this property is the minimum value that the control can be set to. This value should be less than [**Maximum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_maximum). |
| [**Maximum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_maximum) | Depends | The value of this property is the maximum value that the control can be set to. This value should be greater than [**Minimum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_minimum). |
| [**SmallChange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_smallchange) | **NaN** | This property is not required because progress bar controls are read-only. |
| [**LargeChange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_largechange) | **NaN** | This property is not required because progress bar controls are read-only. |
| [**IValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ivalueprovider) | Depends | Progress bar controls that give a textual indication of progress must implement the [Value](uiauto-implementingvalue.md) control pattern. |
| [**IsReadOnly**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ivalueprovider-get_isreadonly) | **TRUE** | The value for this property is always **TRUE**. |
| [**Value**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-ivalueprovider-get_value) | See notes. | This property exposes textual progress of a progress bar control. |

 

## Required Events

The following table lists the UI Automation events that progress bars
are required to support. For more information on events, see [UI
Automation Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_RangeValueValuePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [RangeValue](uiauto-implementingrangevalue.md) control pattern, it must support this event. |
| [**UIA_ValueValuePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Value](uiauto-implementingvalue.md) control pattern, it must support this event. |

 

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

 

 

------------------------------------------------------------------------

