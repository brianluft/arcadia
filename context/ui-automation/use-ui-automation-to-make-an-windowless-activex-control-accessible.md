# How to Use UI Automation to Make a Windowless ActiveX Control Accessible

- 2020-08-19

Feedback

## In this article

Describes how to use the Microsoft UI Automation API to ensure that your
windowless Microsoft ActiveX control is accessible to assistive
technology (AT) client applications.

## What you need to know

### Technologies

- [ActiveX
  Controls](https://learn.microsoft.com/en-us/windows/desktop/com/activex-controls)
- [UI Automation](entry-uiauto-win32.md)

### Prerequisites

- C/C++
- Microsoft Win32 and Component Object Model (COM) programming
- Windowless ActiveX Controls
- UI Automation providers

## Instructions

### Step 1: Implement the UI Automation provider interfaces.

To make your application accessible, you must implement the UI
Automation provider interfaces for your windowless ActiveX control,
including
[**IRawElementProviderSimple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementprovidersimple),
[**IRawElementProviderFragment**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementproviderfragment),
[**IRawElementProviderFragmentRoot**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementproviderfragmentroot),
and
[**IRawElementProviderAdviseEvents**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementprovideradviseevents).
You should implement these interfaces just as you would for a
window-based control, except as described in the following steps. For
more information about implementing UIA provider interfaces, see [UI
Automation Provider Programmer's Guide](uiauto-providerportal.md).

### Step 2: Implement the IServiceProvider interface.

When a client needs accessibility information about your windowless
control, the control container calls your control's
**IServiceProvider::QueryService** method to retrieve the
[**IRawElementProviderSimple**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irawelementprovidersimple)
interface pointer for your control.

The following example shows how to implement the **QueryService**
method.

``` lang-C++
STDMETHODIMP CMyAccessibleUIAControl::QueryService(REFGUID guidService,
        REFIID riid, void **ppvObject)
{  
    if (ppvObject == NULL)
    {
        return E_INVALIDARG;
    }

    *ppvObject = NULL;  
    HRESULT hr = E_FAIL; 
 
    if (guidService == __uuidof(IRawElementProviderSimple))
    {  
        hr = QueryInterface(riid, ppvObject);  
    }  
    return hr;  
}
```

### Step 3: Implement the IRawElementProviderFragment::Navigate method.

When your windowless control’s
[**IRawElementProviderFragment::Navigate**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementproviderfragment-navigate)
method is called to navigate to the parent or a sibling of the
windowless control's root provider, your **Navigate** method should
delegate to the
[**IRawElementProviderWindowlessSite::GetAdjacentFragment**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-irawelementproviderwindowlesssite-getadjacentfragment)
method of the control container.

The following example shows how to implement the
[**Navigate**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementproviderfragment-navigate)
method.

``` lang-C++
STDMETHODIMP CMyAccessibleUIAControl::Navigate(NavigateDirection direction,
     IRawElementProviderFragment **ppRetVal) 
{   
    if (ppRetVal == NULL)
    {
        return E_INVALIDARG;
    }

    *ppRetVal = NULL;  
    HRESULT hr = E_FAIL;
    IRawElementProviderWindowlessSite *pWindowlessSite = NULL;  
    
    if (direction == NavigateDirection_Parent)  
    {  
        // Query the control container's windowless site 
        // for the parent.
         if (SUCCEEDED(m_pClientSite->QueryInterface(
                IID_PPV_ARGS(&pWindowlessSite))))  
        {  
            hr =  pWindowlessSite->GetAdjacentFragment(direction, ppRetVal);  
        }  
    }  

    else if (direction == NavigateDirection_FirstChild)  
    {  
        // GetFragmentForChild is an application-defined function that 
        // retrieves the first or last child fragment.
        hr =  GetFragmentForChild(FIRST, ppRetVal);  
    }  

    else if (direction == NavigateDirection_LastChild)  
    {  
        hr = GetFragmentForChild(LAST, ppRetVal);  
    }  

    SafeRelease(&pWindowlessSite);
    return S_OK;   
}
```

### Step 4: Implement the IRawElementProviderFragment::GetRuntimeId method.

When your windowless control receives a call to its
[**IRawElementProviderFragment::GetRuntimeId**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irawelementproviderfragment-getruntimeid)
method, the control must do the following:

1.  Retrieve a runtime ID prefix by calling the control site's
    [**IRawElementProviderWindowlessSite::GetRuntimeIdPrefix**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-irawelementproviderwindowlesssite-getruntimeidprefix)
    method.
2.  Create a unique runtime ID for the control by appending an integer
    to the runtime ID prefix.
3.  Return the runtime ID to the caller.

The following example shows how to implement the
[**GetRuntimeId**](https://learn.microsoft.com/en-us/windows/desktop/api/uiautomationcore/nf-uiautomationcore-irawelementproviderwindowlesssite-getruntimeidprefix)
method.

``` lang-C++
STDMETHODIMP CMyAccessibleUIAControl::GetRuntimeId(SAFEARRAY **ppRetVal)  
{   
    if (ppRetVal == NULL)
    {
        return E_INVALIDARG;
    }

    *ppRetVal = NULL;  
    HRESULT hr = E_FAIL;
    IRawElementProviderWindowlessSite *pWindowlessSite = NULL;  

    if (SUCCEEDED(m_pClientSite->QueryInterface(IID_PPV_ARGS(&pWindowlessSite))))  
    {  
        // Create a safe array to hold runtime ID.
        SAFEARRAY *psa = SafeArrayCreateVector(VT_I4, 1, 3);  
        if (psa == NULL)
        {
            hr = E_OUTOFMEMORY;
        }

        // Retrieve the runtime ID prefix from the control container. The prefix
        // consists of UiaAppendRuntimeId followed by the windowless site ID.
        if (SUCCEEDED(hr))
        {    
            hr = pWindowlessSite->GetRuntimeIdPrefix(&psa);  
        } 

        if (SUCCEEDED(hr))
        {
        // Append this fragment's ID to the retrieved runtime ID prefix.
            long i = 2;
            hr = SafeArrayPutElement(psa, &i, (void*)&m_Id);        
        }

        if (SUCCEEDED(hr))
        {
            *ppRetVal = psa;  
        }
    }

    SafeRelease(&pWindowlessSite);
    return hr;  
}
```

## Related topics

[Use MSAA to Make a Windowless ActiveX Control
Accessible](use-msaa-to-make-an-windowless-activex-control-accessible.md)

[Windowless ActiveX Control
Accessibility](windowless-activex-control-accessibility.md)

 

 

------------------------------------------------------------------------

