# UI Automation and Active Accessibility

- 2020-09-01

Feedback

## In this article

Microsoft Active Accessibility is the legacy API that was introduced in
Windows 95, and was designed to make Windows applications accessible.
Microsoft UI Automation is the new accessibility model for Windows and
is intended to address the needs of assistive technology products and
automated testing tools. UI Automation offers many improvements over
Microsoft Active Accessibility. This topic explains the differences
between the two technologies.

This topic contains the following sections.

- [Programming Languages](#programming-languages)
- [Servers and Clients](#servers-and-clients)
- [UI Elements](#ui-elements)
- [Tree Views and Navigation](#tree-views-and-navigation)
- [Roles and Control Types](#roles-and-control-types)
- [States and Properties](#states-and-properties)
- [Events](#events)
- [Accessing Active Accessibility Properties and Objects from UI
  Automation](#accessing-active-accessibility-properties-and-objects-from-ui-automation)
- [Related topics](#related-topics)

## Programming Languages

Microsoft Active Accessibility is based on the Component Object Model
(COM) with support for dual interfaces, and therefore, is programmable
in C/C++ and scripting languages.

When UI Automation was introduced, the client API was limited to managed
code, while the provider API included both managed and unmanaged
implementations. With Windows 7, a new COM-based client API was
introduced to make it easier to program UI Automation client
applications in C/C++.

## Servers and Clients

In Microsoft Active Accessibility, servers and clients communicate
directly, largely through the server implementation of the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface.

In UI Automation, a core service lies between the server (provider) and
the client. The core service makes calls to the interfaces implemented
by providers and provides additional services, such as generating unique
run-time identifiers for UI elements. Client applications gain access to
this core service by creating a
[**CUIAutomation**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/legacy/ff384838(v=vs.85))
object. This object supports a set of client interfaces that are
separate from the provider interfaces. For more information, see
[Creating the CUIAutomation Object](uiauto-creatingcuiautomation.md).

UI Automation providers can provide information to Microsoft Active
Accessibility clients, and Microsoft Active Accessibility servers can
provide information to UI Automation client applications. However,
because Microsoft Active Accessibility does not expose as much
information as UI Automation, the two models are not fully compatible.

## UI Elements

Microsoft Active Accessibility presents a UI element as an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface paired with a child identifier. It is difficult to compare two
**IAccessible** pointers to determine if they refer to the same element.

In UI Automation, every element is represented as an object that exposes
the
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
interface to clients. Elements can be compared by their run-time
identifiers, which are retrieved by using
[**IUIAutomationElement::GetRuntimeId**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getruntimeid).

## Tree Views and Navigation

The UI elements on the screen can be seen as a tree structure with the
desktop as the root, application windows as immediate children, and
elements within applications as further descendants.

In Microsoft Active Accessibility, many UI elements that are irrelevant
to end users are exposed in the tree structure. Client applications must
examine all elements in the tree to determine which elements are
meaningful.

UI Automation client applications see the UI through a filtered view.
The view contains only elements that give information to the user or
that the user can interact with. Predefined views that include only
control elements and only content elements are available, and client
applications can define custom views. UI Automation makes it easier to
describe the UI to the user, and to help the user interact with
applications.

In Microsoft Active Accessibility, navigation between elements is
spatial, for example, moving to the element that lies to the left on the
screen, logical, for example, moving to the next menu item or the next
item in the tab order in a dialog box, or hierarchical, for example,
moving to the first child element in a container or from a child element
to its parent element. Hierarchical navigation is complicated by the
fact that child elements are not always objects that implement
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible).

In UI Automation, all UI elements are COM objects that expose the
[**IUIAutomationElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationelement)
interface and support the same basic functionality. From the standpoint
of the provider, COM objects implement an interface that is inherited
from
[**IRawElementProviderSimple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementprovidersimple).
Navigation is mainly hierarchical; that is, from parents to children,
and from one sibling to the next. However, navigation between siblings
has a logical element, as it may follow the tab order. A client can
navigate from any starting-point, using any filtered view of the tree,
by using
[**IUIAutomationTreeWalker**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationtreewalker).
A client can also navigate to particular children or descendants by
using
[**IUIAutomationElement::FindFirst**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-findfirst)
and
[**IUIAutomationElement::FindAll**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-findall).
For example, it is easy to retrieve all elements in a dialog box that
support a specified control pattern.

Navigation in UI Automation is more consistent than in Microsoft Active
Accessibility. Some elements, such as drop-down lists and pop-up
windows, appear twice in the Microsoft Active Accessibility tree, and
navigation from those elements may have unexpected results. It is
difficult to implement Microsoft Active Accessibility properly for a
rebar control. UI Automation enables reparenting and repositioning, so
that an element can be placed anywhere in the tree, despite the
hierarchy imposed by ownership of windows.

## Roles and Control Types

Microsoft Active Accessibility uses the accRole property
([**IAccessible::get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole))
to retrieve a description of the element role in the UI, such as
[**ROLE_SYSTEM_SLIDER**](object-roles.md) or
[**ROLE_SYSTEM_MENUITEM**](object-roles.md). The role of an element is
the main clue to its available functionality. Interaction with a control
is achieved by using fixed methods such as
[**IAccessible::accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
and
[**IAccessible::accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction).
The interaction between the client application and the UI is limited to
what can be done through
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible).

In contrast, UI Automation decouples the control type of the element,
which is described by the
[**IUIAutomationElement::CurrentControlType**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_currentcontroltype)
(or
[**IUIAutomationElement::CachedControlType**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_cachedcontroltype))
property, from its expected functionality. Functionality is determined
by the control patterns that are supported by the provider through its
implementation of specialized interfaces. Control patterns can be
combined to describe the full set of functionality that is supported by
a particular UI element. Some providers are required to support a
particular control pattern. For example, the provider for a check box
must support the [Toggle](uiauto-implementingtoggle.md) control
pattern. Other providers are required to support one or more of a set of
control patterns. For example, a button must support either the Toggle
or the [Invoke](uiauto-implementinginvoke.md) control pattern. Still
others support no control patterns. For example, a pane that cannot be
moved, resized, or docked has no control patterns.

UI Automation supports custom controls, which are identified by the
[**UIA_CustomControlTypeId**](uiauto-controltype-ids.md) constant and
can be described by the
[**IUIAutomationElement::CurrentLocalizedControlType**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_currentlocalizedcontroltype)
(or
[**IUIAutomationElement::CachedLocalizedControlType**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-get_cachedlocalizedcontroltype))
property.

The following table maps Microsoft Active Accessibility [object
roles](object-roles.md) to UI Automation control types.

| Active Accessibility role | UI Automation control type |
|----|----|
| [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md) | [Button](uiauto-supportbuttoncontroltype.md) |
| [**ROLE_SYSTEM_CLIENT**](object-roles.md) | [Calendar](uiauto-supportcalendarcontroltype.md) |
| [**ROLE_SYSTEM_CHECKBUTTON**](object-roles.md) | [CheckBox](uiauto-supportcheckboxcontroltype.md) |
| [**ROLE_SYSTEM_COMBOBOX**](object-roles.md) | [ComboBox](uiauto-supportcomboboxcontroltype.md) |
| [**ROLE_SYSTEM_CLIENT**](object-roles.md) | See [Custom Control Types](uiauto-designingcustompropseventpatterns.md). |
| [**ROLE_SYSTEM_LIST**](object-roles.md) | [DataGrid](uiauto-supportdatagridcontroltype.md) |
| [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | [DataItem](uiauto-supportdataitemcontroltype.md) |
| [**ROLE_SYSTEM_DOCUMENT**](object-roles.md) | [Document](uiauto-supportdocumentcontroltype.md) |
| [**ROLE_SYSTEM_TEXT**](object-roles.md) | [Edit](uiauto-supporteditcontroltype.md) |
| [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) |
| [**ROLE_SYSTEM_LIST**](object-roles.md) | [Header](uiauto-supportheadercontroltype.md) |
| [**ROLE_SYSTEM_COLUMNHEADER**](object-roles.md) | [HeaderItem](uiauto-supportheaderitemcontroltype.md) |
| [**ROLE_SYSTEM_LINK**](object-roles.md) | [Hyperlink](uiauto-supporthyperlinkcontroltype.md) |
| [**ROLE_SYSTEM_GRAPHIC**](object-roles.md) | [Image](uiauto-supportimagecontroltype.md) |
| [**ROLE_SYSTEM_LIST**](object-roles.md) | [List](uiauto-supportlistcontroltype.md) |
| [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | [ListItem](uiauto-supportlistitemcontroltype.md) |
| [**ROLE_SYSTEM_MENUPOPUP**](object-roles.md) | [Menu](uiauto-supportmenucontroltype.md) |
| [**ROLE_SYSTEM_MENUBAR**](object-roles.md) | [MenuBar](uiauto-supportmenubarcontroltype.md) |
| [**ROLE_SYSTEM_MENUITEM**](object-roles.md) | [MenuItem](uiauto-supportmenuitemcontroltype.md) |
| [**ROLE_SYSTEM_PANE**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) |
| [**ROLE_SYSTEM_PROGRESSBAR**](object-roles.md) | [ProgressBar](uiauto-supportprogressbarcontroltype.md) |
| [**ROLE_SYSTEM_RADIOBUTTON**](object-roles.md) | [RadioButton](uiauto-supportradiobuttoncontroltype.md) |
| [**ROLE_SYSTEM_SCROLLBAR**](object-roles.md) | [ScrollBar](uiauto-supportscrollbarcontroltype.md) |
| [**ROLE_SYSTEM_SEPARATOR**](object-roles.md) | [Separator](uiauto-supportseparatorcontroltype.md) |
| [**ROLE_SYSTEM_SLIDER**](object-roles.md) | [Slider](uiauto-supportslidercontroltype.md) |
| [**ROLE_SYSTEM_SPINBUTTON**](object-roles.md) | [Spinner](uiauto-supportspinnercontroltype.md) |
| [**ROLE_SYSTEM_SPLITBUTTON**](object-roles.md) | [SplitButton](uiauto-supportsplitbuttoncontroltype.md) |
| [**ROLE_SYSTEM_STATUSBAR**](object-roles.md) | [StatusBar](uiauto-supportstatusbarcontroltype.md) |
| [**ROLE_SYSTEM_PAGETABLIST**](object-roles.md) | [Tab](uiauto-supporttabcontroltype.md) |
| [**ROLE_SYSTEM_PAGETAB**](object-roles.md) | [TabItem](uiauto-supporttabitemcontroltype.md) |
| [**ROLE_SYSTEM_TABLE**](object-roles.md) | [Table](uiauto-supporttablecontroltype.md) |
| [**ROLE_SYSTEM_STATICTEXT**](object-roles.md) | [Text](uiauto-supporttextcontroltype.md) |
| [**ROLE_SYSTEM_INDICATOR**](object-roles.md) | [Thumb](uiauto-supportthumbcontroltype.md) |
| [**ROLE_SYSTEM_TITLEBAR**](object-roles.md) | [TitleBar](uiauto-supporttitlebarcontroltype.md) |
| [**ROLE_SYSTEM_TOOLBAR**](object-roles.md) | [ToolBar](uiauto-supporttoolbarcontroltype.md) |
| [**ROLE_SYSTEM_TOOLTIP**](object-roles.md) | [ToolTip](uiauto-supporttooltipcontroltype.md) |
| [**ROLE_SYSTEM_OUTLINE**](object-roles.md) | [Tree](uiauto-supporttreecontroltype.md) |
| [**ROLE_SYSTEM_OUTLINEITEM**](object-roles.md) | [TreeItem](uiauto-supporttreeitemcontroltype.md) |
| [**ROLE_SYSTEM_WINDOW**](object-roles.md) | [Window](uiauto-supportwindowcontroltype.md) |

 

## States and Properties

Microsoft Active Accessibility elements support a common set of
properties. Some properties, such as accState, must describe different
conditions, depending on the element role. Servers must implement all
methods of
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
that return a property, even those properties that are not relevant to
the element.

UI Automation defines additional properties, some of which correspond to
states in Microsoft Active Accessibility. Some properties are common to
all elements, but other properties are specific to control types and
control patterns. A UI Automation provider does not have to implement
irrelevant properties, but can return a null value for any properties it
does not support. The UI Automation core service can obtain some
properties from the default window provider, and these are amalgamated
with properties explicitly implemented by the provider.

As well as supporting many more properties, UI Automation enables better
performance by allowing properties to be cached.

The following table shows the correspondence between some properties in
the two models. For descriptions of the UI Automation property IDs, see
[Automation Element Property
Identifiers](uiauto-automation-element-propids.md).

| Active Accessibility property accessor | UI Automation property ID | Remarks |
|----|----|----|
| [**get_accKeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acckeyboardshortcut) | [**UIA_AccessKeyPropertyId**](uiauto-automation-element-propids.md) or [**UIA_AcceleratorKeyPropertyId**](uiauto-automation-element-propids.md) | [**UIA_AccessKeyPropertyId**](uiauto-automation-element-propids.md) takes precedence if both are present. |
| [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname) | [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) |  |
| [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole) | [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) | See the previous table for mapping roles to control types. |
| [**get_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accvalue) | [**UIA_ValueValuePropertyId**](uiauto-control-pattern-propids.md) or [**UIA_RangeValueValuePropertyId**](uiauto-control-pattern-propids.md) | Valid only for control types that support [**IUIAutomationValuePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationvaluepattern) or [**IUIAutomationRangeValuePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationrangevaluepattern). Range values are normalized to 0-100, to be consistent with Microsoft Active Accessibility behavior. Values are represented as strings. |
| [**get_accHelp**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelp) | [**UIA_HelpTextPropertyId**](uiauto-automation-element-propids.md) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) | [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) |  |
| [**get_accDescription**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdescription) | Not supported. | accDescription did not have a clear specification in Microsoft Active Accessibility, which resulted in servers placing different pieces of information in this property. |
| [**get_accHelpTopic**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelptopic) | Not supported. |  |

 

The following table shows the UI Automation property IDs that correspond
to Microsoft Active Accessibility [object state
constants](object-state-constants.md).

| Active Accessibility state | UI Automation property | Triggers WinEvent state change? |
|----|----|----|
| [**STATE_SYSTEM_CHECKED**](object-state-constants.md) | [**UIA_ToggleToggleStatePropertyId**](uiauto-control-pattern-propids.md) for check box. [**UIA_SelectionItemIsSelectedPropertyId**](uiauto-control-pattern-propids.md) for radio button. | Y |
| [**STATE_SYSTEM_COLLAPSED**](object-state-constants.md) | [**UIA_ExpandCollapseExpandCollapseStatePropertyId**](uiauto-control-pattern-propids.md) (value = [**ExpandCollapseState_Collapsed**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/ne-uiautomationcore-expandcollapsestate)). | Y |
| [**STATE_SYSTEM_EXPANDED**](object-state-constants.md) | [**UIA_ExpandCollapseExpandCollapseStatePropertyId**](uiauto-control-pattern-propids.md) (value = [**ExpandCollapseState_Expanded**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/ne-uiautomationcore-expandcollapsestate) or [**ExpandCollapseState_PartiallyExpanded**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/ne-uiautomationcore-expandcollapsestate)). | Y |
| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) | [**UIA_IsKeyboardFocusablePropertyId**](uiauto-automation-element-propids.md). | N |
| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) | [**UIA_HasKeyboardFocusPropertyId**](uiauto-automation-element-propids.md). | N |
| [**STATE_SYSTEM_HASPOPUP**](object-state-constants.md) | [**UIA_ExpandCollapseExpandCollapseStatePropertyId**](uiauto-control-pattern-propids.md) for menu items. | N |
| [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) | [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md) (value = True and [**IUIAutomationElement::GetClickablePoint**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-getclickablepoint) fails). | N |
| [**STATE_SYSTEM_LINKED**](object-state-constants.md) | [**UIA_ControlTypePropertyId**](uiauto-automation-element-propids.md) (value = [**UIA_HyperlinkControlTypeId**](uiauto-controltype-ids.md)). | N |
| [**STATE_SYSTEM_MIXED**](object-state-constants.md) | [**UIA_ToggleToggleStatePropertyId**](uiauto-control-pattern-propids.md) (value = [**ToggleState_Indeterminate**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/ne-uiautomationcore-togglestate). | N |
| [**STATE_SYSTEM_MOVEABLE**](object-state-constants.md) | [**UIA_TransformCanMovePropertyId**](uiauto-control-pattern-propids.md). | N |
| [**STATE_SYSTEM_MULTISELECTABLE**](object-state-constants.md) | [**UIA_SelectionCanSelectMultiplePropertyId**](uiauto-control-pattern-propids.md). | N |
| [**STATE_SYSTEM_OFFSCREEN**](object-state-constants.md) | [**UIA_IsOffscreenPropertyId**](uiauto-automation-element-propids.md). | N |
| [**STATE_SYSTEM_PROTECTED**](object-state-constants.md) | [**UIA_IsPasswordPropertyId**](uiauto-automation-element-propids.md). | N |
| [**STATE_SYSTEM_READONLY**](object-state-constants.md) | [**UIA_RangeValueIsReadOnlyPropertyId**](uiauto-control-pattern-propids.md) and [**UIA_ValueIsReadOnlyPropertyId**](uiauto-control-pattern-propids.md). | N |
| [**STATE_SYSTEM_SELECTABLE**](object-state-constants.md) | [**UIA_IsSelectionItemPatternAvailablePropertyId**](uiauto-control-pattern-availability-propids.md) . | N |
| [**STATE_SYSTEM_SELECTED**](object-state-constants.md) | [**UIA_SelectionItemIsSelectedPropertyId**](uiauto-control-pattern-propids.md). | N |
| [**STATE_SYSTEM_SIZEABLE**](object-state-constants.md) | [**UIA_TransformCanResizePropertyId**](uiauto-control-pattern-propids.md). | N |
| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) | [**UIA_IsEnabledPropertyId**](uiauto-automation-element-propids.md). | Y |

 

For a complete list of property IDs, see [Property
Identifiers](uiauto-entry-propids.md).

## Events

Unlike Microsoft Active Accessibility, the event mechanism in UI
Automation, does not rely on Windows event routing, which is closely
tied to window handles, and does not require the client application to
set up hooks. Subscriptions to events can be fine-tuned to particular
parts of the tree, not just to particular events. Providers can also
fine-tune raising events by keeping track of which events are being
listened for.

It is also easier for clients to retrieve the elements that raise events
because these are passed directly to the event callback. Properties of
the element are prefetched automatically, if a cache request was
supplied when the client subscribed to the event.

The following table shows the correspondence of Microsoft Active
Accessibility [event constants](event-constants.md) and UI Automation
event IDs.

| WinEvent | UI Automation Event ID |
|----|----|
| [**EVENT_OBJECT_ACCELERATORCHANGE**](event-constants.md) | [**UIA_AcceleratorKeyPropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_OBJECT_CONTENTSCROLLED**](event-constants.md) | [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) or [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property change on the associated scroll bars. |
| [**EVENT_OBJECT_CREATE**](event-constants.md) | [**UIA_StructureChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_DEFACTIONCHANGE**](event-constants.md) | No equivalent. |
| [**EVENT_OBJECT_DESCRIPTIONCHANGE**](event-constants.md) | No exact equivalent; perhaps [**UIA_HelpTextPropertyId**](uiauto-automation-element-propids.md) or [**UIA_LocalizedControlTypePropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_OBJECT_DESTROY**](event-constants.md) | [**UIA_StructureChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_FOCUS**](event-constants.md) | [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_HELPCHANGE**](event-constants.md) | [**UIA_HelpTextPropertyId**](uiauto-automation-element-propids.md) change. |
| [**EVENT_OBJECT_HIDE**](event-constants.md) | [**UIA_StructureChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_LOCATIONCHANGE**](event-constants.md) | [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_OBJECT_NAMECHANGE**](event-constants.md) | [**UIA_NamePropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_OBJECT_PARENTCHANGE**](event-constants.md) | [**UIA_StructureChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_REORDER**](event-constants.md) | Not consistently used in Microsoft Active Accessibility. No directly corresponding event is defined in UI Automation. |
| [**EVENT_OBJECT_SELECTION**](event-constants.md) | [**UIA_SelectionItem_ElementSelectedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_SELECTIONADD**](event-constants.md) | [**UIA_SelectionItem_ElementAddedToSelectionEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_SELECTIONREMOVE**](event-constants.md) | [**UIA_SelectionItem_ElementRemovedFromSelectionEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_SELECTIONWITHIN**](event-constants.md) | No equivalent. |
| [**EVENT_OBJECT_SHOW**](event-constants.md) | [**UIA_StructureChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_OBJECT_STATECHANGE**](event-constants.md) | Various property-changed events. |
| [**EVENT_OBJECT_VALUECHANGE**](event-constants.md) | [**UIA_RangeValueValuePropertyId**](uiauto-control-pattern-propids.md) and [**UIA_ValueValuePropertyId**](uiauto-control-pattern-propids.md) changed. |
| [**EVENT_SYSTEM_ALERT**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_CAPTUREEND**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_CAPTURESTART**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_CONTEXTHELPEND**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_CONTEXTHELPSTART**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_DIALOGEND**](event-constants.md) | [**UIA_Window_WindowClosedEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_DIALOGSTART**](event-constants.md) | [**UIA_Window_WindowOpenedEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_DRAGDROPEND**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_DRAGDROPSTART**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_FOREGROUND**](event-constants.md) | [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_MENUEND**](event-constants.md) | [**UIA_MenuModeEndEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_MENUPOPUPEND**](event-constants.md) | [**UIA_MenuClosedEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_MENUPOPUPSTART**](event-constants.md) | [**UIA_MenuOpenedEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_MENUSTART**](event-constants.md) | [**UIA_MenuModeStartEventId**](uiauto-event-ids.md). |
| [**EVENT_SYSTEM_MINIMIZEEND**](event-constants.md) | [**UIA_WindowWindowVisualStatePropertyId**](uiauto-control-pattern-propids.md) property change. |
| [**EVENT_SYSTEM_MINIMIZESTART**](event-constants.md) | [**UIA_WindowWindowVisualStatePropertyId**](uiauto-control-pattern-propids.md) property change. |
| [**EVENT_SYSTEM_MOVESIZEEND**](event-constants.md) | [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_SYSTEM_MOVESIZESTART**](event-constants.md) | [**UIA_BoundingRectanglePropertyId**](uiauto-automation-element-propids.md) property change. |
| [**EVENT_SYSTEM_SCROLLINGEND**](event-constants.md) | [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) or [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property change. |
| [**EVENT_SYSTEM_SCROLLINGSTART**](event-constants.md) | [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) or [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property change. |
| [**EVENT_SYSTEM_SOUND**](event-constants.md) | No equivalent. |
| [**EVENT_SYSTEM_SWITCHEND**](event-constants.md) | No equivalent, but a [**UIA_AutomationFocusChangedEventId**](uiauto-event-ids.md) event signals that a new application has received the focus. |
| [**EVENT_SYSTEM_SWITCHSTART**](event-constants.md) | No equivalent. |
| No equivalent. | [**UIA_MultipleViewCurrentViewPropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollHorizontallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollVerticallyScrollablePropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollHorizontalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollVerticalScrollPercentPropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollHorizontalViewSizePropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ScrollVerticalViewSizePropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_ToggleToggleStatePropertyId**](uiauto-control-pattern-propids.md) property change. |
| No equivalent. | [**UIA_WindowWindowVisualStatePropertyId**](uiauto-control-pattern-propids.md) property change |
| No equivalent. | [**UIA_AsyncContentLoadedEventId**](uiauto-event-ids.md) event. |
| No equivalent. | [**UIA_ToolTipOpenedEventId**](uiauto-event-ids.md) event. |

 

## Accessing Active Accessibility Properties and Objects from UI Automation

A key feature of UI Automation that is not available in Microsoft Active
Accessibility is the ability to fetch multiple properties with a single
cross-process operation.

Existing Microsoft Active Accessibility clients can take advantage of
this ability by using the
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
interface. This interface represents a *control pattern* that exposes
Microsoft Active Accessibility properties and methods on UI elements.
When retrieving elements, an application can request that this control
pattern and its properties be cached.

[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
also enables clients to obtain Microsoft Active Accessibility properties
from elements that have no native support for
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible).

Changes in the properties of an
[**IUIAutomationLegacyIAccessiblePattern**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nn-uiautomationclient-iuiautomationlegacyiaccessiblepattern)
do not raise UI Automation events.

## Related topics

[Adding UI Automation Functionality to Active Accessibility
Servers](uiauto-usingiaccessibleex.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

[UI Automation Properties Overview](uiauto-propertiesoverview.md)

[UI Automation Control Types Overview](uiauto-controltypesoverview.md)

[UI Automation Events Overview](uiauto-eventsoverview.md)

[Microsoft Active Accessibility](microsoft-active-accessibility.md)

------------------------------------------------------------------------

