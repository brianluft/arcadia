# MenuBar Control Type

- 2021-08-19

Feedback

## In this article

This topic provides information about Microsoft UI Automation support
for the **MenuBar** control type.

Menu bar controls are an example of controls that implement the
**MenuBar** control type. Menu bars provide a means for users to
activate commands and options contained in an application.

The following sections define the required UI Automation tree structure,
properties, control patterns, and events for the **MenuBar** control
type. The UI Automation requirements apply to all menu bar controls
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
Automation tree that pertains to menu bar controls and describes what
can be contained in each view. For more information about the UI
Automation tree, see [UI Automation Tree
Overview](uiauto-treeoverview.md).

[TABLE]

 

A menu bar control always appears in the control view, but not in
content view because it usually does not convey meaningful information
to the end user (unless the application contains more than one menu
bar).

UI Automation clients can listen for the
[**UIA_MenuModeStartEventId**](uiauto-event-ids.md) event to ensure
that they are consistently notified when the UI enters menu mode. When
the application is in menu mode, all of the keyboard input may be
captured for menu navigation (for example, typing 's' might invoke the
**Save** menu instead of typing the character on the application client
area). The **UIA_MenuModeStartEventId** event must precede the first
[**UIA_MenuOpenedEventId**](uiauto-event-ids.md) event to ensure
logical consistency. The
[**UIA_MenuModeEndEventId**](uiauto-event-ids.md) event follows the
last [**UIA_MenuClosedEventId**](uiauto-event-ids.md) event. Clicking
a menu item may also immediately trigger the
**UIA_MenuModeStartEventId** event, followed by a
**UIA_MenuOpenedEventId** event.

A menu bar control can contain other controls, such as edit controls and
combo boxes, within its structure. These additional controls correspond
to the "other controls" listed above in the control and content views.

## Relevant Properties

The following table lists the UI Automation properties whose value or
definition is especially relevant to the **MenuBar** control type. For
more information about UI Automation properties, see [Retrieving
Properties from UI Automation
Elements](uiauto-propertiesforclients.md).

| UI Automation Property | Value | Notes |
|----|----|----|
| [**UIA_AcceleratorKeyPropertyId**](uiauto-automation-element-propids.md) | NULL | Menu bars usually do not have accelerator keys. |
| [**UIA_AccessKeyPropertyId**](uiauto-automation-element-propids.md) | "ALT" | Pressing the ALT key should usually bring focus to the menu bar within the application. |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) | See notes. | The value exposed by this property must include all of the controls contained within it. |
| [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | **MenuBar** |  |
| [**UIA_IsContentElementPropertyId**](uiauto-automation-element-propids.md) | FALSE | The menu bar control is not included in the content view of the UI Automation tree. |
| [**UIA_IsControlElementPropertyId**](uiauto-automation-element-propids.md) | TRUE | The menu bar control is always included in the control view of the UI Automation tree. |
| [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md) | TRUE | Menu bar controls are keyboard-focusable because the controls they contain can take keyboard focus. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) | See notes. | The value of this property depends on whether the control is viewable on the screen. |
| [**UIA_LabeledByPropertyId**](uiauto-automation-element-propids.md) | NULL | Menu bar controls usually do not have a label. |
| [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) | See notes. | Localized string corresponding to the **MenuBar** control type. The default value is "menu bar" for en-US or English (United States). |
| [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) | See notes. | The menu bar control does not need a name unless an application has more than one menu bar. If there is more than one menu bar in an application, use this property to expose distinguishing names, such as "Formatting" or "Outlining". |
| [**UIA_OrientationPropertyId**](uiauto-automation-element-propids.md) | Depends | This property exposes whether the menu bar control is horizontal or vertical. |

 

## Required Control Patterns

The following table lists the UI Automation control patterns required to
be supported by menu bar controls. For more information on control
patterns, see [UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md).

| Control Pattern | Support | Notes |
|----|----|----|
| [**IExpandCollapseProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iexpandcollapseprovider) | Depends | If the control can be expanded or collapsed, it must implement the [ExpandCollapse](uiauto-implementingexpandcollapse.md) control pattern. |
| [**IDockProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-idockprovider) | Depends | If the control can be docked to different parts of the screen, it must implement the [Dock](uiauto-implementingdock.md) control pattern. |
| [**ITransformProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-itransformprovider) | Depends | If the control can be resized, rotated, or moved, it must implement the [Transform](uiauto-implementingtransform.md) control pattern. |

 

## Required Events

The following table lists the UI Automation events that menu bar
controls are required to support. For more information on events, see
[UI Automation Events Overview](uiauto-eventsoverview.md).

| UI Automation Event | Notes |
|----|----|
| [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) |  |
| [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property-changed event. |  |
| [**UIA_ExpandCollapseExpandCollapseStatePropertyId**](uiauto-control-pattern-propids.md) property-changed event. | If the control supports the [ExpandCollapse](uiauto-implementingexpandcollapse.md) control pattern, it must support this event. |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsEnabled**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) property-changed event. | If the control supports the [**IsOffscreen**](uiauto-automation-element-propids.md) property, it must support this event. |
| [**UIA_StructureChangedEventId**](uiauto-event-ids.md) |  |

 

## Related topics

**Conceptual**

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Overview](uiauto-uiautomationoverview.md)

 

 

------------------------------------------------------------------------

