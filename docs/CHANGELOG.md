# Changelog

## Version 1.16.0
- New components:
	- [WATimeline](/docs/WATimeline.md)
	- [WAAmbiance](/docs/WAAmbiance.md)
- Drastic improvement to the base component class in the library that allows for JS methods to be called in `OnAfterRenderAsync` - previously the timing of this event meant that sometimes it would fail if the component `OnAfterRenderAsync` hasn't run first.
- Added new initialisation options and `<WebAwesomeAssets>` tag to streamline version updates, and config FontAwesome defaults from `Program.cs`. See [Readme](/) for details.
- Added slots to [WACombobox](/docs/WACombobox.md) for custom messsages: `Empty`, `NoResults`, `Loading`, and `Error`.
- Added `WithoutFragment` parameter to [WAInclude](/docs/WAInclude.md) to include the whole fetched file and ignore the hash in src.
- Fix for Input components when no `ValueExpression` is provided, to avoid exceptions when used in forms without validation.
- Fix for occassional initialisation delay with [WADataGrid](/docs/WADataGrid.md)
- 
## Version 1.15.2
- Fixed missing " on [WADateInput](/docs/WADateInput.md) causing validation issues.. Was intended as 1.14.1 - but some reason never got merged... 🤔

## Version 1.15.1
- Fixed broken duration on [WANumberTicker](/docs/WANumberTicker.md)

