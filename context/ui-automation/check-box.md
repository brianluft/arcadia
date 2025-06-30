# Check Box (MSAA UI Element Reference)

- 2020-08-19

Feedback

## In this article

Note

This topic describes **Check Box** objects for purposes of MSAA UI
Element Reference. How to create **Check Box** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

Check boxes are used to enable or disable one or more features or
options from a set, usually within a dialog box. Typically, a check box
contains a small box with adjoining text. When an option is selected, a
check mark appears in the box.

The window class name for a check box is "BUTTON".

## IAccessible Methods

Check boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method calls [**PostMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-postmessagea) with the [**BM_CLICK**](https://learn.microsoft.com/en-us/windows/desktop/Controls/bm-click) button message to click the check box. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

Check boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

