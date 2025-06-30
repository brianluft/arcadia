# Edit Control (MSAA UI Element Reference)

- 2019-08-23

Feedback

## In this article

Note

This topic describes **Edit Control** objects for purposes of MSAA UI
Element Reference. How to create **Edit Control** objects in various UI
frameworks is not described here. See the API reference documentation
for the UI framework you're using.

Edit controls let a user view and edit text. Edit controls are created
with many different styles such as ES_MULTILINE. This style creates a
multiline edit control, such as the client area of Notepad, and
ES_READONLY, which creates a read-only edit control.

Microsoft Active Accessibility does not make a distinction between edit
controls created with the window class name "EDIT" and rich edit
controls created with the window class name "RichEdit" or "RichEdit20A".

## IAccessible Methods

Edit controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
methods:

- [**accHitTest**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acchittest)
- [**accLocation**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-acclocation)
- [**accNavigate**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accnavigate)
- [**accSelect**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-accselect)

## IAccessible Properties

Edit controls support the following
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties:

[TABLE]

## Notes

- Microsoft Active Accessibility does not support the selection of the
  text contained in edit and rich edit controls because the text is
  exposed as a string in the object's **Value** property.

- The rich edit control provided by Riched20.dll (which is used in text
  editors such as WordPad in Windows 98) does not send any WinEvents
  when the caret position is changed during text selection. When users
  press SHIFT and arrow keys to select text, the caret object does not
  trigger the [**EVENT_OBJECT_LOCATIONCHANGE**](event-constants.md)
  WinEvent. When the selection is set programmatically through rich edit
  messages, the caret object does not send any events to indicate its
  new position.

  All applications that use Riched20.dll exhibit this problem.
  Applications using earlier versions of the rich edit control correctly
  send events based on the selection.

- The **State** value for password edit controls always includes the bit
  flag [**STATE_SYSTEM_PROTECTED**](object-state-constants.md).

## Related topics

[IAccessible
Interface](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)

------------------------------------------------------------------------

