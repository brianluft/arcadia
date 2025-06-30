# Native Active Accessibility Implementation

- 2019-08-23

Feedback

## In this article

User interface elements that implement the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface are said to provide a *native implementation*. Although the
development cost for implementing **IAccessible** (or any other
Component Object Model (COM) interface) can be high, the benefit is
complete control over the information exposed to clients.

If your application uses custom controls or other controls that cannot
be proxied by Oleacc.dll, you will need to provide a native
implementation.

 

 

------------------------------------------------------------------------

