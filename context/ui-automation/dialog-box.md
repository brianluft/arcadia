# Dialog Box (MSAA UI Element Reference)

- 2020-08-19

Feedback

## In this article

Note

This topic describes **Dialog Box** objects for purposes of MSAA UI
Element Reference. How to create **Dialog Box** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

A dialog box is a temporary window that an application creates to
retrieve user input. An application uses dialog boxes to prompt the user
for additional information about commands that the user has chosen from
a menu. A dialog box contains one or more controls (child windows) with
which the user enters text, chooses options, or directs the action of
the command.

The window class name for dialog boxes is "#32770".

## IAccessible Methods

A dialog box supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | If the dialog box contains a default push button, the [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) method calls [**PostMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-postmessagea) with the [**BM_CLICK**](https://learn.microsoft.com/en-us/windows/desktop/Controls/bm-click) button message to click the default push button. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

A dialog box supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Remarks

The dialog object does not support the
[**get_accChild**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchild)
method. To obtain an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer to a control on a dialog box, clients must obtain the
window handle of the control and then call
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow).

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

