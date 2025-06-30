# Appendix D: Notes for Visual Basic Developers

- 2019-08-23

Feedback

## In this article

This section provides information about Microsoft Active Accessibility
for Microsoft Visual Basic developers.

Applications written in Visual Basic are Microsoft Active Accessibility
clients. They do not provide information about their custom user
interface elements because they do not implement
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
or any other Component Object Model (COM) interface.

This documentation uses the C/C++ names for the
[**IAccessible**](https://learn.microsoft.com/en-us/windows/desktop/api/oleacc/nn-oleacc-iaccessible)
properties; however, the Visual Basic names are similar. For example,
the
[**IAccessible::get_accName**](https://learn.microsoft.com/en-us/windows/desktop/api/Oleacc/nf-oleacc-iaccessible-get_accname)
property would be called **accName** in a Visual Basic application.

## In this section

- [Visual Basic Method Notes:
  accName](visual-basic-method-notes--accname.md)
- [Visual Basic Method Notes:
  accValue](visual-basic-method-notes--accvalue.md)
- [Visual Basic Sample Programs](visual-basic-sample-programs.md)

 

 

------------------------------------------------------------------------

