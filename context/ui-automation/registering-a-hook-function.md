# Registering a Hook Function

- 2019-08-23

Feedback

## In this article

Client applications receive WinEvents in a
[*WinEventProc*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
callback function. The actions performed by the callback function are
defined by the application, but the syntax must be as specified in the
prototype.

Before it can receive events, the function must be registered by calling
[**SetWinEventHook**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-setwineventhook).
The client can call **SetWinEventHook** more than once to register
different hook functions, or to set additional events for a previously
registered hook function.

When calling
[**SetWinEventHook**](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nf-winuser-setwineventhook)
the client specifies which events to receive and how to receive them.
The client can choose to:

- Receive all events or a specific set of events.
- Receive events from all threads or from a specific thread.
- Receive events from all processes or from a specific process.
- Handle events in process or out of process.

When an event is generated that matches the specified criteria, the
system calls the client's
[*WinEventProc*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
callback function (or "hook procedure"). The parameters that the hook
function receives tell the client about the window, object, and possible
child element that generated the event. A client uses these parameters
in an object retrieval call, such as
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent).

 

 

------------------------------------------------------------------------

