# WM_GETOBJECT message

- 2020-12-11

Feedback

## In this article

Sent by both Microsoft Active Accessibility and Microsoft UI Automation
to obtain information about an accessible object contained in a server
application.

Applications never send this message directly. Microsoft Active
Accessibility sends this message in response to calls to
[**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint),
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent),
or
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow).
However, server applications handle this message. UI Automation sends
this message in response to calls to
[**IUIAutomation::ElementFromHandle**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfromhandle),
[**ElementFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfrompoint),
and
[**GetFocusedElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-getfocusedelement),
and when handling events for which a client has registered.

``` lang-C++
dwFlags = (WPARAM)(DWORD) wParam;
dwObjId = (LPARAM)(DWORD) lParam;
```

## Parameters

*dwFlags*

Provides additional information about the message and is used only by
the system. Servers pass *dwFlags* as the *wParam* parameter in the call
to
[**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
when handling the message.

*dwObjId*

Object identifier. This value is one of the [object
identifier](object-identifiers.md) constants or a custom object
identifier. A server application must check this value to identify the
type of information being requested. Before comparing this value against
the OBJID\_ values, the server must cast it to **DWORD**; otherwise, on
64-bit Windows, the sign extension of the *lParam* can interfere with
the comparison.

- If *dwObjId* is one of the OBJID\_ values such as
  [**OBJID_CLIENT**](object-identifiers.md), the request is for a
  Microsoft Active Accessibility object that implements
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible).
- If *dwObjId* is equal to **UiaRootObjectId**, the request is for a UI
  Automation provider. If the server is implementing UI Automation, it
  should return a provider using the
  [**UiaReturnRawElementProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiareturnrawelementprovider)
  function.
- If *dwObjId* is [**OBJID_NATIVEOM**](object-identifiers.md), the
  request is for the control's underlying object model. If the control
  supports this request, it should return an appropriate COM interface
  by calling the
  [**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
  function.
- If *dwObjId* is
  [**OBJID_QUERYCLASSNAMEIDX**](object-identifiers.md), the request is
  for the control to identify itself as a standard Windows control or a
  common control implemented by the common control library
  (ComCtrl.dll).

## Return value

If the window or control does not need to respond to this message, it
should pass the message to the
[**DefWindowProc**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-defwindowproca)
function; otherwise, the window or control should return a value that
corresponds to the request specified by *dwObjId*:

- If the window or control implements UI Automation, the window or
  control should return the value obtained by a call to the
  [**UiaReturnRawElementProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiareturnrawelementprovider)
  function.
- If *dwObjId* is [**OBJID_NATIVEOM**](object-identifiers.md) and the
  window exposes a native Object Model, the windows should return the
  value obtained by a call to the
  [**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
  function.
- If *dwObjId* is [**OBJID_CLIENT**](object-identifiers.md) and the
  window implements
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible),
  the window should return the value obtained by a call to the
  [**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
  function.

## Remarks

When a client calls
[**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow)
or any of the other **AccessibleObjectFrom***X* functions that retrieve
an interface to an object, Microsoft Active Accessibility sends the
**WM_GETOBJECT** message to the appropriate window procedure within the
appropriate server application. While processing **WM_GETOBJECT**,
server applications call
[**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)
and use the return value of this function as the return value for the
message. Microsoft Active Accessibility, in conjunction with the COM
library, performs the appropriate marshaling and passes the interface
pointer from the server back to the client.

Servers do not respond to **WM_GETOBJECT** before the object is fully
initialized or after it begins to close down. When an application
creates a new window, the system sends
[**EVENT_OBJECT_CREATE**](event-constants.md) to notify clients before
it sends the
[WM_CREATE](https://learn.microsoft.com/en-us/windows/win32/winmsg/wm-create)
message to the application's window procedure. Because many applications
use WM_CREATE to start their initialization process, servers do not
respond to the **WM_GETOBJECT** message until finished processing the
**WM_CREATE** message.

A server uses **WM_GETOBJECT** to perform the following tasks:

- [Create New Accessible Objects](create-new-accessible-objects.md)
- [Reuse Existing Pointers to
  Objects](reuse-existing-pointers-to-objects.md)
- [Create New Interfaces to the Same
  Object](create-new-interfaces-to-the-same-object.md)

For clients, this means that they might receive distinct interface
pointers for the same user interface element, depending on the server's
action. To determine if two interface pointers point to the same user
interface element, clients compare
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties of the object. Comparing pointers does not work.

## Requirements

[TABLE]

## See also

[How to Handle WM_GETOBJECT](how-to-handle-wm-getobject.md)

[How WM_GETOBJECT Works](how-wm-getobject-works.md)

[**LresultFromObject**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-lresultfromobject)

------------------------------------------------------------------------

