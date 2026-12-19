using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Linq.Expressions;

namespace WebAwesomeBlazor.Components
{
    public partial class WACombobox : WAInputComponentBase<WACombobox>
    {

        #region Parameters
        [Parameter]
        public string Value { get; set; } = default!;

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }
        [Parameter] public Expression<Func<string>> ValueExpression { get; set; } = default!;

        [Parameter]
        public string[] Values { get; set; } = default!;

        [Parameter]
        public EventCallback<string[]> ValuesChanged { get; set; }
        [Parameter] public Expression<Func<string[]>> ValuesExpression { get; set; } = default!;



        /// <summary>
        /// The combobox's label. 
        /// </summary>
        [Parameter]
        public string? Label { get; set; }
        /// <summary>
        /// The combobox's size.
        /// </summary>
        [Parameter]
        public ComboboxSize Size { get; set; } = ComboboxSize.Medium;

        /// <summary>
        /// The combobox's hint.
        /// </summary>
        [Parameter]
        public string? Hint { get; set; }
        /// <summary>
        /// Placeholder text to show as a hint when the combobox is empty.
        /// </summary>
        [Parameter]
        public string? Placeholder { get; set; }

        /// <summary>
        /// Adds a clear button (with-clear) when the combobox is not empty.
        /// </summary>
        [Parameter]
        public bool Clearable { get; set; } = false;

        /// <summary>
        /// The combobox's required attribute.
        /// </summary>
        [Parameter]
        public bool Required { get; set; } = false;
        /// <summary>
        /// The combobox's visual appearance.
        /// </summary>
        [Parameter]
        public ComboboxAppearance Appearance { get; set; } = ComboboxAppearance.Outlined;
        /// <summary>
        /// Disables the combobox control.
        /// </summary>
        [Parameter]
        public bool Disabled { get; set; } = false;

        /// <summary>
        /// Draws a pill-style combobox with rounded edges.
        /// </summary>
        [Parameter]
        public bool Pill { get; set; } = false;

        /// <summary>
        /// The name of the icon to draw in the start slot. Available names depend on the icon library being used.
        /// </summary>
        [Parameter]
        public string? StartIconName { get; set; }

        /// <summary>
        /// The icon to draw in the start slot.
        /// </summary>
        [Parameter]
        public Icon? StartIcon { get; set; }

        /// <summary>
        /// The name of the icon to draw in the end slot. Available names depend on the icon library being used.
        /// </summary>
        [Parameter]
        public string? EndIconName { get; set; }
        /// <summary>
        /// The icon to draw in the end slot.
        /// </summary>
        [Parameter]
        public Icon? EndIcon { get; set; }

        /// <summary>
        /// The name of the icon to draw for the clear icon. Available names depend on the icon library being used.
        /// </summary>
        [Parameter]
        public string? ClearIconName { get; set; }
        /// <summary>
        /// The icon to draw in the clear slot.
        /// </summary>
        [Parameter]
        public Icon? ClearIcon { get; set; }

        /// <summary>
        /// The name of the icon to draw in the when the control is expanded and collapsed. Rotates on open and close. Available names depend on the icon library being used.
        /// </summary>
        [Parameter]
        public string? ExpandIconName { get; set; }
        /// <summary>
        /// The icon to draw in the expand slot.
        /// </summary>
        [Parameter]
        public Icon? ExpandIcon { get; set; }

        /// <summary>
        /// The duration of the show animation.
        /// </summary>
        [Parameter]
        public string? ShowDuration { get; set; }

        /// <summary>
        /// The duration of the hide animation.
        /// </summary>
        [Parameter]
        public string? HideDuration { get; set; }

        /// <summary>
        /// The preferred placement of the combobox's menu. Note that the actual placement may vary as needed to keep the listbox inside of the viewport.
        /// </summary>
        [Parameter]
        public ComboboxPlacement Placement { get; set; } = ComboboxPlacement.Bottom;

        /// <summary>
        /// When true, allows the user to enter a value that doesn't match any of the options. Only applies to single-select comboboxes. When false, the combobox will only accept values that match an option.
        /// </summary>
        [Parameter]
        public bool AllowCustomValue { get; set; } = false;

        /// <summary>
        /// Allows more than one option to be selected.
        /// </summary>
        [Parameter]
        public bool Multiselect { get; set; } = false;

        /// <summary>
        /// The maximum number of selected options to show when Multiselect is true. After the maximum, "+n" will be shown to indicate the number of additional items that are selected. Set to 0 to remove the limit.
        /// </summary>
        [Parameter]
        public int MaxOptionsVisible { get; set; } = 3;

        /// <summary>
        /// Controls whether and how text input is automatically capitalized as it is entered/edited by the user.
        /// </summary>
        [Parameter]
        public ComboboxAutoCapitalize? AutoCapitalize { get; set; }

