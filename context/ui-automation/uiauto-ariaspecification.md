# UI Automation for W3C Accessible Rich Internet Applications Specification

- 2021-06-02

Feedback

## In this article

Websites increase their utility with dynamic content and advanced UI
controls supported by technologies like Asynchronous JavaScript and XML
(AJAX), DHTML, and JavaScript. However, assistive technologies
frequently cannot interact with these complex controls or expose dynamic
content to users. Accessible Rich Internet Applications (ARIA) is a W3C
technical specification for developing web content and applications so
that they are accessible to people with disabilities.

To support the ARIA specification, the Microsoft UI Automation
specification enables developers to associate UI Automation AriaRole and
AriaProperties attributes with W3C ARIA roles and states, or properties.
This helps user applications such as Microsoft Internet Explorer support
the ARIA object model in the context of UI Automation while keeping a
baseline accessibility object model.

This appendix provides the suggested mapping of W3C information to
Microsoft Active Accessibility and UI Automation specifications,
leveraging the two new UI Automation properties.

This topic contains the following sections:

- [W3C ARIA Role Mapped to Microsoft Active Accessibility and UI
  Automation](#w3c-aria-role-mapped-to-microsoft-active-accessibility-and-ui-automation)
- [W3C ARIA States and Properties Mapped to Microsoft Active
  Accessibility and UI
  Automation](#w3c-aria-states-and-properties-mapped-to-microsoft-active-accessibility-and-ui-automation)
- [Additional Considerations](#additional-considerations)

## W3C ARIA Role Mapped to Microsoft Active Accessibility and UI Automation

W3C ARIA roles can map to Microsoft Active Accessibility roles or UI
Automation control types. With UI Automation, the original W3C ARIA role
may also be supported by the AriaRole property. User agents can offer a
localized description of the W3C ARIA role with the UI Automation
LocalizedControlType property; however, that is optional. When a
localized string is not specified, the system will supply the default
LocalizedControlType string. User agents may also offer secondary roles
in the AriaRole property by using space as a separator, as defined in
the ARIA W3C standard.

| W3C ARIA Role Attribute (DRAFT) | Microsoft Active Accessibility Role | UI Automation Control Type | UI Automation AriaRole Property |
|----|----|----|----|
| alert | [**ROLE_SYSTEM_ALERT**](object-roles.md) | [Text](uiauto-supporttextcontroltype.md) | alert |
| alertdialog | [**ROLE_SYSTEM_DIALOG**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | alertdialog |
| application | [**ROLE_SYSTEM_PANE**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | application |
| article | [**ROLE_SYSTEM_DOCUMENT**](object-roles.md) | [Document](uiauto-supportdocumentcontroltype.md) | article |
| banner | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | banner |
| button | [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md) | [Button](uiauto-supportbuttoncontroltype.md) | button |
| checkbox | [**ROLE_SYSTEM_CHECKBUTTON**](object-roles.md) | [CheckBox](uiauto-supportcheckboxcontroltype.md) | checkbox |
| columnheader | [**ROLE_SYSTEM_COLUMNHEADER**](object-roles.md) | [DataItem](uiauto-supportdataitemcontroltype.md) | columnheader |
| combobox | [**ROLE_SYSTEM_COMBOBOX**](object-roles.md) | [ComboBox](uiauto-supportcomboboxcontroltype.md) | combobox |
| complementary | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | complementary |
| contentinfo | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | contentinfo |
| definition | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | definition |
| description | [**ROLE_SYSTEM_TEXT**](object-roles.md) | [Text](uiauto-supporttextcontroltype.md) | description |
| dialog | [**ROLE_SYSTEM_DIALOG**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | dialog |
| directory | [**ROLE_SYSTEM_LIST**](object-roles.md) | [List](uiauto-supportlistcontroltype.md) | directory |
| document | [**ROLE_SYSTEM_CLIENT**](object-roles.md) | [Document](uiauto-supportdocumentcontroltype.md) | document |
| form | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | form |
| grid | [**ROLE_SYSTEM_TABLE**](object-roles.md) | [DataGrid](uiauto-supportdatagridcontroltype.md) | grid |
| gridcell | [**ROLE_SYSTEM_CELL**](object-roles.md) | [DataItem](uiauto-supportdataitemcontroltype.md) | gridcell |
| group | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | group |
| heading | [**ROLE_SYSTEM_TEXT**](object-roles.md) | [Text](uiauto-supporttextcontroltype.md) | heading |
| img | [**ROLE_SYSTEM_GRAPHIC**](object-roles.md) | [Image](uiauto-supportimagecontroltype.md) | img |
| link | [**ROLE_SYSTEM_LINK**](object-roles.md) | [Hyperlink](uiauto-supporthyperlinkcontroltype.md) | link |
| list | [**ROLE_SYSTEM_LIST**](object-roles.md) | [List](uiauto-supportlistcontroltype.md) | list |
| listbox | [**ROLE_SYSTEM_LIST**](object-roles.md) | [List](uiauto-supportlistcontroltype.md) | listbox |
| listitem | [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | [ListItem](uiauto-supportlistitemcontroltype.md) | listitem |
| log | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | log |
| main | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | main |
| marquee | [**ROLE_SYSTEM_ANIMATION**](object-roles.md) | [Text](uiauto-supporttextcontroltype.md) | marquee |
| menu | [**ROLE_SYSTEM_MENUPOPUP**](object-roles.md) | [Menu](uiauto-supportmenucontroltype.md) | menu |
| menubar | [**ROLE_SYSTEM_MENUBAR**](object-roles.md) | [MenuBar](uiauto-supportmenubarcontroltype.md) | menubar |
| menuitem | [**ROLE_SYSTEM_MENUITEM**](object-roles.md) | [MenuItem](uiauto-supportmenuitemcontroltype.md) | menuitem |
| menuitemcheckbox | [**ROLE_SYSTEM_CHECKBUTTON**](object-roles.md) | [CheckBox](uiauto-supportcheckboxcontroltype.md) | menuitemcheckbox |
| menuitemradio | [**ROLE_SYSTEM_RADIOBUTTON**](object-roles.md) | [RadioButton](uiauto-supportradiobuttoncontroltype.md) | menuitemradio |
| navigation | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | navigation |
| note | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportdocumentcontroltype.md) | note |
| option | [**ROLE_SYSTEM_LISTITEM**](object-roles.md) | [ListItem](uiauto-supportlistitemcontroltype.md) | option |
| presentation | [**ROLE_SYSTEM_PANE**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | presentation |
| progressbar | [**ROLE_SYSTEM_PROGRESSBAR**](object-roles.md) | [ProgressBar](uiauto-supportprogressbarcontroltype.md) | progressbar |
| radio | [**ROLE_SYSTEM_RADIOBUTTON**](object-roles.md) | [RadioButton](uiauto-supportradiobuttoncontroltype.md) | radio |
| radiogroup | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | radiogroup |
| region | [**ROLE_SYSTEM_PANE**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | region |
| row | [**ROLE_SYSTEM_ROW**](object-roles.md) | [DataItem](uiauto-supportdataitemcontroltype.md) | row |
| rowheader | [**ROLE_SYSTEM_ROWHEADER**](object-roles.md) | [DataItem](uiauto-supportdataitemcontroltype.md) | rowheader |
| scrollbar | [**ROLE_SYSTEM_SCROLLBAR**](object-roles.md) | [ScrollBar](uiauto-supportscrollbarcontroltype.md) | scrollbar |
| search | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | search |
| section | [**ROLE_SYSTEM_GROUPING**](object-roles.md) | [Group](uiauto-supportgroupcontroltype.md) | section |
| separator | [**ROLE_SYSTEM_SEPARATOR**](object-roles.md) | [Separator](uiauto-supportseparatorcontroltype.md) | separator |
| slider | [**ROLE_SYSTEM_SLIDER**](object-roles.md) | [Slider](uiauto-supportslidercontroltype.md) | slider |
| spinbutton | [**ROLE_SYSTEM_SPINBUTTON**](object-roles.md) | [Spinner](uiauto-supportspinnercontroltype.md) | spinbutton |
| status | [**ROLE_SYSTEM_STATUSBAR**](object-roles.md) | [StatusBar](uiauto-supportstatusbarcontroltype.md) | status |
| tab | [**ROLE_SYSTEM_PAGETAB**](object-roles.md) | [TabItem](uiauto-supporttabitemcontroltype.md) | tab |
| tablist | [**ROLE_SYSTEM_PAGETABLIST**](object-roles.md) | [Tab](uiauto-supporttabcontroltype.md) | tablist |
| tabpanel | [**ROLE_SYSTEM_PANE**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | tabpanel |
| textbox | [**ROLE_SYSTEM_TEXT**](object-roles.md) | [Document](uiauto-supportdocumentcontroltype.md) | textbox |
| timer | [**ROLE_SYSTEM_CLOCK**](object-roles.md) | [Pane](uiauto-supportpanecontroltype.md) | timer |
| toolbar | [**ROLE_SYSTEM_TOOLBAR**](object-roles.md) | [ToolBar](uiauto-supporttoolbarcontroltype.md) | toolbar |
| tooltip | [**ROLE_SYSTEM_TOOLTIP**](object-roles.md) | [ToolTip](uiauto-supporttooltipcontroltype.md) | tooltip |
| tree | [**ROLE_SYSTEM_OUTLINE**](object-roles.md) | [Tree](uiauto-supporttreecontroltype.md) | tree |
| treegrid | [**ROLE_SYSTEM_TABLE**](object-roles.md) | [DataGrid](uiauto-supportdatagridcontroltype.md) | treegrid |
| treeitem | [**ROLE_SYSTEM_OUTLINEITEM**](object-roles.md) | [TreeItem](uiauto-supporttreeitemcontroltype.md) | treeitem |

## W3C ARIA States and Properties Mapped to Microsoft Active Accessibility and UI Automation

W3C ARIA states and properties map to various Microsoft Active
Accessibility and UI Automation properties and functions. Most of the
ARIA states and properties are supported by the UI Automation
AriaProperties property. The exceptions are ARIA properties that take
object references (for example, the describedby ARIA property), and ARIA
properties that are supported by the accessibility object model. For
example, the ARIA activedescendent property is expected to be
represented as the element with focus in the accessibility object model.
The ARIA owns property should be also reflected in the accessibility
object model when it is specified.

AriaProperties is a string property that has a collection of name/value
pairs whose delimiters are the equal sign (=) and the semicolon (;), for
example, "checked=true;disabled=false". A backslash (\\ is used as an
escape when these delimiter characters, or a backslash, appear in the
values. The provider code can add verification to validate the original
ARIA properties in the Document Object Model, but it is not required.

[TABLE]

## Additional Considerations

UI Automation also offers a simple text object model with the
[Text](uiauto-implementingtextandtextrange.md) control pattern, which
supports embedding objects in a Document object. This enables user
agents and client applications to treat web content as an HTML document
or as a traditional desktop UI, depending on the end-user scenarios.

------------------------------------------------------------------------

