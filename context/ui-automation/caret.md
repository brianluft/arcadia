# Caret (MSAA UI Element Reference)

- 2021-08-19

Feedback

## In this article

Note

This topic describes carets for purposes of MSAA UI Element Reference.
How to use carets in various UI frameworks is not described here. See
the API reference documentation for the UI framework you're using.

 

The caret is a flashing line, block, or bitmap in the client area of a
window or in a control that accepts keyboard input. It indicates the
place at which text or graphics are inserted. Because only one window at
a time has the keyboard focus, there is only one caret in the system.

## IAccessible Methods

The caret supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)

## IAccessible Properties

The caret supports the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

 

## Notes

- Unlike other UI elements, the caret object does not have an associated
  window handle. To obtain access to the caret object, clients must set
  a
  [*WinEventProc*](https://learn.microsoft.com/en-us/windows/desktop/api/Winuser/nc-winuser-wineventproc)
  and wait for the caret object to generate events.

- The caret object in the rich edit control provided by Riched20.dll
  (which is used in text editors such as Microsoft WordPad in
  Windows 98) does not send any
  [WinEvents](winevents-infrastructure.md) when its position is
  changed during text selection. When users press SHIFT and arrow keys
  to select text, the caret object does not trigger the
  [**EVENT_OBJECT_LOCATIONCHANGE**](event-constants.md) WinEvent.
  Similarly, when the selection is set programmatically through rich
  edit messages, the caret object does not send any events to indicate
  its new position.

  All applications that use Riched20.dll exhibit this problem.
  Applications using earlier versions of the rich edit control correctly
  send events based on the selection.

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

 

 

------------------------------------------------------------------------

