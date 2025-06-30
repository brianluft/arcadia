# Appendix G: Active Accessibility Bridge to UI Automation

- 2019-08-23

Feedback

## In this article

This appendix contains information about the Microsoft Active
Accessibility Bridge. The Active Accessibility Bridge enables
applications that implement Microsoft Active Accessibility to access
applications that implement Microsoft UI Automation. By bridging
Microsoft Active Accessibility and UI Automation together, Microsoft
Active Accessibility-based clients, such as a screenreader on
Windows XP, can programmatically interact with UI Automation-based
providers of UI Automation, such as a Windows Presentation Foundation
(WPF) application. It is part of the UI Automation Native Core API
(UIAutomationCore.dll).

The Active Accessibility Bridge maps UI Automation properties and events
to those of Microsoft Active Accessibility. The following tables map the
Microsoft Active Accessibility
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface methods and properties to UI Automation. Use these tables to
determine appropriate coding practices for developing your Microsoft
Active Accessibility-based client.

### Navigation and Hierarchy Properties

| IAccessible property | UI Automation property |
|----|----|
| [**get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild) | Not implemented |
| [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount) | Derived from UI Automation tree |
| [**get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent) | Derived from UI Automation tree |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) | Not implemented |

 

### Descriptive Properties and Methods

| IAccessible | UI Automation |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | See the Control Types and accRole table for details. |
| [**get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction) | See the Control Types and accRole table for details. |
| [**get_accKeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acckeyboardshortcut) | AccessKeyPropertyor AcceleratorKeyProperty; if both present, AccessKeyProperty takes precedence. |
| [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname) | NameProperty |
| [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole) | ControlTypeProperty. See the Control Types and accRole table for details. |
| [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate) | See the Control Types and accRole table for details. |
| [**get_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accvalue) | ValueProperty; supported on control types that support the [Value](uiauto-implementingvalue.md) control pattern or [RangeValue](uiauto-implementingrangevalue.md) control pattern control pattern. RangeValue values are consistent with Microsoft Active Accessibility behavior (0 to 100). Value items use a string. |
| [**put_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-put_accvalue) | ValueProperty; supported on control types that support the [Value](uiauto-implementingvalue.md) control pattern or [RangeValue](uiauto-implementingrangevalue.md) control pattern |
| [**get_accHelp**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelp) | HelpTextProperty |
| [**get_accDescription**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdescription) | Not implemented |
| [**get_accHelpTopic**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelptopic) | Not implemented |

 

### Control Types and accRole

The Microsoft Active Accessibility default role is
[**ROLE_SYSTEM_CLIENT**](object-roles.md). If no default action is
found for a control type, the Active Accessibility Bridge will also use
the following available control patterns:
[Invoke](uiauto-implementinginvoke.md),
[ExpandCollapse](uiauto-implementingexpandcollapse.md), and
[Toggle](uiauto-implementingtoggle.md). For example, a groupbox
control has no default action. If it supports ExpandCollapse, then the
Active Accessibility Bridge will use that for the default action.

