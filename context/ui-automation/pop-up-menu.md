# Pop-up Menu (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Pop-up Menu** objects for purposes of MSAA UI
Element Reference. How to create **Pop-up Menu** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A pop-up menu displays a list of menu commands. Microsoft Active
Accessibility creates a menu pop-up object when a menu item in a menu
bar is opened. Microsoft Active Accessibility also creates menu pop-up
objects for context menus, which are displayed when the user
right-clicks a user interface element.

The window class name for a pop-up menu is "#32768".

## IAccessible Methods

A pop-up menu supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

A pop-up menu supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- Pop-up menu objects do not trigger
  [**EVENT_OBJECT_CREATE**](event-constants.md) and
  [**EVENT_OBJECT_DESTROY**](event-constants.md) events.
- Multi-column menus do not support the
  [**NAVDIR_LEFT**](navigation-constants.md) or
  [**NAVDIR_RIGHT**](navigation-constants.md) flags of the
  [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
  method.
- The events [**EVENT_SYSTEM_MENUPOPUPSTART**](event-constants.md) and
  [**EVENT_SYSTEM_MENUPOPUPEND**](event-constants.md) are not sent
  consistently. This is a known issue and is being addressed.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

[**Menu Bar**](menu-bar.md)

[**Menu Item**](menu-item.md)

------------------------------------------------------------------------

