# How Clients Obtain Child IDs

- 2020-08-19

Feedback

## In this article

Client developers can get an object's child ID in the following ways:

- Call
  [**AccessibleChildren**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessiblechildren).
  This function retrieves an array of
  [**VARIANT**](variant-structure.md) structures.
- Query the object to see if it supports the
  [**IEnumVARIANT**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oaidl/nn-oaidl-ienumvariant)
  interface. If it is present, use
  [**IEnumVARIANT::Next**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oaidl/nf-oaidl-ienumvariant-next)
  obtain child IDs.
- Collect the child IDs by calling the parent object's
  [**IAccessible::accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
  method.

Note

It is the responsibility of the client to free the memory used for the
[**VARIANT**](variant-structure.md) structures. Clients also must call
[**IUnknown::Release**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-release)
on any [**IDispatch**](idispatch-interface.md) interface that is
returned.

 

 

 

------------------------------------------------------------------------

