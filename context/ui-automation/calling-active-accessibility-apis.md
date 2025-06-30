# Calling Active Accessibility APIs

- 2020-08-19

Feedback

## In this article

Microsoft Active Accessibility provides application programming
interfaces (APIs) for both clients and servers. Most are implemented in
the Microsoft Active Accessibility dynamic-link library, Oleacc.dll, but
[**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent),
[**SetWinEventHook**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-setwineventhook),
and
[**UnhookWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-unhookwinevent)
are implemented in user32.dll, which is a core component of the
Microsoft Windows operating system.

Computers running Windows 95 or Microsoft Windows NT 4.0 do not have
Oleacc.dll and the correct version of user32.dll installed because
Microsoft Active Accessibility was incorporated in stages into
succeeding versions of Windows. As a result, applications that run on
these platforms explicitly link to Oleacc.dll at run time using the
[**LoadLibrary**](https://learn.microsoft.com/en-us/windows/desktop/api/libloaderapi/nf-libloaderapi-loadlibrarya)
function instead of relying on import libraries. Active Accessibility
1.3 supports Windows 95 and Microsoft Windows NT 4.0. Earlier versions
of Windows are not supported by Microsoft Active Accessibility.

Server applications use the
[**GetProcAddress**](https://learn.microsoft.com/en-us/windows/desktop/api/libloaderapi/nf-libloaderapi-getprocaddress)
function to retrieve the address of a Microsoft Active Accessibility
function and then make the call through a function pointer. If calling a
function that was implemented in Oleacc.dll, server applications use the
handle returned from
[**LoadLibrary**](https://learn.microsoft.com/en-us/windows/desktop/api/libloaderapi/nf-libloaderapi-loadlibrarya)
in the call to **GetProcAddress**. If calling a function defined in
user32.dll, server applications call
[**GetModuleHandle**](https://learn.microsoft.com/en-us/windows/desktop/api/libloaderapi/nf-libloaderapi-getmodulehandlea)
specifying "USER32" and use the returned module handle in the call to
**GetProcAddress**.

For example, if an application uses
[**NotifyWinEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-notifywinevent),
it calls
[**GetProcAddress**](https://learn.microsoft.com/en-us/windows/desktop/api/libloaderapi/nf-libloaderapi-getprocaddress)
using the module handle of user32.dll to get the address of the
function. If the call is successful (meaning that this version of
Windows supports Microsoft Active Accessibility), then the application
sets a flag that indicates that it is safe to call **NotifyWinEvent**.
The address received from **GetProcAddress** is stored in a function
pointer variable and used throughout the code.

 

 

------------------------------------------------------------------------

