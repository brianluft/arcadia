# Menu Item (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Menu Item** objects for purposes of MSAA UI
Element Reference. How to create **Menu Item** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A menu item represents a particular item in a menu bar or pop-up menu.
For example, Microsoft Active Accessibility creates a menu item object
for the **File** menu in the menu bar. Similarly, Microsoft Active
Accessibility creates a menu item object for the **Open** menu item from
the **File** pop-up menu.

The window class name for a menu item is "#32768".

## IAccessible Methods

A menu item supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | For menu items from the menu bar, [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) either displays or closes the menu depending on the state of the menu. For menu items from a pop-up menu, **accDoDefaultAction** clicks the menu item to execute the menu command. |
| [**acchittest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A menu item supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- When used on a menu item,
  [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction)
  returns S_OK but fails to perform the action if the character used in
  the access key is ?, !, @, or any other character that requires the
  SHIFT key or another modifier key. This also happens on international
  keyboards with an access key character that requires the ALT GR key to
  be pressed.
- The
  [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
  method with [**SELFLAG_TAKEFOCUS**](selflag.md) does not cause a
  menu item to open or close a pop-up menu. Clients use the
  [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction)
  method to open or close a pop-up menu.
- A menu bar item that does not display a pop-up menu returns
  "Application" for the **Name** property instead of the name of the
  menu item.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

[**Menu Bar**](menu-bar.md)

[**Pop-up Menu**](pop-up-menu.md)

------------------------------------------------------------------------

