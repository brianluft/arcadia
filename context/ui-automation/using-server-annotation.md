# Using Server Annotation

- 2020-08-19

Feedback

## In this article

This topic provides information about using server annotation to specify
a callback object.

**To override a property that specifies a callback object**

1.  Obtain an
    [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
    interface pointer to the accessible element that is to be annotated.
2.  Call
    [**QueryInterface**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-queryinterface(q))
    on the accessible element to get an
    [**IAccIdentity**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccidentity)
    interface pointer.
3.  Call
    [**IAccIdentity::GetIdentityString()**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccidentity-getidentitystring)
    on the
    [**IAccIdentity**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccidentity)
    interface pointer to obtain a string that uniquely identifies the
    accessible element that is to be annotated.
4.  Use
    [**CoCreateInstance**](https://learn.microsoft.com/en-us/windows/desktop/api/combaseapi/nf-combaseapi-cocreateinstance)
    or
    [**CoCreateInstanceEx**](https://learn.microsoft.com/en-us/windows/desktop/api/combaseapi/nf-combaseapi-cocreateinstanceex)
    to create the
    [**IAccPropServices**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccpropservices)
    object.
5.  Create a Component Object Model (COM) object that implements
    [**IAccPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccpropserver).
6.  Call
    [**IAccPropServices::SetPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-setpropserver),
    passing the identity string, a GUID indicating the property to be
    overridden, and a pointer to the
    [**IAccPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccpropserver)
    callback object.
7.  Release interface pointers and free memory.

When a client requests the property of the accessible element, the
callback object will be called and will return the value to the client.

As when specifying a value, server developers can alternatively use the
[**IAccPropServices::ComposeHwndIdentityString**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-composehwndidentitystring)
method to obtain an identity string; or they can use the
[**IAccPropServices::SetHwndPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-sethwndpropserver)
method and specify the *hwnd*, *idObject*, or *idChild* parameters
instead of an identity string.

When using either
[**SetPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-setpropserver)
or
[**SetHwndPropServer**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-sethwndpropserver)
on a container object, server developers can optionally specify that the
overriding information should also apply to all element children of that
container.

Servers can explicitly clear the annotation at any time by using
[**IAccPropServices::ClearProps**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccpropservices-clearprops).
This is usually not required, as the annotation service will
automatically clean up and release annotation information when the
accessible element being annotated disappears.

Below is a list of properties that can be annotated using this
procedure.

## Properties Supported When Specifying a Callback

When specifying a callback, the following properties can be annotated.
Currently these properties cannot be annotated directly by specifying a
value.

[TABLE]

------------------------------------------------------------------------