## Version 1.15.0
- Upgraded to [Web Awesome 3.15.0](https://webawesome.com/docs/resources/changelog#wa_3150) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- Fix missing Focused and Blurred event callbacks on [WADateInput](/docs/WADateInput.md)
- Deprecated [WAInputDateTime](/docs/WAInputDateTime.md) component - use [WADateInput](/docs/WADateInput.md) instead.
- New components:
	- [WARichTextEditor](/docs/WARichTextEditor.md)
	- [WALightbox](/docs/WALightbox.md)
	- [WACodeHighlighter](/docs/WACodeHighlighter.md)
	- [WACounter](/docs/WACounter.md)
	- [WANumberTicker](/docs/WANumberTicker.md)

## Version 1.14.0
- Upgraded to [Web Awesome 3.14.0](https://webawesome.com/docs/resources/changelog#wa_3140) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- New component [WAStepper](/docs/WAStepper.md) and associated [WAStep](/docs/WAStep.md) to allow users to navigate through a sequence of steps in a process.
- Added label to [WADivider](/docs/WADivider.md) including spacing, offset, and plaement attributes.
- Added `TagCreating` event to [WATagInput](/docs/WATagInput.md)
- Added `AllowPolicy` and Label to [WAZoomableFrame](/docs/WAZoomableFrame.md)
- Added `ServerSideData` property to [WACombobox](/docs/WACombobox.md) to allow for server-side data handling with sorting, filtering, and pagination, along with a new `DataRequest` event to handle data requests from the combobox.
- Clean up docs - alphabetised properties.
- Changed to more consistent naming of event callbacks across components:
    - Deprecated `OnClick` event on [WABreadcrumbItem](/docs/WABreadcrumbItem.md) - use `Clicked` instead.
    - Deprecated `OnDataRequest` event on [WADataGrid](/docs/WADataGrid.md) - use `DataRequested` instead.
    - Deprecated `OnLeaving` and `OnIntersecting` events on [WAIntersectionObserver](/docs/WAIntersectionObserver.md) - use `Leaving` and `Intersecting` instead.
    - Deprecated `OnResize` in [WAPage](/docs/WAPage.md) - use `Resized` instead.
- VideoChangedCallbackArgs in [WAVideoPlaylist](/docs/WAVideoPlaylist.md) now extends `EventArgs`.

## Version 1.13.0
- Upgraded to [Web Awesome 3.13.0](https://webawesome.com/docs/resources/changelog#wa_3130) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- Updated to .NET 10.0 - Make sure you have updated your project to target .NET 10.0.
- New component [WATagInput](/docs/WATagInput.md) to allow users to  collect a list of short values, such as keywords, email addresses, or labels, as removable tags.
- Added Blur and Focus event callbacks to input fields.

## Version 1.12.1.2
- Reverted breaking change: [WADataGrid](/docs/WADataGrid.md) will request data after initialising due to possible timing conflicts in lifecycle events.

## Version 1.12.1.1
- Fixed timing of WADataGrid JS module loading to ensure it is ready if calling any functions from AfterRender.

## Version 1.12.1
- Minor breaking change: [WADataGrid](/docs/WADataGrid.md) will no longer request data on first load. Instead call WADataGrid.ReloadAsync() when ready (e.g. OnAfterRenderAsync).
- Fix - Text filters were broken on [WADataGrid](/docs/WADataGrid.md).

## Version 1.12.0
- Upgraded to [Web Awesome 3.12.0](https://webawesome.com/docs/resources/changelog#wa_3120) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- [WADataGrid](/docs/WADataGrid.md) added new methods:
    * `CopySelectedRowsAsync` to enable interactive row copy to clipboard.
	* `ExpandAllRowsAsync` to expand all rows with details panels.
	* `ExpandRowAsync` to expand a specific row.
	* `ExportDataAsCsvAsync` for browser download of data as a CSV file.
- [WADataGrid](/docs/WADataGrid.md) - new `filterOptions` property to set possible filter values for set / includes-all / includes-any filter types in server data mode.

## Version 1.11.1
- [WADataGrid](/docs/WADataGrid.md) updates:
    * Fix - Search and filter attributes weren't passing through to DataGridDataRequestArgs
    * Fix - Prevent default JSON case conversion for field and Id names
    * Added - FilterType on columns
    * Added - Row details template.

## Version 1.11.0
- Upgraded to [Web Awesome 3.11.0](https://webawesome.com/docs/resources/changelog#wa_3110) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- Updated [WAInclude](/docs/WAInclude.md) docs to reference including part of a file via `#id` in the URL.
- New component [WAOTPInput](/docs/WAOTPInput.md) to collect one-time passcodes, PINs, and other fixed-length codes, one character per segment.
- New component [WAPagination](/docs/WAPagination.md) to provide a simple way to navigate through paginated data.
- Initial relase of new pro component [WADatagrid](/docs/WADatagrid.md) display tabular data with sorting, selection, filtering, pinning. More features to come.
- [WAToast](/docs/WAToast.md) is now a core component.
- New methods AddSlideAsync and RemoveSlideAsync to dynamically add and remove carousel items to [WACarousel](/docs/WACarousel.md)

## Version 1.10.0
- Upgraded to [Web Awesome 3.10.0](https://webawesome.com/docs/resources/changelog#wa_3100) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- New component [WARandomContent](/docs/WARandomContent.md) - Displays a random piece of content from a list of items, useful for showing random quotes, tips, or other content.
- Added new properties to [WAIcon](/docs/WAIcon.md) and [IconClass](/docs/IconClass.md): 
	* Additional animation styles - Flip360, Float, Jello, SpinSnap, SpinSnap4, SpinSnap8, Swing, Wag
	* New canvas property - Sets the icon canvas — the box the icon is centered within. 
- Deprecated `AutoWidth` property on [WAIcon](/docs/WAIcon.md) and [IconClass](/docs/IconClass.md) - use the new `Canvas` property instead.

## Version 1.9.0
- Upgraded to [Web Awesome 3.9.0](https://webawesome.com/docs/resources/changelog#wa_390) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- New component [WACheckboxGroup](/docs/WACheckboxGroup.md)
- [WATree](/docs/WATree.md) now allows `LeafMultiple` selection type.
- Change to [WARadioGroup](/docs/WARadioGroup.md) size is no longer set by default and can be null. 

## Version 1.8.0
- Upgraded to [Web Awesome 3.8.0](https://webawesome.com/docs/resources/changelog#wa_380) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- Added new properties to [WAQRCode](/docs/WAQRCode.md): `ImageUrl` and `ImageCoverage` to allow for an image to be placed in the center of the QR code with adjustable coverage.
- Added new property to [WAFileInput](/docs/WAFileInput.md): `Capture` to allow for capture of media directly from supported devices.
- New component [WAAccordion](/docs/WAAccordion.md) with child component [WAAccordionItem](/docs/WAAccordionItem.md) to provide an expandable/collapsible container for content.
- New component [WADateInput](/docs/WADateInput.md)
- New component [WADatePicker](/docs/WADatePicker.md)
- New component [WATimePicker](/docs/WATimePicker.md)
- New component [WAKnownDate](/docs/WAKnownDate.md)

## Version 1.7.1.1 
- Reverted changes to ConfirmDialog parameters - It wasn't working 100% in production so will rework and re-release in a future update.

## Version 1.7.1
- Fix for WAConfirmDialog: Parameter case was incorrectly lower.
- Breaking: Docs not noted breaking change for ConfirmDialog - use ConfirmDialogService instead of IConfirmDialog.

## Version 1.7.0
- Upgraded to [Web Awesome 3.7.0](https://webawesome.com/docs/resources/changelog#wa_370) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams), and update the versions in your `App.razor` file.
- Added new components:
	* (Pro) [WAVideo](/docs/WAVideo.md): A video component that provides an easy way to embed and control video playback in Blazor applications, with support for various video formats and customizable controls.
	* (Pro) [WAVideoPlaylist](/docs/WAVideoPlaylist.md): A video playlist component that allows users to create and manage a list of videos for sequential playback, with support for custom styling and event handling.
- Support for custom buttons in [WACopyButton](/docs/WACopyButton.md) to allow for more flexible UI design.
- Support for tooltip mode in [WACopyButton](/docs/WACopyButton.md) to control when feedback is shown in the tooltip on hover and click.
- More memory leak fixes and optimizations for JS interop calls across multiple components, improving overall performance and stability of the library.

## Version 1.6.0
- Upgraded to [Web Awesome 3.6.0](https://webawesome.com/docs/resources/changelog#wa_360) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams).
- Breaking change: default size for all components that support sizing is now `medium` instead of `inherit` to align to Web Awesome behaviour.
- Added Extra Small (`xs`) and Extra Large (`xl`) sizing to all components that support sizing.
- Added properties to [WADialog](/docs/WADialog.md) and [WADrawer](/docs/WADrawer.md):
	* `BackdropFilter` to allow for backdrop filter effects (e.g. blur) to be applied to the dialog or drawer backdrop
	* `HideDuration` to specify the duration of the hide animation in milliseconds
	* `ShowDuration` to specify the duration of the show animation in milliseconds
	* `Spacing` to specify the The amount of space around and between the component's content.
	* `PreferredSize` (WADrawer) to specify the preferred size of the drawer (e.g. 300px or 50%) when it is open. This will be applied to the drawer's width or height depending on its placement.
- Added event handlers for WAAnimatedImage:
	* `ImageLoaded` event callback that is triggered when the animated image has finished loading.
	* `LoadError` event callback that is triggered if there is an error loading the animated image.
- Added properties for WAAnimation:
	* `PlaybackRate` to control the speed of the animation playback.
	* `IterationStart` to set the offset at which to start the animation, usually between 0 (start) and 1 (end).
- Added Start and End icons to WABadge
- Possible memory leak fixes

## Version 1.5.1
- Updated JS interop to support safe invocation of .NET methods from JavaScript, preventing errors when the .NET object reference has been disposed. This enhancement improves the stability of components that rely on JSInterop calls, such as [WAFileInput](/docs/WAFileInput.md), ensuring that interactions with JavaScript do not cause unexpected exceptions in Blazor applications.
- Fix for autocomplete popup background color not set.

## Version 1.5.0
- Breaking change: [WAFileInput](/docs/WAFileInput.md) - Change to retrieving the file stream. Refer to the updated documentation for details.
- Upgraded to [Web Awesome 3.5.0](https://webawesome.com/docs/resources/changelog#wa_350) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams).
- Removed Pro from [WAPage](/docs/WAPage.md) and [WALayoutContent](/docs/WALayoutContent.md) as they are now available to all users.
- Added new component: [WAMarkdown](/docs/WAMarkdown.md) - The markdown component turns raw markdown into rendered HTML using the Marked library.
- Addded new parameter to [WAColorPicker](/docs/WAColorPicker.md): `Placement` to define the preferred placement of the color picker's popup.
- Added default slot to [WAColorPicker](/docs/WAColorPicker.md) to allow for custom trigger content.
- Added new parameters to [WATextArea](/docs/WATextArea.md):
   * `ShowCount` to display a character count below the textarea.
   * `MaxLength` to specify the maximum number of characters allowed in the textarea.
   * `MinLength` to specify the minimum number of characters required in the textarea.
- Refactored JS interop calls in the background



## Version 1.4.0
- Upgraded to [Web Awesome 3.4.0](https://webawesome.com/docs/resources/changelog#wa_340) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams).
- [WAColorPicker](/docs/WAColorPicker.md): Added new method `SetSwatchesAsync` to set color swatches with accessible labels to display as presets.
- [WACombobox](/docs/WACombobox.md) and [WAInput](/docs/WAInput.md):
	* New parameter `AutoCapitalize` to control whether and how text input is automatically capitalized as it is entered/edited by the user.
	* New parameter `AutoCorrect` to indicate whether the browser's autocorrect feature is on or off. 
	* New parameter `EnterKeyHint` used to customize the label or icon of the Enter key on virtual keyboards.
	* New parameter `InputMode` to tell the browser what type of data will be entered by the user, allowing it to display the appropriate virtual keyboard on supportive devices.
	* New parameter `Spellcheck` to enable spell checking on the comboxbox.
- [WACombobox](/docs/WACombobox.md)
    * New parameter `AllowCreate` and Event Callback `OptionCreating` to allow the user to create a new option if it doesn't exit.
	* BREAKING - `Autocomplete` parameter has been removed by Web Awesome due to conflicts with native HTML parameter.
- [WAZoomableFrame](/docs/WAZoomableFrame.md) 
	* New parameter `SyncThemes` enables automatic theme syncing (light/dark mode and theme selector classes) from the host document to the iframe.

## Version 1.3.0.2
- Fix: DatSelect - Error when OptionKey is invalid.

## Version 1.3.0.1
- Fix: WAToast would not display if the calling function is not on the dispatcher thread.

## Version 1.3.0 - 2026-03-08
- Upgraded to [Web Awesome 3.3.1](https://webawesome.com/docs/resources/changelog#wa_331) - Make sure you have updated your project version on [Web Awesome Teams](https://webawesome.com/teams).
- Added new components:
	* (Pro) [WABarChart](/docs/WABarChart.md): Bar charts compare quantities across categories using rectangular bars.
	* (Pro) [WABubbleChart](/docs/WABubbleChart.md): Bubble charts add a third dimension to scatter plots by varying the size of each data point. 
	* (Pro) [WADoughnutChart](/docs/WADoughnutChart.md): Doughnut charts show proportional data as slices of a ring with a hollow center.
	* (Pro) [WALineChart](/docs/WALineChart.md): Line charts show trends over time by connecting data points with line segments.
	* (Pro) [WAPieChart](/docs/WAPieChart.md): Pie charts show the proportional composition of a whole as slices of a circle. 
	* (Pro) [WAPolarAreaChart](/docs/WAPolarAreaChart.md): Polar area charts compare values using segments that radiate from a center point with varying radius.
	* (Pro) [WARadarChart](/docs/WARadarChart.md): Radar charts compare multiple variables at once by plotting data on a radial grid.
	* (Pro) [WAScaatterChart](/docs/WAScatterChart.md): Scatter charts reveal relationships between two variables by plotting data points on a grid. 
	* (Pro) [WAToast](/docs/WAToast.md): Toasts display brief, non-blocking notifications that appear temporarily above the page content.


## Version 1.2.1
- Added new parameter 'Tooltip' to [WAIcon](/docs/WAIcon.md) to allow for easy addition of tooltips to icons.

## Version 1.2.0 - 2026-02-07
- Upgraded to [Web Awesome 3.2.1](https://webawesome.com/docs/resources/changelog#wa_321)
- Added new components:
  * (Pro) [WASparkline](/docs/WASparkline.md): Sparklines display inline data trends as compact, visual charts.
  * (Pro) [WAFileInput](/docs/WAFileInput.md): A file input component that allows users to select files for upload, with support for multiple file selection and drag-and-drop.
  * [WANumberInput](/docs/WANumberInput.md): An input component specifically for numeric values, with support for min/max values, step increments, and formatting options. This is a separate implementation to the [WAInputNumber](/docs/WAInputNumber.md) component.
- [Icon](/docs/IconClass.md):
  * New parameter `Rotate` to specify the rotation of the icon in degrees.
  * New parameter `Flip` to specify the flip orientation of the icon (horizontal, vertical, both).
  * New parameter `Animation` to specify a built-in animation for the icon (e.g. beat, fade). 
- Fix for [WATag](/docs/WATag.md): default fallback appearance was missing a hyphen.
- Added parameters to input components [WAInput](/docs/WAInput.md), [WAInputDateTime](/docs/WAInputDateTime.md), [WAInputNumber](/docs/WAInputNumber.md):
  * `Autofocus` to automatically focus the input when it is rendered.
  * `Autocomplete` to specify what permission the browser has to provide assistance in filling out form field values.

## Version 1.1.2 - 2026-01-29
- [AutoCompleteInput](/docs/Extended/AutoCompleteInput.md):
  * New method - SetValue to programmatically set the input value.

## Version 1.1.1 - 2026-01-27
- [WASelect](/docs/WASelect.md):
- [WAComboxbox](/docs/WACombobox.md):
  * Enabled multi-select mode to allow users to select multiple options from the dropdown.
	
- [AutoCompleteInput](/docs/Extended/AutoCompleteInput.md):
  * New parameter `DebounceDelay` to control the delay before the search function is called after user input.

## Version 1.1.0 - 2025-12-19
- [WAComboxbox](/docs/WACombobox.md):
  * New component, Combobox allows users to select from a list of options or enter custom values.

## Version 1.0.6 - 2025-12-03
- Behind-the-scenes enhancements for [WADialog](/docs/WADialog.md)

## Version 1.0.5 - 2025-11-18
- [ConfirmDialog](/docs/Extended/ConfirmDialog.md):
  * New component, ConfirmDialog extends WADialog to provide a simple yes/no prompt to users with feedback to the application.
- WADialog:
  * Small change behind the scenes to accomodate ConfirmDialog.

## Version 1.0.4.1 - 2025-11-12
- WAInputNumber:
  * Step property was not passing through to the resulting input box
  * Changed step property to `decimal` to allow greater precision definition

## Version 1.0.4 - 2025-11-10

- WAAnimation: 
  * Added event callbacks for AnimationCancelled, AnimationFinished and AnimationStarted.
  * Added methods: CancelAnimation and FinishAnimation
- WAAvatar: Added size property
- WACard: Added spacing property
- WACarousel:
  * Added event callback for SlideChanged
  * Added methods: GoToSlide, NextSlide, PreviousSlide
- WADetails - Added methods for Show and Hide
- WADrawer - Code clean up
- WADropdown - Event callback for ItemSelected
- WARadioOption - Added properties:
  * CheckedIconColor
  * CheckedIconScale
- WARadioGroup - Added null check for ValueExpression
- WARating - Added properties:
  * SymbolColor
  * SymbolColorActive
  * SymbolSpacing
- WAScroller - Added properties:
  * ShadowColor
  * ShadowSize
- WASlider:
  * Added event callback for PositionChanged
  * Changed PositionPercent to double (was int)
- WASwitch - Added properties:
  * SwitchWidth
  * SwitchHeight
  * ThumbSize
- WATabGroup - Added properties:
  * IndicatorColor
  * TrackColor
  * TrackWidth
- WATabPanel:
  * Added property: PanelPadding
  * Provided separate style and class properties for the panel vs tab.
- WATag
  * Provided separate TagRemoving event to allow for intercept of removal.
  * Provided Remove method to remove the tag programatically.
- WAZoomableFrame
  * Provided methods for ZoomIn and ZoomOut
  * Provided event callbacks for Loaded and LoadError
