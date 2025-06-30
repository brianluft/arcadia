# RangeValue Control Pattern

- 2019-08-23

Feedback

## In this article

Describes guidelines and conventions for implementing
[**IRangeValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irangevalueprovider),
including information about properties and methods. The **RangeValue**
control pattern is used to support controls that can be set to a value
within a range.

For examples of controls that implement this control pattern, see
[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md).

This topic contains the following sections.

- [Implementation Guidelines and
  Conventions](#implementation-guidelines-and-conventions)
- [Required Members for
  **IRangeValueProvider**](#required-members-for-irangevalueprovider)
- [Related topics](#related-topics)

## Implementation Guidelines and Conventions

When implementing the **RangeValue** control pattern, note the following
guidelines and conventions:

- Controls allow recalibration of their supported properties based upon
  locale or user preference. An example of this is a thermometer control
  that can be set to display the temperature in Fahrenheit or Celsius.
- Controls that have ambiguous range values, such as progress bars or
  sliders, should have those values normalized.

## Required Members for **IRangeValueProvider**

The following properties and methods are required for implementing the
[**IRangeValueProvider**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nn-uiautomationcore-irangevalueprovider)
interface.

| Required members | Member type | Notes |
|----|----|----|
| [**IsReadOnly**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_isreadonly) | Property | None |
| [**Value**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_value) | Property | None |
| [**LargeChange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_largechange) | Property | None |
| [**SmallChange**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_smallchange) | Property | None |
| [**Maximum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_maximum) | Property | None |
| [**Minimum**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-get_minimum) | Property | None |
| [**SetValue**](https://learn.microsoft.com/en-us/windows/desktop/api/UIAutomationCore/nf-uiautomationcore-irangevalueprovider-setvalue) | Method | None |

 

This control pattern has no associated events.

## Related topics

[Control Types and Their Supported Control
Patterns](uiauto-controlpatternmapping.md)

[UI Automation Control Patterns
Overview](uiauto-controlpatternsoverview.md)

[UI Automation Tree Overview](uiauto-treeoverview.md)

 

 

------------------------------------------------------------------------

