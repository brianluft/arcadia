# Menu Bar (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Menu Bar** objects for purposes of MSAA UI
Element Reference. How to create **Menu Bar** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A menu bar is the area of a window immediately beneath the title bar
that contains menu items such as **File**, **Edit**, **Window**, and
**Help**. Microsoft Active Accessibility also creates a menu bar object
for a system menu, which is the menu in the top left corner of the title
bar and contains menu items such as **Restore**, **Move**, **Size**,
**Minimize**, and **Maximize**.

Note

Because menu bar controls do not receive focus, the
[**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
and
[**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus)
methods are not supported for this control.

## IAccessible Methods

Menu bar controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Menu bar controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

The system triggers more than one
[**EVENT_SYSTEM_MENUSTART**](event-constants.md) event that does not
always have a corresponding
[**EVENT_SYSTEM_MENUEND**](event-constants.md) event. Additionally,
the system does not trigger the
[**EVENT_SYSTEM_MENUPOPUPSTART**](event-constants.md) and
[**EVENT_SYSTEM_MENUPOPUPEND**](event-constants.md) events
consistently. This is a known issue and is being addressed.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

[**Menu Item**](menu-item.md)

[**Pop-up Menu**](pop-up-menu.md)

------------------------------------------------------------------------

