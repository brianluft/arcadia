# Combo Box (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Combo Box** objects for purposes of MSAA UI
Element Reference. How to create **Combo Box** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

 

A combo box is a list box combined with a static control or an edit
control that displays the currently selected item in the list box
portion of the combo box. The list box portion of the control is
displayed at all times or only drop down when the user selects the
drop-down arrow (which is a push button) next to the control. If the
selection field is an edit control, the user can enter information not
in the list; otherwise, the user can only select items in the list.

The window class name for a combo box is "COMBOBOX".

The contents of the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties depend on which of the following parts of the combo box is
queried by the client:

- The combo box window
- The edit control or static text control
- The drop-down arrow (which is a push button)
- The list box
- The list items in the list box

## IAccessible Methods

Combo boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction)
- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Combo boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

- [**get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild)

- [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount)—The
  following table shows the child count value for different parts of the
  combo box.

  | Combo box part   | ChildCount               |
  |------------------|--------------------------|
  | Combo box window | 3                        |
  | Edit control     | 0                        |
  | Drop-down arrow  | 0                        |
  | List box         | The number of list items |
  | List item        | 0                        |

   

- [**get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction)—The
  following table shows the **DefaultAction** property for different
  parts of a combo box.

  | Combo box part | DefaultAction |
  |----|----|
  | Combo box window | None |
  | Edit control | None |
  | Drop-down arrow | "Open" or "Close" depending on the state of the drop-down list |
  | List box | None |
  | List item | "Double Click" |

   

- [**get_accDescription**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdescription)

- [**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus)

- [**get_accHelp**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelp)

- [**get_accHelpTopic**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acchelptopic)

- [**get_accKeyboardShortcut**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_acckeyboardshortcut)—The
  following table shows the **KeyboardShortcut** property for different
  parts of a combo box.

  | Combo box part   | KeyboardShortcut               |
  |------------------|--------------------------------|
  | Combo box window | Access key of associated label |
  | Edit control     | None                           |
  | Drop-down arrow  | "Alt+Down Arrow"               |
  | List box         | None                           |
  | List item        | None                           |

   

  The access key for a combo box is the underlined character in the text
  from an associated static text control that labels the combo box. For
  example, on a standard Open dialog box that opens files, such as in
  Microsoft WordPad, the combo box labeled "Files of type:" has the
  **KeyboardShortcut** "Alt+t".

- [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname)—The
  following table shows the **Name** property for different parts of a
  combo box.

  | Combo box part | Name |
  |----|----|
  | Combo box window | Static text control used as a label |
  | Edit control | Static text control used as a label |
  | Drop-down arrow | "Open" or "Close" depending on the state of the drop-down list |
  | List box | Associated label |
  | List item | Text of the list item |

   

  The **Name** property of a combo box, its child edit control, and its
  child list box is the text from an associated static text control that
  labels the combo box. For example, on a standard Open dialog box that
  opens files, such as in WordPad, the **Name** properties for the two
  combo boxes are "Look in:" and "Files of type:".

- [**get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent)—The
  following table shows the parent value for different parts of a combo
  box.

  | Combo box part | Parent |
  |----|----|
  | Combo box window | A window with the **Role** property of [**ROLE_SYSTEM_WINDOW**](object-roles.md) that surrounds the combo box and has the same **Name** property and window class name as the combo box. |
  | Edit control (or static text control) | The combo box window. |
  | Drop-down arrow | The combo box window. |
  | List box parent window | The combo box window. This window surrounds the list box. |
  | List box | The list box parent window. |
  | List item | The list box. |

   

- [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole)—The
  following table shows the **Role** property for different parts of a
  combo box.

  | Combo box part | [Role](object-roles.md) |
  |----|----|
  | Combo box window | [**ROLE_SYSTEM_COMBOBOX**](object-roles.md) |
  | Edit control (or static text control) | [**ROLE_SYSTEM_TEXT**](object-roles.md) or [**ROLE_SYSTEM_STATICTEXT**](object-roles.md) |
  | Drop-down arrow | [**ROLE_SYSTEM_PUSHBUTTON**](object-roles.md) |
  | List box | [**ROLE_SYSTEM_LIST**](object-roles.md) |
  | List item | [**ROLE_SYSTEM_LISTITEM**](object-roles.md) |

   

- [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate)—The
  following table shows the **State** property for different parts of a
  combo box.

  | Combo box part | [Possible states](object-state-constants.md) |
  |----|----|
  | Combo box window | [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) \| [**STATE_SYSTEM_EXPANDED**](object-state-constants.md) \| [**STATE_SYSTEM_COLLAPSED**](object-state-constants.md) |
  | Edit control | [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |
  | Drop-down arrow | 0, which means the button is visible and not pressed; or [**STATE_SYSTEM_PRESSED**](object-state-constants.md) \| [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| STATE_SYSTEM_NORMAL |
  | List box | [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_UNAVAILABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FLOATING**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |
  | List item | [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSABLE**](object-state-constants.md) \| [**STATE_SYSTEM_FOCUSED**](object-state-constants.md) \| [**STATE_SYSTEM_SELECTABLE**](object-state-constants.md) \| [**STATE_SYSTEM_SELECTED**](object-state-constants.md) \| [**STATE_SYSTEM_NORMAL**](object-state-constants.md) |

   

- [**get_accValue**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accvalue)—The
  following table shows the **Value** property for different parts of a
  combo box.

  | Combo box part   | Value                                |
  |------------------|--------------------------------------|
  | Combo box window | Text of currently selected list item |
  | Edit control     | Text of currently selected list item |
  | Drop-down arrow  | None                                 |
  | List box         | None                                 |
  | List item        | None                                 |

   

## Notes

- When
  [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
  is called with the [**NAVDIR_NEXT**](navigation-constants.md) flag
  on the list box part of a combo box, it incorrectly navigates to the
  tray window when it should return **VT_EMPTY**.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

