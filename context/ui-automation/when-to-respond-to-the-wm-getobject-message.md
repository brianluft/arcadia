# When to Respond to the WM_GETOBJECT Message

- 2020-08-19

Feedback

## In this article

If an application supports Microsoft Active Accessibility or UI
Automation for a UI element, the application must not respond to the
[**WM_GETOBJECT**](wm-getobject.md) message before the object that
represents the UI element is fully initialized, or after the application
has begun to close. When an application creates a new window, the system
raises the [**EVENT_OBJECT_CREATE**](event-constants.md) WinEvent to
notify clients before sending the
[**WM_CREATE**](https://learn.microsoft.com/en-us/windows/desktop/winmsg/wm-create)
message to the application's window procedure. Because many applications
use **WM_CREATE** to start the initialization process, any accessibility
implementation of a UI element does not respond to the
[**WM_GETOBJECT**](wm-getobject.md) message until after the
application has finished processing the **WM_CREATE** message.

 

 

------------------------------------------------------------------------

