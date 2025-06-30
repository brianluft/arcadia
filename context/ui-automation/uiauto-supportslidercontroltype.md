# Slider Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **Slider** control type.

A slider control is a composite control with buttons that enable a user
to set a numerical range or select from a set of items.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **Slider** control
type. The UI Automation requirements apply to all slider controls where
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
Automation tree that pertains to slider controls and describes what can
be contained in each view. For more information about the UI Automation
tree, see [UI Automation Tree Overview](uiauto-treeoverview.md).

[TABLE]

 

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to slider controls. For more
information about UI Automation properties, see [Retrieving Properties
from UI Automation Elements](uiauto-propertiesforclients.md).

| UI Automation Property | Value | Notes |
|----|----|----|
| [**UIA_AutomationIdPropertyId**](uiauto-automation-element-propids.md) | See notes. | The value of this property must be unique among all peer elements in the raw view of the UI Automation tree. |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) | See notes. | The outermost rectangle that contains the whole control. |
| [**UIA_ClickablePointPropertyId**](uiauto-automation-element-propids.md) | See notes. | The majority of slider controls must return the [**UIA_E_NOCLICKABLEPOINT**](uiauto-error-codes.md) error because the entire bounding rectangle of the slider control is occupied by child controls. |
| [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | **Slider** | This value is the same for all frameworks. |
| [**UIA_IsContentElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The slider control is always included in the content view of the UI Automation tree. |
| [**UIA_IsControlElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The slider control is always included in the control view of the UI Automation tree. |
| [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md) | See notes. | If the control can receive keyboard focus, it must support this property. The children (buttons and thumb) of a slider control should never take the focus. The focus should always remain on the slider control itself. |
| [**UIA_LabeledByPropertyId**](uiauto-automation-element-propids.md) | See notes. | If there is a static text label associated with the control, this property must expose a reference to that control. If the text control is a subcomponent of another control, it will not have a **LabeledBy** property set. |
| [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) | See notes. | Localized string corresponding to the **Slider** control type. The default value is "slider" for en-US or English (United States). |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) | See notes. | The name of the slider control is typically generated from a static text label. If there is not a static text label, a property value for **Name** must be assigned by the application developer. |

 

## Required Control Patterns

The following table lists the UI Automation control patterns required to
be supported by all slider controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern/Pattern Property | Support/Value | Notes |
|----|----|----|
| [**IRangeValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irangevalueprovider) | Depends | A slider should support the [RangeValue](uiauto-implementingrangevalue.md) control pattern if the content can be set to a value within a numerical range. |
| [**ISelectionProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iselectionprovider) | Depends | A slider should support the [Selection](uiauto-implementingselection.md) control pattern if the content represents one value among a discrete set of options. When the Selection control pattern is supported, the corresponding selection must be exposed as one or more child list items of the slider. |
| [**IValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-ivalueprovider) | Depends | A slider should support the [Value](uiauto-implementingvalue.md) control pattern if the content represents one value among a discrete set of options. |

 

## Required Events

The following table lists the UI Automation events that slider controls
are required to support. For more information on events, see [UI
Automation Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_RangeValueValuePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [RangeValue](uiauto-implementingrangevalue.md) control pattern, it must support this event. |
| [**UIA_Selection_InvalidatedEventId**](uiauto-event-ids.md) | If the control supports the [Selection](uiauto-implementingselection.md) control pattern, it must support this event. |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_ValueValuePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [Value](uiauto-implementingvalue.md) control pattern, it must support this event. |

 

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

 

 

------------------------------------------------------------------------

