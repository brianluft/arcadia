# Exposing a Native Object Model Interface

- 2019-08-23

Feedback

## In this article

If a UI element supports a native object model other than Microsoft
Active Accessibility or UI Automation, it can expose the custom
interface by responding to [**WM_GETOBJECT**](wm-getobject.md)
messages that include the [**OBJID_NATIVEOM**](object-identifiers.md)
object identifier. To respond, the UI element should return the value
retrieved by a call to the
[**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
function.

A client can retrieve an interface from a UI element that supports a
native object model by calling the
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
function and specifying [**OBJID_NATIVEOM**](object-identifiers.md) as
the second parameter.

 

 

------------------------------------------------------------------------

