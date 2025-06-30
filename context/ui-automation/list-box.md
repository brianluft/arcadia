# List Box (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **List Box** objects for purposes of MSAA UI
Element Reference. How to create **List Box** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

List boxes display a list from which a user can select one or more
items. A list box is created with a vertical scroll bar, a horizontal
control bar, or both.

The window class name for a list box is "LISTBOX".

## IAccessible Methods

List boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | The list box object itself does not have a **DefaultAction** property; however, [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) double clicks list box items. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) | The [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) method returns zero if the tested point is within the list box but not on an item in the list box. If the tested point is on an item in the list box, **accHitTest** returns the index of the list box item. |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

## IAccessible Properties

List boxes support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

[**Combo Box**](combo-box.md)

[**Scroll Bar**](scroll-bar.md)

------------------------------------------------------------------------

