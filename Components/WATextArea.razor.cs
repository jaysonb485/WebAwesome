using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Linq.Expressions;

namespace WebAwesomeBlazor.Components
{
    public partial class WATextArea : WAComponentBase<WATextArea>
    {
        #region Parameters
        /// <summary>
        /// The current value of the input
        /// </summary>
        [Parameter]
        public string? Value { get; set; }
        [Parameter] public Expression<Func<string>> ValueExpression { get; set; } = default!;
        [CascadingParameter] private EditContext EditContext { get; set; } = default!;

        [Parameter]
        public EventCallback<string?> ValueChanged { get; set; } = default!;

        /// <summary>
        /// The number of rows to display by default.
        /// </summary>
        [Parameter]
        public int? Rows { get; set; } = 4;

        /// <summary>
        /// The textarea's visual appearance.
        /// </summary>
        [Parameter]
        public TextAreaAppearance Appearance { get; set; } = TextAreaAppearance.Outlined;
        /// <summary>
        /// The textarea's size.
        /// </summary>
        [Parameter]
        public TextAreaSize Size { get; set; } = TextAreaSize.Inherit;
        /// <summary>
        /// The textarea's label
        /// </summary>
        [Parameter]
        public string? Label { get; set; }

        /// <summary>
        /// The textarea's hint text.
        /// </summary>
        [Parameter]
        public string? Hint { get; set; }

        /// <summary>
        /// Placeholder text to show as a hint when the textarea is empty.
        /// </summary>
        [Parameter]
        public string? Placeholder { get; set; }

        /// <summary>
        /// Makes the textarea readonly.
        /// </summary>
        [Parameter]
        public bool ReadOnly { get; set; } = false;

        /// <summary>
        /// Disables the textarea.
        /// </summary>
        [Parameter]
        public bool Disabled { get; set; } = false;


        /// <summary>
        /// Makes the textarea a required field.
        /// </summary>
        [Parameter]
        public bool Required { get; set; } = false;

        /// <summary>
        /// Controls how the textarea can be resized. Defaults to vertical.
        /// </summary>
        [Parameter]
        public TextAreaResize ResizeMode { get; set; } = TextAreaResize.Vertical;

        /// <summary>
        /// Indicates whether the browser's autocorrect feature is on or off.
        /// </summary>
        [Parameter]
        public bool AutoCorrectEnabled { get; set; } = true;

        /// <summary>
        /// Enables spell checking on the textarea.
        /// </summary>
        [Parameter]
        public bool Spellcheck { get; set; } = true;

        /// <summary>
        /// Controls whether and how text input is automatically capitalized as it is entered by the user.
        /// </summary>
        [Parameter]
        public TextAreaAutoCapitalize? AutoCapitalize { get; set; }

        /// <summary>
        /// Shows a character count below the textarea. When maxlength is set, shows remaining characters instead.
        /// </summary>
        [Parameter]
        public bool ShowCount { get; set; } = false;

        /// <summary>
        /// The maximum length of input that will be considered valid.
        /// </summary>
        [Parameter]
        public int? MaxLength { get; set; }

        /// <summary>
        /// The minimum length of input that will be considered valid.
        /// </summary>
        [Parameter]
        public int? MinLength { get; set; }


        /// <summary>
        /// Triggered when the input is focused.
        /// </summary>
        [Parameter]
        public EventCallback Focused { get; set; }
        /// <summary>
        /// Triggered when the input is blurred.
        /// </summary>
        [Parameter]
        public EventCallback Blurred { get; set; }
        #endregion

        #region Computed  Properties
        private string AppearanceString => Appearance switch
        {
            TextAreaAppearance.Filled => "filled",
            TextAreaAppearance.Outlined => "outlined",
            TextAreaAppearance.FilledOutlined => "filled-outlined",
            _ => "outlined"
            //Only filled and outlined are valid for inputs
        };

        private string SizeString => Size switch
        {
            TextAreaSize.XSmall => "xs",
            TextAreaSize.Small => "s",
            TextAreaSize.Medium => "m",
            TextAreaSize.Large => "l",
            TextAreaSize.XLarge => "xl",
            TextAreaSize.Inherit => "inherit",
            _ => "m"
        };


        private string ResizeString => ResizeMode switch
        {
            TextAreaResize.None => "none",
            TextAreaResize.Vertical => "vertical",
            TextAreaResize.Horizontal => "horizontal",
            TextAreaResize.Both => "both",
            TextAreaResize.Auto => "auto",
            _ => "vertical"
        };

        private string AutoCapitalizeString => AutoCapitalize switch
        {
            TextAreaAutoCapitalize.Off => "off",
            TextAreaAutoCapitalize.On => "on",
            TextAreaAutoCapitalize.None => "none",
            TextAreaAutoCapitalize.Sentences => "sentences",
            TextAreaAutoCapitalize.Words => "words",
            TextAreaAutoCapitalize.Characters => "characters",
            _ => ""
        };
        #endregion


        #region Lifecycle

        protected override void OnInitialized()
        {
            InitJS = true;
            ModuleFileName = "./_content/WebAwesomeBlazor/Components/WAInput.razor.js";

            if (ValueExpression != null)
                fieldIdentifier = FieldIdentifier.Create(ValueExpression);

            base.OnInitialized();
        }

        protected override async Task OnParametersSetAsync()
        {
            if (!previousValue!.Equals(Value ?? string.Empty))
            {
                previousValue = Value ?? string.Empty;

                // Run your JS update logic here
                await SafeInvokeVoidAsync("setValue", Id!, Value!);
            }
        }

        #endregion

        #region Event Handlers
        [JSInvokable]
        public async Task HandleInputChange(string value)
        {
            await ValueChanged.InvokeAsync(value);
            EditContext?.NotifyFieldChanged(fieldIdentifier);
        }

        [JSInvokable]
        public async Task HandleInputFocus()
        {
            await Focused.InvokeAsync();
        }

        [JSInvokable]
        public async Task HandleInputBlur()
        {
            await Blurred.InvokeAsync();
        }
        #endregion

        #region State
        private FieldIdentifier fieldIdentifier = default!;
        private string previousValue = string.Empty;
        #endregion

        #region Private Methods

        private async Task OnValueChanged(ChangeEventArgs e)
        {
            await SetValueAsync((string)(e.Value ?? string.Empty));
        }
        #endregion

        #region Public Methods
        public async Task SetValueAsync(string value)
        {
            await SafeInvokeVoidAsync("setValue", Id!, value!);
            await ValueChanged.InvokeAsync(value);
            EditContext?.NotifyFieldChanged(fieldIdentifier);
        }

        public void SetValue(string value)
        {
            _ = SetValueAsync(value);
        }
        #endregion
        #region Private properties
        protected override string? WAComponent => "wa-textarea";
        #endregion  

    }


}