        /// <summary>
        /// Indicates whether the browser's autocorrect feature is on or off. 
        /// </summary>
        [Parameter]
        public bool AutoCorrect { get; set; } = true;

        /// <summary>
        /// Used to customize the label or icon of the Enter key on virtual keyboards.
        /// </summary>
        [Parameter]
        public ComboboxEnterKeyHint? EnterKeyHint { get; set; } = ComboboxEnterKeyHint.Enter;

        /// <summary>
        /// Tells the browser what type of data will be entered by the user, allowing it to display the appropriate virtual keyboard on supportive devices.
        /// </summary>
        [Parameter]
        public ComboboxInputMode InputMode { get; set; } = ComboboxInputMode.Text;

        /// <summary>
        /// Enables spell checking on the combobox.
        /// </summary>
        [Parameter]
        public bool Spellcheck { get; set; } = false;

        /// <summary>
        ///  If the user types text that doesn't match any existing option, a "Create [value]" option appears in the listbox.
        ///  Handle the new option selection via OptionCreating
        /// </summary>
        [Parameter]
        public bool AllowCreate { get; set; } = false;

        /// <summary>
        /// When AllowCreate = true, triggered when the user creates a new option. Handle the creation of the new item, add to the options list and select the new option.
        /// </summary>
        [Parameter]
        public EventCallback<string> OptionCreating { get; set; }

        //[Parameter]
        //public Func<string, Task<ComboboxOption>>? OptionCreating { get; set; }

        /// <summary>
        /// When ServerSideData = true, triggered when the user types in the input field. The developer is expected to provide a list of options in response.
        /// </summary>
        [Parameter]
        public EventCallback<ComboboxDataRequestEventArgs> DataRequested { get; set; }
        /// <summary>
        /// When true, the combobox will request data from the server when the user types in the input field. The DataRequest event will be triggered with the current query string, and the developer is expected to provide a list of options in response.
        /// </summary>
        [Parameter] public bool ServerSideData { get; set; } = false;

        [Parameter]
        public RenderFragment? NoResultsContent { get; set; }
        [Parameter]
        public RenderFragment? LoadingContent { get; set; }
        [Parameter]
        public RenderFragment? EmptyContent { get; set; }
        [Parameter]
        public RenderFragment? ErrorContent { get; set; }
        #endregion

        #region Computed  Properties
        protected override string? StyleNames => BuildStyleNames(Style,
    ($"--show-duration: {ShowDuration}", !string.IsNullOrEmpty(ShowDuration)),
    ($"--hide-duration: {HideDuration}", !string.IsNullOrEmpty(HideDuration))
);

        string SizeString => Size switch
        {
            ComboboxSize.XSmall => "xs",
            ComboboxSize.Small => "s",
            ComboboxSize.Medium => "m",
            ComboboxSize.Large => "l",
            ComboboxSize.XLarge => "xl",
            ComboboxSize.Inherit => "inherit",
            _ => "m"
        };

        string PlacementString => Placement switch
        {
            ComboboxPlacement.Top => "top",
            ComboboxPlacement.Bottom => "bottom",
            _ => "bottom"
        };

        string AppearanceString => Appearance switch
        {
            ComboboxAppearance.Filled => "filled",
            ComboboxAppearance.Outlined => "outlined",
            ComboboxAppearance.FilledOutlined => "filled-outlined",
            _ => "outlined"
            //Only filled and outlined are valid for inputs
        };

        string AutoCapitaliseString => AutoCapitalize switch
        {
            ComboboxAutoCapitalize.Off => "off",
            ComboboxAutoCapitalize.None => "none",
            ComboboxAutoCapitalize.On => "on",
            ComboboxAutoCapitalize.Sentences => "sentences",
            ComboboxAutoCapitalize.Words => "words",
            ComboboxAutoCapitalize.Characters => "characters",
            _ => ""
        };

        string EnterKeyHintString => EnterKeyHint switch
        {
            ComboboxEnterKeyHint.Next => "next",
            ComboboxEnterKeyHint.Done => "done",
            ComboboxEnterKeyHint.Enter => "enter",
            ComboboxEnterKeyHint.Go => "go",
            ComboboxEnterKeyHint.Previous => "previous",
            ComboboxEnterKeyHint.Search => "search",
            ComboboxEnterKeyHint.Send => "send",
            null => "",
            _ => "",
        };

        string InputModeString => InputMode switch
        {
            ComboboxInputMode.None => "none",
            ComboboxInputMode.Text => "text",
            ComboboxInputMode.Decimal => "decimal",
            ComboboxInputMode.Numeric => "numeric",
            ComboboxInputMode.Telephone => "tel",
            ComboboxInputMode.Search => "search",
            ComboboxInputMode.Email => "email",
            ComboboxInputMode.Url => "url",
            _ => "text"
        };
        #endregion