| UI Automation control type | accRole | Default action |
|----|----|----|
| [Button](uiauto-supportbuttoncontroltype.md) | [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md) | Press |
| [Calendar](uiauto-supportcalendarcontroltype.md) | [**ROLE_SYSTEM_CLIENT**](object-roles.md) | None |
| [CheckBox](uiauto-supportcheckboxcontroltype.md) | [**ROLE_SYSTEM_CHECKBUTTON**](object-roles.md) | Check/Uncheck (toggle) |
| [ComboBox](uiauto-supportcomboboxcontroltype.md) | [**ROLE_SYSTEM_COMBOBOX**](object-roles.md) | None |
| Custom | [**ROLE_SYSTEM_CLIENT**](object-roles.md) | None |
| [DataGrid](uiauto-supportdatagridcontroltype.md) | [**ROLE_SYSTEM_LIST**](object-roles.md) | None |
| [DataItem](uiauto-supportdataitemcontroltype.md) | [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | None |
| [Document](uiauto-supportdocumentcontroltype.md) | [**ROLE_SYSTEM_DOCUMENT**](object-roles.md) | None |
| [Edit](uiauto-supporteditcontroltype.md) | [**ROLE_SYSTEM_TEXT**](object-roles.md) | None |
| [Group](uiauto-supportgroupcontroltype.md) | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | None |
| [Header](uiauto-supportheadercontroltype.md) | [**ROLE_SYSTEM_LIST**](object-roles.md) | None |
| [HeaderItem](uiauto-supportheaderitemcontroltype.md) | [**ROLE_SYSTEM_COLUMNHEADER**](object-roles.md) | Click |
| [Hyperlink](uiauto-supporthyperlinkcontroltype.md) | [**ROLE_SYSTEM_LINK**](object-roles.md) | Jump (maps to Invoke) |
| [Image](uiauto-supportimagecontroltype.md) | [**ROLE_SYSTEM_GRAPHIC**](object-roles.md) | None |
| [List](uiauto-supportlistcontroltype.md) | [**ROLE_SYSTEM_LIST**](object-roles.md) | None |
| [ListItem](uiauto-supportlistitemcontroltype.md) | [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | Double click |
| [Menu](uiauto-supportmenucontroltype.md) | [**ROLE_SYSTEM_MENUPOPUP**](object-roles.md) | None |
| [MenuBar](uiauto-supportmenubarcontroltype.md) | [**ROLE_SYSTEM_MENUBAR**](object-roles.md) | None |
| [MenuItem](uiauto-supportmenuitemcontroltype.md) | [**ROLE_SYSTEM_MENUITEM**](object-roles.md) | Execute or Open/Close for menu items that have children. |
| [Pane](uiauto-supportpanecontroltype.md) | [**ROLE_SYSTEM_PANE**](object-roles.md) | None |
| [ProgressBar](uiauto-supportprogressbarcontroltype.md) | [**ROLE_SYSTEM_PROGRESSBAR**](object-roles.md) | None |
| [RadioButton](uiauto-supportradiobuttoncontroltype.md) | [**ROLE_SYSTEM_RADIOBUTTON**](object-roles.md) | Check |
| [ScrollBar](uiauto-supportscrollbarcontroltype.md) | [**ROLE_SYSTEM_SCROLLBAR**](object-roles.md) | None |
| [Slider](uiauto-supportslidercontroltype.md) | [**ROLE_SYSTEM_SLIDER**](object-roles.md) | None |
| [Spinner](uiauto-supportspinnercontroltype.md) | [**ROLE_SYSTEM_SPINBUTTON**](object-roles.md) | None |
| [SplitButton](uiauto-supportsplitbuttoncontroltype.md) | [**ROLE_SYSTEM_SPLITBUTTON**](object-roles.md) | None |
| [StatusBar](uiauto-supportstatusbarcontroltype.md) | [**ROLE_SYSTEM_STATUSBAR**](object-roles.md) | None |
| [Tab](uiauto-supporttabcontroltype.md) | [**ROLE_SYSTEM_PAGETABLIST**](object-roles.md) | None |
| [TabItem](uiauto-supporttabitemcontroltype.md) | [**ROLE_SYSTEM_PAGETAB**](object-roles.md) | Switch |
| [Table](uiauto-supporttablecontroltype.md) | [**ROLE_SYSTEM_TABLE**](object-roles.md) | None |
| [Text](uiauto-supporttextcontroltype.md) | [**ROLE_SYSTEM_STATICTEXT**](object-roles.md) | None |
| [Thumb](uiauto-supportthumbcontroltype.md) | [**ROLE_SYSTEM_INDICATOR**](object-roles.md) | None |
| [TitleBar](uiauto-supporttitlebarcontroltype.md) | [**ROLE_SYSTEM_TITLEBAR**](object-roles.md) | None |
| [ToolBar](uiauto-supporttoolbarcontroltype.md) | [**ROLE_SYSTEM_TOOLBAR**](object-roles.md) | None |
| [ToolTip](uiauto-supporttooltipcontroltype.md) | [**ROLE_SYSTEM_TOOLTIP**](object-roles.md) | None |
| [Tree](uiauto-supporttreecontroltype.md) | [**ROLE_SYSTEM_OUTLINE**](object-roles.md) | None |
| [TreeItem](uiauto-supporttreeitemcontroltype.md) | [**ROLE_SYSTEM_OUTLINEITEM**](object-roles.md) | Expand or Collapse |
| [Window](uiauto-supportwindowcontroltype.md) | [**ROLE_SYSTEM_WINDOW**](object-roles.md) | None |

 

### UI Automation Properties and accState

| accState | UI Automation property | Triggers state change |
|----|----|----|
| [**STATE_SYSTEM_CHECKED**](object-state-constants.md) | For ControlType = "checkbox" use ToggleState.On. For "radiobutton" use [**SelectionItemPattern::IsSelected**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-get_currentisselected) | Yes |
| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) | IsKeyboardFocusableProperty | No |
| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) | HasKeyboardFocusProperty | No |
| [**STATE_SYSTEM_PROTECTED**](object-state-constants.md) | IsPasswordProperty | No |
| [**STATE_SYSTEM_READONLY**](object-state-constants.md) | IsReadOnlyProperty (Value control pattern and RangeValue control pattern) | No |
| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) | IsEnabledProperty | Yes |
| [**STATE_SYSTEM_LINKED**](object-state-constants.md) | ControlTypeProperty = "hyperlink" | No |
| [**STATE_SYSTEM_SELECTABLE**](object-state-constants.md) | SelectionItemPattern is supported | No |
| [**STATE_SYSTEM_SELECTED**](object-state-constants.md) | IsSelectedProperty (SelectionItem control pattern) | No |
| [**STATE_SYSTEM_COLLAPSED**](object-state-constants.md) | ExpandCollapseState = Collapsed | Yes |
| [**STATE_SYSTEM_EXPANDED**](object-state-constants.md) | ExpandCollapseState = Expanded or PartiallyExpanded | Yes |
| [**STATE_SYSTEM_HASPOPUP**](object-state-constants.md) | Menu items that support Expand/Collapse | No |
| [**STATE_SYSTEM_MIXED**](object-state-constants.md) | ToggleState = Indeterminate | No |
| [**STATE_SYSTEM_SIZEABLE**](object-state-constants.md) | [**IUIAutomationTransformPattern::CanResize**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtransformpattern-get_currentcanresize) | No |
| [**STATE_SYSTEM_MOVEABLE**](object-state-constants.md) | [**IUIAutomationTransformPattern::CanMove**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtransformpattern-get_currentcanmove) | No |
| [**STATE_SYSTEM_MULTISELECTABLE**](object-state-constants.md) | [**IUIAutomationSelectionPattern::CanSelectMultiple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionpattern-get_currentcanselectmultiple) | No |

 

