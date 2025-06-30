# Dual Interfaces: IAccessible and IDispatch

- 2020-08-19

Feedback

## In this article

Server developers must provide the standard Component Object Model (COM)
interface [**IDispatch**](idispatch-interface.md) for their accessible
objects. The IDispatch interface allows client applications written in
Microsoft Visual Basic and various scripting languages to use the
methods and properties exposed by
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible).
Because an accessible object provides access to an object either
indirectly through
[IDispatch::Invoke](https://learn.microsoft.com/en-us/windows/win32/api/oaidl/nf-oaidl-idispatch-invoke)
or directly with **IAccessible**, it is said to have a dual interface.

When C/C++ clients get back an IDispatch interface pointer, clients can
call
[**QueryInterface**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-queryinterface(q))
to try converting the IDispatch interface pointer to an
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface pointer. To call the **IAccessible** methods indirectly, C/C++
clients call IDispatch::Invoke. For improved performance, call the
**IAccessible** methods to use the object directly.

For a list of the dispatch IDs (DISPIDs) that **IDispatch** uses to
identify the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods and properties, see [Appendix C: IAccessible
DISPIDs](appendix-c--iaccessible-dispids.md).

Note

Under version 2.0 and later of Microsoft Active Accessibility, servers
do not have to fully implement the methods of
[**IDispatch**](idispatch-interface.md) but can simply return
E_NOTIMPL after initializing any out parameters, as shown in the
following example.

 

``` lang-C++
HRESULT STDMETHODCALLTYPE AccServer::GetTypeInfoCount(UINT* pctinfo)
{
    *pctinfo = 0;
    return E_NOTIMPL;
};
```

 

 

------------------------------------------------------------------------

