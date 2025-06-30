# Static Text (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Static text controls provide a convenient way to display text on dialog
boxes and other windows. Static text controls often serve as labels for
other controls.

The window class name for a static text control is "STATIC".

## IAccessible Methods

Static text controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Static text controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- The
  [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)
  method returns DISP_E_MEMBERNOTFOUND when it is called with
  [**SELFLAG_TAKEFOCUS**](selflag.md) on a static text object.
- Static controls with the SS_ICON style return invalid data in the
  **Name** property.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

