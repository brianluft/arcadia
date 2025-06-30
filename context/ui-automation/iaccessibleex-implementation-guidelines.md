# IAccessibleEx Implementation Guidelines

- 2020-01-24

Feedback

## In this article

The Microsoft UI Automation core can retrieve all Microsoft Active
Accessibility properties for any accessible object exposed by a server
through the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface. When implementing
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex),
you must expose only those aspects of UI functionality that cannot
otherwise be exposed through existing Microsoft Active Accessibility
properties. This topic identifies the UI Automation properties and
control patterns that represent UI functionality that has no counterpart
in Microsoft Active Accessibility—they are the properties and control
patterns that you can expose in an **IAccessibleEx** implementation.

This topic contains the following sections:

- [Properties](#properties)
- [Control Patterns](#control-patterns)
- [WinEvents for UI Automation Property Changed
  Events](#winevents-for-ui-automation-property-changed-events)
- [Related topics](#related-topics)

## Properties

The following UI Automation properties do not overlap with Microsoft
Active Accessibility functionality. They can be used in an
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation:

- AriaProperties
- AriaRole
- AutomationId
- ClassName
- ClickablePoint
- ControllerFor
- Culture
- DescribedBy
- FlowsTo
- FrameworkId
- IsContentElement
- IsControlElement
- IsDataValidForForm
- IsRequiredForForm
- ItemStatus
- ItemType
- LabeledBy
- LocalizedControlType
- Orientation

Although the AcceleratorKey and AccessKey UI Automation properties do
overlap with the accKeyboardShortcut Microsoft Active Accessibility
property, you can still use them in an
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation for controls that have both an access key and an
accelerator. Similarly, the ControlType UI Automation property overlaps
with the Microsoft Active Accessibility accRole property, but you can
still use it in an **IAccessibleEx** implementation to define a more
specific role for a control.

Because the following UI Automation element properties are already
covered by Microsoft Active Accessibility properties, there is no need
to use them in an
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation.

| UI Automation Property | Microsoft Active Accessibility Equivalent |
|----|----|
| BoundingRectangle | accLocation |
| HasKeyboardFocus | accState, [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) |
| IsEnabled | accState, [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) |
| IsKeyboardFocusable | accState, [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) |
| IsPassword | accState, [**STATE_SYSTEM_PROTECTED**](object-state-constants.md) |
| HelpText | accHelp |
| Name | accName |
| NativeWindowHandle | [**WindowFromAccessibleObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-windowfromaccessibleobject) |
| IsOffscreen | accState, [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md)/[**STATE_SYSTEM_OFFSCREEN**](object-state-constants.md) |
| ProcessId | Provided by UI Automation core |

 

For any unsupported UI Automation property, your implementation of the
[**IRawElementProviderSimple::GetPropertyValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementprovidersimple-getpropertyvalue)
method should set the *pRetVal* parameter to VT_EMPTY, and return S_OK.
Returning [**UIA_E_NOTSUPPORTED**](uiauto-error-codes.md) may cause
the MSAA-to-UIA Proxy to remove the default mapping for the
corresponding property.

## Control Patterns

The following UI Automation control patterns do not overlap with
Microsoft Active Accessibility functionality. They can be used in an
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation:

- Dock
- ExpandCollapse
- Grid
- GridItem
- MultipleView
- RangeValue
- Scroll
- ScrollItem
- SynchronizedInput
- Table
- TableItem
- Transform

For the RangeValue and Transform control patterns, some methods overlap
between the UI Automation control pattern and Microsoft Active
Accessibility methods. In these cases, both must be implemented. For
example, both Microsoft Active Accessibility's
[**IAccessible::get_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accvalue)
and
[**IAccessible::put_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-put_accvalue)
methods must both be implemented, as must the UI
Automation[**IRangeValueProvider::Value**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_value)
and
[**IRangeValueProvider::SetValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-setvalue)
methods. Internally, an implementation can share code for these. This
requirement to implement both sets avoids having a partial
implementation of a pattern interface while keeping the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface usable by existing Microsoft Active Accessibility clients.

The following UI Automation control patterns are not required when the
control has one of the roles outlined below; otherwise, they should be
explicitly supported if relevant.

| UI Automation Control Pattern | Microsoft Active Accessibility Role |
|----|----|
| InvokePattern | [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md), [**ROLE_SYSTEM_MENUITEM**](object-roles.md), [**ROLE_SYSTEM_BUTTONDROPDOWN**](object-roles.md), [**ROLE_SYSTEM_SPLITBUTTON**](object-roles.md), and any other role where the value of the accDefaultAction property is not **NULL**. |
| SelectionItemPattern | [**ROLE_SYSTEM_LISTITEM**](object-roles.md), [**ROLE_SYSTEM_RADIOBUTTON**](object-roles.md) |
| SelectionPattern | [**ROLE_SYSTEM_LIST**](object-roles.md) |
| TogglePattern | [**ROLE_SYSTEM_CHECKBUTTON**](object-roles.md) |
| ValuePattern | [**ROLE_SYSTEM_TEXT**](object-roles.md) (when it is not read-only), [**ROLE_SYSTEM_PROGRESSBAR**](object-roles.md), [**ROLE_SYSTEM_COMBOBOX**](object-roles.md), and any other role when the value of the accValue property is not **NULL**. |
| WindowPattern | Automatically supported on top-level Microsoft Win32 **HWND**s. |

 

## WinEvents for UI Automation Property Changed Events

In addition to the events defined for
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible),
the following event identifiers are also defined and may be used with an
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation as property changed events for corresponding UI
Automation properties. These use the same mechanism as the events
defined for **IAccessible**. For more information, see
[WinEvents](winevents-infrastructure.md).

| WinEvent ID for IAccessibleEx Implementations | Related WinEvent Id from Microsoft Active Accessibility |
|----|----|
| [**UIA_AriaPropertiesPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_AriaRolePropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_ControllerForPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_DescribedByPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_ExpandCollapseExpandCollapseStatePropertyId**](uiauto-control-pattern-propids.md) | [**EVENT_OBJECT_STATECHANGE**](event-constants.md) |
| [**UIA_FlowsToPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_InputDiscardedEventId**](uiauto-event-ids.md) | None |
| [**UIA_InputReachedOtherElementEventId**](uiauto-event-ids.md) | None |
| [**UIA_InputReachedTargetEventId**](uiauto-event-ids.md) | None |
| [**UIA_IsDataValidForFormPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md) | [**EVENT_OBJECT_STATECHANGE**](event-constants.md) |
| [**UIA_ItemStatusPropertyId**](uiauto-automation-element-propids.md) | None |
| [**UIA_MultipleViewCurrentViewPropertyId**](uiauto-control-pattern-propids.md) | None |
| [**UIA_ScrollHorizontallyScrollablePropertyId**](uiauto-control-pattern-propids.md) | None |
| [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) | [**EVENT_OBJECT_CONTENTSCROLLED**](event-constants.md) |
| [**UIA_ScrollHorizontalViewSizePropertyId**](uiauto-control-pattern-propids.md) | None |
| [**UIA_ScrollVerticallyScrollablePropertyId**](uiauto-control-pattern-propids.md) | None |
| [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) | [**EVENT_OBJECT_CONTENTSCROLLED**](event-constants.md) |
| [**UIA_ScrollVerticalViewSizePropertyId**](uiauto-control-pattern-propids.md) | None |
| [**UIA_ToggleToggleStatePropertyId**](uiauto-control-pattern-propids.md) | [**EVENT_OBJECT_STATECHANGE**](event-constants.md) |

 

For the events above that have an EVENT_OBJECT\_ value listed after
them, and
[**IAccessibleEx**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-iaccessibleex)
implementation should fire this event in addition to the listed changed
event. This enables existing **IAccessibleEx** client code to continue
working, while conveying more granular event information to interested
clients.

## Related topics

[WinEvents](winevents-infrastructure.md)

[The IAccessibleEx Interface](iaccessibleex.md)

 

 

------------------------------------------------------------------------

