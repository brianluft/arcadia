# COM and Unicode Guidelines

- 2020-08-19

Feedback

## In this article

Because Microsoft Active Accessibility is based on Component Object
Model (COM), developers need a moderate level of understanding about COM
objects and interfaces and must know how to perform basic tasks (for
example, how to initialize the COM library). Server developers need to
understand how to design classes that implement the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
interface and how to create accessible objects.

You also need a moderate level of understanding about Unicode to use
many of the Microsoft Active Accessibility functions that return
strings.

To use Microsoft Active Accessibility effectively, you should understand
the following COM and Unicode functions, structures, data types, and
interfaces. Limited information about some of these items is provided in
this documentation.

### Functions:

- [**OleInitialize**](https://learn.microsoft.com/en-us/windows/desktop/api/ole2/nf-ole2-oleinitialize)
- [**CoInitialize**](https://learn.microsoft.com/en-us/windows/desktop/api/objbase/nf-objbase-coinitialize)
  or
  [**CoInitializeEx**](https://learn.microsoft.com/en-us/windows/desktop/api/combaseapi/nf-combaseapi-coinitializeex)
- [**IUnknown::AddRef**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-addref)
  and
  [**IUnknown::Release**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nf-unknwn-iunknown-release)
- [**VariantInit**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-variantinit)
  and
  [**VariantClear**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-variantclear)
- [**MultiByteToWideChar**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-multibytetowidechar)
  and
  [**WideCharToMultiByte**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-widechartomultibyte)
- [**SysAllocString**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-sysallocstring)
  and
  [**SysFreeString**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-sysfreestring)

### Structures and data types:

- [**VARIANT**](variant-structure.md)
- [**HRESULT**](https://learn.microsoft.com/en-us/windows/desktop/com/structure-of-com-error-codes)
- [**BSTR**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/automat/bstr)

### COM Interfaces:

- [**IUnknown**](https://learn.microsoft.com/en-us/windows/desktop/api/unknwn/nn-unknwn-iunknown)
- [**IDispatch**](idispatch-interface.md)
- [**IEnumVARIANT**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oaidl/nn-oaidl-ienumvariant)

## In this section

- [VARIANT Structure](variant-structure.md)
- [IDispatch Interface](idispatch-interface.md)
- [Converting Unicode and ANSI
  Strings](converting-unicode-and-ansi-strings.md)

 

 

------------------------------------------------------------------------

