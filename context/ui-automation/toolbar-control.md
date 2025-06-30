# Toolbar Control (MSAA UI Element Reference)

- 2020-08-19

Feedback

## In this article

Note

This topic describes **Toolbar Control** objects for purposes of MSAA UI
Element Reference. How to create **Toolbar Control** objects in various
UI frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A toolbar control contains buttons that carry out menu commands and is
usually contained within a window below the menu bar.

The window class name for a toolbar control is TOOLBARCLASSNAME, which
is defined as "ToolbarWindow32" in Commctrl.h.

## IAccessible Methods

A toolbar control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The toolbar itself does support the [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method. For the buttons on the toolbar, **accDoDefaultAction** calls [**PostMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-postmessagea) with the [**BM_CLICK**](https://learn.microsoft.com/en-us/windows/desktop/Controls/bm-click) message to click the specified button. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A toolbar control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

The buttons on a toolbar send
[**EVENT_OBJECT_STATECHANGE**](event-constants.md) events.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