### Selection and Focus

| IAccessible | UI Automation |
|----|----|
| [**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus) | [**IUIAutomation::FocusedElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-getfocusedelement) |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) | See the UI Automation Properties and accSelect SELFLAGs table for details. |
| [**get_accSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accselection) | [**SelectionPattern::GetSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationtextpattern-getselection) |

 

### UI Automation Properties and accSelect SELFLAGs

| accSelect SELFLAGs | UI Automation property |
|----|----|
| [**SELFLAG_NONE**](selflag.md) | Not available |
| SELFLAG_TAKFOCUS | [**IUIAutomationElement::SetFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationelement-setfocus) |
| [**SELFLAG_TAKESELECTION**](selflag.md) | [**IUIAutomationSelectionItemPattern::Select**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-select) |
| [**SELFLAG_ADDSELECTION**](selflag.md) | [**IUIAutomationSelectionItemPattern::AddToSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-addtoselection) |
| SELFLAG_TAKEREMOVESELECTION | [**IUIAutomationSelectionItemPattern::RemoveFromSelection**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomationselectionitempattern-removefromselection) |
| [**SELFLAG_EXTENDSELECTION**](selflag.md) | Not available |

 

### Spatial Mapping

| IAccessible | UI Automation |
|----|----|
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) | BoundingRectangleProperty |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) | [**IRawElementProviderFragmentRoot::ElementProviderFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementproviderfragmentroot-elementproviderfrompoint) |

 

