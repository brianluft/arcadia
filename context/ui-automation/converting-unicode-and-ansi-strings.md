# Converting Unicode and ANSI Strings

- 2020-08-19

Feedback

## In this article

Microsoft Active Accessibility uses Unicode strings as defined by the
**BSTR** data type. If your application does not use Unicode strings, or
if you want to convert strings for certain API calls, use the
[**MultiByteToWideChar**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-multibytetowidechar)
and
[**WideCharToMultiByte**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-widechartomultibyte)
Microsoft Win32 functions to perform the necessary conversion.

Use
[**WideCharToMultiByte**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-widechartomultibyte)
to convert a Unicode string to an ANSI string. The
[**MultiByteToWideChar**](https://learn.microsoft.com/en-us/windows/desktop/api/stringapiset/nf-stringapiset-multibytetowidechar)
function converts an ANSI string to a Unicode string.

Use
[**SysAllocString**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-sysallocstring)
and
[**SysFreeString**](https://learn.microsoft.com/en-us/previous-versions/windows/desktop/api/oleauto/nf-oleauto-sysfreestring)
to allocate and free **BSTR** data types.

For more information about these string functions, see their references
in the Windows Software Development Kit (SDK).

 

 

------------------------------------------------------------------------

