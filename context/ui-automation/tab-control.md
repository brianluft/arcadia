# Tab Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Tab Control** objects for purposes of MSAA UI
Element Reference. How to create **Tab Control** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A tab control defines multiple pages for the same area of a window or
dialog box. Each page consists of a set of information or a group of
controls that an application displays when the user selects the
corresponding tab. The Windows operating system uses tab controls to
display the taskbar buttons, with the exception of the **Start** button.

The window class name for a tab control is WC_TABCONTROL, which is
defined as "SysTabControl" in Commctrl.h.

## IAccessible Methods

A tab control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method clicks the page tab. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A tab control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

Tab controls incorrectly return S_OK from the
[**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
method when called with the [**SELFLAG_TAKEFOCUS**](selflag.md) flag.
Tab controls cannot take the keyboard focus.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

