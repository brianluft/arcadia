# Header Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Header Control** objects for purposes of MSAA UI
Element Reference. How to create **Header Control** objects in various
UI frameworks is not described here. See the API reference documentation
for the UI framework you're using.

 

A header control displays headings at the top of columns of information
and lets the user sort the information by clicking the headings. Windows
Explorer uses a header control when the Details view is selected.

The window class name for a header control is WC_HEADER, which is
defined as "SysHeader32" in Commctrl.h.

## IAccessible Methods

A header control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

| Method | Comments |
|----|----|
| [**accDoDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accdodefaultaction) | This method performs the default action by clicking the header. |
| [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest) |  |
| [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation) |  |
| [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate) |  |
| [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect) |  |

 

## IAccessible Properties

A header control supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

| Property | Comments |
|----|----|
| [**get_accChildCount**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accchildcount) | The **ChildCount** property is zero. |
| [**get_accDefaultAction**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdefaultaction) | The **DefaultAction** property is "Click". |
| [**get_accFocus**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accfocus) |  |
| [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname) | The **Name** property is the same as the name of the column header. |
| [**get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent) | The **Parent** property is a window ( [**ROLE_SYSTEM_LIST**](object-roles.md) ) that surrounds the control and has the same window class name as the control. |
| [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole) | The **Role** property is [**ROLE_SYSTEM_COLUMNHEADER**](object-roles.md). |
| [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate) | The value for the **State** property is always [**STATE_SYSTEM_READONLY**](object-state-constants.md) and can also include [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md). |

 

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

