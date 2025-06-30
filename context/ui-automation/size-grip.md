# Size Grip (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

The size grip is a special mouse pointer in the lower-right corner of a
window that allows a user to click and drag the size grip to resize the
window.

## IAccessible Methods

The size grip supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)

## IAccessible Properties

The size grip supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

| Property | Comments |
|----|----|
| [**get_accDescription**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accdescription) | The **Description** property is "Can be used to resize a window's width and height". |
| [**get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname) | The **Name** property is "Size box". |
| [**get_accParent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accparent) | The window that contains the size grip. |
| [**get_accRole**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accrole) | The **Role** property is [**ROLE_SYSTEM_GRIP**](object-roles.md). |
| [**get_accState**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accstate) | The value for the **State** property is zero, which means the object is visible, or [**STATE_SYSTEM_INVISIBLE**](object-state-constants.md). |

 

## Related topics

[IAccessible](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

