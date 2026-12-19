I'm a hobbyist developer. This is an open source project to provide Blazor components for the Web Awesome UI framework. Feedback and contributions are welcome!
# WebAwesomeBlazor

Currently supports Web Awesome 3.16.0. 

# Changelog
[Version 1.16.0](/docs/CHANGELOG.md)

# Installation
Get the latest package from [NuGet](https://www.nuget.org/packages/WebAwesomeBlazor/)
```
dotnet add package WebAwesomeBlazor
```

# Usage

## 1. Add Web Awesome assets
### Free components (CDN)
The simplest way to ensure your code always references the latest compatible Web Awesome version is to add the `WebAwesomeAssets` component to your `App.razor` file in the `<head>` section:
```HTML
<html>
<head>
<WebAwesomeAssets />
...
</head>
```

### Web Awesome Pro components
To use the Web Awesome Pro components, you'll need to register a [Web Awesome](https://webawesome.com/) project. If using the default Web Awesome kit, you can add the `WebAwesomeAssets` component to your `App.razor` file in the `<head>` section as above, and set the WebAwesomeKitCode in your `Program.cs` file below.

If using a custom Web Awesome kit, copy the project code from the CDN tab in your project settings page into the `<head>` tag on `App.razor` or `wwwroot/index.html` file instead of the free component code above.
Don't forget to also follow the instructions to add any relevant CSS classes to your `<html>` tag mentioned on the CDN page. You'll need to make sure the Web Awesome version is updated on every release.

### Self-hosted components
Load the assets manually following the install instructions at [https://webawesome.com/docs#setup](https://webawesome.com/docs#setup).


## 2. Add Web Awesome Blazor components
Initialize the Web Awesome Blazor services in your `Program.cs` file adding in your kit code:
```CSharp
builder.Services.AddWebAwesome();
```

If using the `<WebAwesomeAssets />` component, you can configure additional options:
```CSharp
builder.Services.AddWebAwesome(options => 
	{
		options.WebAwesomeVersion = "3.15.0"; // Override the WebAwesome version.
		options.WebAwesomeKitCode = ""; // Set your Web Awesome kit code. Not needed for free Web Awesome kits.
        options.FontAwesomeProKitCode = ""; // Set your Font Awesome Pro kit code. Not needed for free Font Awesome kits.
        options.FontAwesomeVariant = ""; // Change the default Font Awesome icon variant.
		options.FontAwesomeFamily = ""; // Change the default Font Awesome icon family.
	});

```

Add the following to your `_Imports.razor` file:
```HTML+Razor
@using WebAwesomeBlazor
@using WebAwesomeBlazor.Components
@using WebAwesomeBlazor.Extended
```


You can then use the components in your Blazor pages, for example:
```HTML+Razor
<WAButton OnClick="ButtonClicked" Appearance="ButtonAppearance.Outlined" Variant="ButtonVariant.Brand">Change value</WAButton>
```



# Using Icons
Throughout the library, many components use icons.
Refer to [IconClass](/docs/IconClass.md) for usage.


# Web Awesome components
- [WAAccordion](/docs/WAAccordion.md)
  - [WAAccordionItem](/docs/WAAccordionItem.md)
- [WAAmbiance](/docs/WAAmbiance.md)
- [WAAnimatedImage](/docs/WAAnimatedImage.md)
- [WAAnimation](/docs/WAAnimation.md)
- [WAAvatar](/docs/WAAvatar.md)
- [WABadge](/docs/WABadge.md)
- [WABreadcrumb](/docs/WABreadcrumb.md)
  - [WABreadcrumbItem](/docs/WABreadcrumbItem.md)
- [WAButton](/docs/WAButton.md)
- [WAButtonGroup](/docs/WAButtonGroup.md)
- [WACallout](/docs/WACallout.md)
- [WACard](/docs/WACard.md)
- [WACarousel](/docs/WACarousel.md)
- [WACheckbox](/docs/WACheckbox.md)
- [WACheckboxGroup](/docs/WACheckboxGroup.md)
- [WACodeHighlighter](/docs/WACodeHighlighter.md)
- [WAColorPicker](/docs/WAColorPicker.md)
- (Pro) [WACombobox](/docs/WACombobox.md)
  - [WAComboboxOption](/docs/WAComboboxOption.md)
- [WAComparison](/docs/WAComparison.md)
- [WACopyButton](/docs/WACopyButton.md)
- [WACounter](/docs/WACounter.md)
- (Pro) [WADataGrid](/docs/WADataGrid.md)
- (Pro) [WADateInput](/docs/WADateInput.md)
- (Pro) [WADatePicker](/docs/WADatePicker.md)
- [WADetails](/docs/WADetails.md)
- [WADialog](/docs/WADialog.md)
- [WADivider](/docs/WADivider.md)
- [WADrawer](/docs/WADrawer.md)
- [WADropdown](/docs/WADropdown.md)
  - [WADropdownItem](/docs/WADropdownItem.md)
- (Pro) [WAFileInput](/docs/WAFileInput.md)
- [WAFormatBytes](/docs/WAFormatBytes.md)
- [WAIcon](/docs/WAIcon.md)
- [WAInclude](/docs/WAInclude.md)
- [WAInput](/docs/WAInput.md)
- (Deprecated) [WAInputDateTime](/docs/WAInputDateTime.md)
- [WAInputNumber](/docs/WAInputNumber.md)
- [WAIntersectionObserver](/docs/WAIntersectionObserver.md)
- [WAKnownDate](/docs/WAKnownDate.md)
- [WALightbox](/docs/WALightbox.md)
- [WAMarkdown](/docs/WAMarkdown.md)
- [WANumberInput](/docs/WANumberInput.md)
- [WANumberTicker](/docs/WANumberTicker.md)
- [WAOTPInput](/docs/WAOTPInput.md)
- [WAPage](/docs/WAPage.md)
  - [WALayoutContent](/docs/WALayoutContent.md)
- [WAPagination](/docs/WAPagination.md)
- [WAPopover](/docs/WAPopover.md)
- [WAProgressBar](/docs/WAProgressBar.md)
- [WAProgressRing](/docs/WAProgressRing.md)
- [WAQRCode](/docs/WAQRCode.md)
- [WARadioGroup](/docs/WARadioGroup.md)
  - [WARadioOption](/docs/WARadioOption.md)
- [WARandomContent](/docs/WARandomContent.md)
- [WARating](/docs/WARating.md)
- [WARelativeTime](/docs/WARelativeTime.md)
- [WAResizeObserver](/docs/WAResizeObserver.md)
- (Pro) [WARichTextEditor](/docs/WARichTextEditor.md)
- [WAScroller](/docs/WAScroller.md)
- [WASelect](/docs/WASelect.md)
  - [WASelectOption](/docs/WASelectOption.md)
- [WASkeleton](/docs/WASkeleton.md)
- [WASlider](/docs/WASlider.md)
- [WASpinner](/docs/WASpinner.md)
- [WASplitPanel](/docs/WASplitPanel.md)
- [WAStepper](/docs/WAStepper.md)
  - [WAStep](/docs/WAStep.md)
- [WASwitch](/docs/WASwitch.md)
- [WATabGroup](/docs/WATabGroup.md)
  - [WATabPanel](/docs/WATabPanel.md)
- [WATag](/docs/WATag.md)
- [WATagInput](/docs/WATagInput.md)
- [WATextArea](/docs/WATextArea.md)
- [WATimeInput](/docs/WATimeInput.md)
- [WATimeline](/docs/WATimeline.md)
   - [WATimelineItem](/docs/WATimelineItem.md)
- [WAToast](/docs/WAToast.md)
- [WATooltip](/docs/WATooltip.md)
- [WATree](/docs/WATree.md)
  - [WATreeItem](/docs/WATreeItem.md)
- (Pro) [WAVideo](/docs/WAVideo.md)
  - [WAVideoPlaylist](/docs/WAVideoPlaylist.md)
- [WAZoomableFrame](/docs/WAZoomableFrame.md)

## Data visualisation
- (Pro) [WABarChart](/docs/WABarChart.md)
- (Pro) [WABubbleChart](/docs/WABubbleChart.md)
- (Pro) [WADoughnutChart](/docs/WADoughnutChart.md)
- (Pro) [WALineChart](/docs/WALineChart.md)
- (Pro) [WAPieChart](/docs/WAPieChart.md)
- (Pro) [WAPolarAreaChart](/docs/WAPolarAreaChart.md)
- (Pro) [WARadarChart](/docs/WARadarChart.md)
- (Pro) [WAScatterChart](/docs/WAScatterChart.md)
- (Pro) [WASparkline](/docs/WASparkline.md)

Some Web Awesome components have not been included as there are suitable .NET functions available:
- [FormatNumber](https://webawesome.com/docs/components/format-number/)
- [FormatDate](https://webawesome.com/docs/components/format-date/) 
- [MutationObserver](https://webawesome.com/docs/components/mutation-observer/)

# Extended components 
Additional components built on top of the Web Awesome library for additional functionality:
- [DataSelect](/docs/Extended/DataSelect.md)
- [AutoCompleteInput](/docs/Extended/AutoComplete.md)
- [DarkModeToggle](/docs/Extended/DarkModeToggle.md)
- [ConfirmDialog](/docs/Extended/ConfirmDialog.md)

# Credits
This project contains inspiration of elements from:
* Vikram - [Blazor Bootstrap Component Library](https://github.com/vikramlearning/blazorbootstrap)
