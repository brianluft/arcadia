# How to Expose a Server-Side UI Automation Provider

- 2019-08-23

Feedback

## In this article

This topic contains example code that shows how to expose a server-side
Microsoft UI Automation provider for a custom control.

Microsoft UI Automation sends the [**WM_GETOBJECT**](wm-getobject.md)
message to a provider application to retrieve information about an
accessible object supported by the provider. UI Automation sends
**WM_GETOBJECT** when a client calls
[**IUIAutomation::ElementFromHandle**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfromhandle),
[**ElementFromPoint**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-elementfrompoint),
and
[**GetFocusedElement**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationClient/nf-uiautomationclient-iuiautomation-getfocusedelement),
and when handling events for which the client has registered.

When a provider receives a [**WM_GETOBJECT**](wm-getobject.md)
message, it should check whether the *lParam* parameter is equal to
**UiaRootObjectId**. If it is, the provider should return the
[**IRawElementProviderSimple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementprovidersimple)
interface of the object. The provider returns the interface by calling
the
[**UiaReturnRawElementProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCoreApi/nf-uiautomationcoreapi-uiareturnrawelementprovider)
function.

The following example demonstrates shows how to respond to
[**WM_GETOBJECT**](wm-getobject.md).

``` lang-C++
    // Expose the custom button's server-side provider to UI Automation.
    case WM_GETOBJECT:
        {
            // If lParam matches UiaRootObjectId, return IRawElementProviderSimple.
            if (static_cast<long>(lParam) == static_cast<long>(UiaRootObjectId))
            {
                // Retrieve the pointer to the custom button object from the
                // window data.
                CustomButton* pControl = reinterpret_cast<CustomButton*>(
                    GetWindowLongPtr(hwnd, GWLP_USERDATA));

                // Call an application-defined method to get the
                // IRawElementProviderSimple pointer.
                IRawElementProviderSimple* pRootProvider = 
                    pControl->GetUIAutomationProvider(hwnd);

                // Return the IRawElementProviderSimple pointer to UI Automation.
                return UiaReturnRawElementProvider(hwnd, wParam, lParam, 
                    pRootProvider);
            }
            return 0;
        }
```

## Related topics

**Conceptual**

[Implementing a Server-Side UI Automation
Provider](uiauto-serversideprovider.md)

[The WM_GETOBJECT Message](the-wm-getobject-message.md)

[How-To Topics for UI Automation
Providers](uiauto-howto-topics-for-uiautomation-providers.md)

 

 

------------------------------------------------------------------------