### Events

| System-Level Event Constants | UI Automation |
|----|----|
| [**EVENT_SYSTEM_MENUPOPUPSTART**](event-constants.md) | [**UIA_MenuOpenedEventId**](uiauto-event-ids.md) (Note: Must check if this is a pop-up window.) |
| [**EVENT_SYSTEM_MENUPOPUPEND**](event-constants.md) | [**UIA_MenuClosedEventId**](uiauto-event-ids.md) |
| [**EVENT_SYSTEM_MENUSTART**](event-constants.md) | [**UIA_MenuModeStartEventId**](uiauto-event-ids.md) |
| [**EVENT_SYSTEM_MENUEND**](event-constants.md) | [**UIA_MenuModeEndEventId**](uiauto-event-ids.md) |
| [**EVENT_SYSTEM_SOUND**](event-constants.md) |  |
| [**EVENT_SYSTEM_ALERT**](event-constants.md) |  |
| [**EVENT_SYSTEM_CAPTURESTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_CAPTUREEND**](event-constants.md) |  |
| [**EVENT_SYSTEM_DIALOGSTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_DIALOGEND**](event-constants.md) |  |
| [**EVENT_SYSTEM_MOVESIZESTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_MOVESIZEEND**](event-constants.md) |  |
| [**EVENT_SYSTEM_CONTEXTHELPSTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_CONTEXTHELPEND**](event-constants.md) | Not relevant |
| [**EVENT_SYSTEM_DRAGDROPSTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_DRAGDROPEND**](event-constants.md) |  |
| [**EVENT_SYSTEM_SWITCHSTART**](event-constants.md) | Not relevant |
| [**EVENT_SYSTEM_SWITCHEND**](event-constants.md) | Not relevant |
| [**EVENT_SYSTEM_MINIMIZESTART**](event-constants.md) |  |
| [**EVENT_SYSTEM_MINIMIZEEND**](event-constants.md) |  |
| [**EVENT_SYSTEM_FOREGROUND**](event-constants.md) |  |
| [**EVENT_SYSTEM_SCROLLINGSTART**](event-constants.md) | Not available |
| [**EVENT_SYSTEM_SCROLLINGEND**](event-constants.md) | Not available |

 

| Object-Level Event Constants | UI Automation |
|----|----|
| [**EVENT_OBJECT_FOCUS**](event-constants.md) | AutomationFocusChangedEvent |
| [**EVENT_OBJECT_VALUECHANGE**](event-constants.md) | ValueProperty (Value control pattern and RangeValue control pattern) |
| [**EVENT_OBJECT_SELECTION**](event-constants.md) | ElementSelectedEvent (SelectionItem control pattern) |
| [**EVENT_OBJECT_SELECTIONADD**](event-constants.md) | ElementAddedToSelectionEvent (SelectionItem control pattern) |
| [**EVENT_OBJECT_SELECTIONREMOVE**](event-constants.md) | ElementRemovedFromSelectionEvent |
| [**EVENT_OBJECT_SELECTIONWITHIN**](event-constants.md) | EventsSelectionInvalidatedEvent |
| [**EVENT_OBJECT_STATECHANGE**](event-constants.md) | See UI Automation Properties and accState table for states that trigger a state change |

 

 

 

------------------------------------------------------------------------