        #region Lifecycle
        protected override void OnInitialized()
        {
            InitJS = true;

            if (!Multiselect && ValueExpression != null)
            {
                try
                {
                    fieldIdentifier = FieldIdentifier.Create(ValueExpression);
                }
                catch (ArgumentException ex)
                {
                    Console.Error.WriteLine($"Invalid ValueExpression: {ex.Message}");
                }

            }

            if (Multiselect && ValuesExpression != null)
            {
                try
                {
                    fieldIdentifier = FieldIdentifier.Create(ValuesExpression);
                }
                catch (ArgumentException ex)
                {
                    Console.Error.WriteLine($"Invalid ValuesExpression: {ex.Message}");
                }

            }

            base.OnInitialized();
        }


        protected override async Task OnParametersSetAsync()
        {
            object? newValue = Multiselect ? Values : Value;
            object? previous = Multiselect ? previousValues : previousValue;

            // For arrays, use SequenceEqual instead of Equals
            bool hasChanged = false;

            if (Multiselect)
            {
                if (newValue is string[] arrNew && previous is string[] arrPrev)
                    hasChanged = !arrNew.SequenceEqual(arrPrev);
                else
                    hasChanged = !Equals(previous, newValue);

                previousValues = (string[])newValue;
            }
            else
            {
                hasChanged = !Equals(previous, newValue);
                previousValue = (string)newValue;
            }

            if (hasChanged && newValue is not null)
            {
                await SafeInvokeVoidAsync("setValue", Id!, newValue);
            }
        }

        protected override async Task OnComponentDefined()
        {

            object? initValue;

            if (Multiselect)
                initValue = Values;
            else
                initValue = Value;

            await SafeInvokeAsync<IJSObjectReference>("setup", Element!, ObjRef!, initValue, ServerSideData);
        }

        #endregion

        #region Event Handlers

        private async Task OnValueChanged(ChangeEventArgs e)
        {

            if (Multiselect)
            {
                var value = e.Value != null ? e.Value!.ConvertTo<string[]>() : [];
                await ValuesChanged.InvokeAsync(value);
            }
            else
            {
                var value = e.Value != null ? e.Value!.ConvertTo<string>() : string.Empty;
                Console.WriteLine($"OnValueChanged called with value: {value}");
                await ValueChanged.InvokeAsync(value);
            }


            NotifyFieldChanged();

        }

        [JSInvokable]
        public async Task HandleInputClear()
        {
            if (Multiselect)
            {
                await ValuesChanged.InvokeAsync(default!);
            }
            else
            {
                await ValueChanged.InvokeAsync(string.Empty);
            }

            NotifyFieldChanged();
        }

        [JSInvokable]
        public async Task HandleOptionCreate(string text)
        {
            Console.WriteLine($"HandleOptionCreate called with text: {text}");
            if (OptionCreating.HasDelegate)
                await OptionCreating.InvokeAsync(text);
        }

        //[JSInvokable]
        //public async Task<ComboboxOption> HandleOptionCreate(string text)
        //{
        //    if (OptionCreating != null)
        //    {
        //        var option = await OptionCreating.Invoke(text);
        //        return option;
        //    }

        //    return new ComboboxOption { Label = text, Value = text };
        //}

        [JSInvokable]
        public async Task<List<ComboboxOption>> HandleDataRequest(string query)
        {
            Console.WriteLine($"HandleDataRequest called with query: {query}");
            if (DataRequested.HasDelegate)
            {
                var args = new ComboboxDataRequestEventArgs { Query = query };
                await DataRequested.InvokeAsync(args);
                return args.Options ?? [];
            }
            return [];
        }


        #endregion

        #region State

        private string previousValue = default!;
        private string[] previousValues = default!;
        #endregion

        #region Public Methods
        /// <summary>
        /// Get the value of the input field.
        /// </summary>
        /// <returns>string</returns>
        public async Task<string> GetInputValueAsync()
        {
            var value = await SafeInvokeAsync<string>("getInputValue", Id!);
            return value;
        }


        /// <summary>
        /// Shows the dialog.
        /// </summary>
        public void Show()
        {
            _ = ShowAsync();
        }

        /// <summary>
        /// Shows the dialog.
        /// </summary>
        public async Task ShowAsync()
        {
            await SafeInvokeVoidAsync("show", Id!);
        }


        /// <summary>
        /// Hides the dialog.
        /// </summary>
        public void Hide()
        {
            _ = HideAsync();
        }

        /// <summary>
        /// Hides the dialog.
        /// </summary>
        public async Task HideAsync()
        {
            await SafeInvokeVoidAsync("hide", Id!);
        }
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-combobox";
        #endregion
    }
}
