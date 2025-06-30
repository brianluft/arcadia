# Guarding Against Reentrancy in Hook Functions

- 2020-08-19

Feedback

## In this article

While a hook function processes an event, additional events may be
triggered, which may cause the hook function to reenter before the
processing for the original event is finished. The problem with
reentrancy in hook functions is that events are completed out of
sequence unless the hook function handles this situation.

For example, consider a case where a hook function in a screen reader
program is processing the
[**EVENT_OBJECT_VALUECHANGE**](event-constants.md) event for an edit
control. If, while processing the first value change event the hook
function is reentered to process a subsequent value change event, the
second event is completed before the first event. This situation results
in the screen reader conveying inaccurate information to the user.

Because event processing is interrupted, additional events might be
received any time the hook function calls a function that causes the
owning thread's message queue to get checked. This happens when any of
the following are called within the hook function:

- The Windows
  [**SendMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-sendmessage),
  [**GetMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-getmessage),
  [**PeekMessage**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-peekmessagea),
  [**DialogBox**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-dialogboxa),
  or
  [**MessageBox**](https://learn.microsoft.com/en-us/windows/desktop/api/winuser/nf-winuser-messagebox)
  function
- The Microsoft Active Accessibility functions
  [**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent),
  [**AccessibleObjectFromWindow**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromwindow),
  [**AccessibleObjectFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfrompoint)
- An
  [**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
  interface or other Component Object Model (COM) property or method
  that crosses process boundaries

Because hook functions call
[**AccessibleObjectFromEvent**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-accessibleobjectfromevent)
and
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties and methods, it is not possible to prevent reentrancy. The
only solution is for client developers to add code in the hook function
that detects reentrancy and take appropriate action if the hook function
is reentered.

 

 

------------------------------------------------------------------------

