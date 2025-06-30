# Exposing Owner-Drawn Combo Box Items

- 2020-08-19

Feedback

## In this article

Application developers do not need to implement
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
to expose the items in an owner-drawn combo box that has the style
**CBS_HASSTRINGS** because Microsoft Active Accessibility exposes the
items in combo boxes with this style. The items in an owner-drawn combo
box with the **CBS_HASSTRINGS** style are displayed as text. However,
this style is also used with owner-drawn combo boxes that do not display
text so that the combo box items are exposed by Microsoft Active
Accessibility.

To allow Microsoft Active Accessibility to expose the items in an
owner-drawn combo box that does not display text:

- Use the **CBS_HASSTRINGS** style when creating the combo box.
- Create a textual counterpart that names or describes each item in the
  combo box.
- When adding items to the owner-drawn combo box, use the CB_ADDSTRING
  message to add the text that you want Microsoft Active Accessibility
  to expose. This text is not displayed, so it must not be part of the
  owner-drawn data. Add the owner-drawn item data using the
  CB_SETITEMDATA message.

When using the above method, note the following:

- If you use the **CBS_SORT** style, the combo box is sorted using the
  supplied strings and not the
  [WM_COMPAREITEM](https://learn.microsoft.com/en-us/windows/win32/controls/wm-compareitem)
  callback procedure.
- With owner-drawn variable combo boxes created with the style
  **CBS_OWNERDRAWVARIABLE**, use a global variable or some other
  mechanism to keep track of when the **itemData** member of the
  [MEASUREITEMSTRUCT](https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-measureitemstruct)
  is valid. The global variable is required because the system sends the
  [WM_MEASUREITEM](https://learn.microsoft.com/en-us/windows/win32/controls/wm-measureitem)
  message as soon as the string is added but before the item data is
  attached, and at this point the **itemData** member is not valid.
- To change the string for an item in a combo box with the
  **CBS_HASSTRINGS** style, delete the item with the
  [CB_DELETESTRING](https://learn.microsoft.com/en-us/windows/win32/controls/cb-deletestring)
  message and add the new string with the
  [CB_ADDSTRING](https://learn.microsoft.com/en-us/windows/win32/controls/cb-addstring)
  message.

 

 

------------------------------------------------------------------------

