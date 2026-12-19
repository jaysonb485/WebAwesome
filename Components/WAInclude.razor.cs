using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace WebAwesomeBlazor.Components
{
    public partial class WAInclude : WAComponentBase<WAInclude>
    {
        #region Parameters
        /// <summary>
        /// The location of the HTML file to include. Be sure you trust the content you are including as it will be executed as code and can result in XSS
        /// </summary>
        [Parameter]
        public string? SourceUrl { get; set; }

        /// <summary>
        /// The fetch mode to use.
        /// </summary>
        [Parameter]
        public IncludeMode Mode { get; set; } = IncludeMode.CORS;

        /// <summary>
        /// Allows included scripts to be executed. Be sure you trust the content you are including as it will be executed as code and can result in XSS
        /// </summary>
        [Parameter]
        public bool AllowScripts { get; set; } = false;

        /// <summary>
        /// Emitted when the included file is loaded.
        /// </summary>
        [Parameter]
        public EventCallback Loaded { get; set; }
        /// <summary>
        /// Emitted when the included file fails to load due to an error.
        /// </summary>
        [Parameter]
        public EventCallback<string> LoadError { get; set; }

        /// <summary>
        /// Set to include the whole file regardless of the hash.
        /// </summary>
        [Parameter]
        public bool WithoutFragment { get; set; } = false;

        #endregion

        #region Computed  Properties
        private string IncludeModeString => Mode switch
        {
            IncludeMode.CORS => "cors",
            IncludeMode.NoCORS => "no-cors",
            IncludeMode.SameOrigin => "same-origin",
            _ => "cors"
        };
        #endregion
        #region Lifecycle
        protected override void OnInitialized()
        {
            InitJS = true;
            base.OnInitialized();
        }

        #endregion



        #region Private Methods
        [JSInvokable]
        public async Task HandleIncludeLoaded()
        {
            if (Loaded.HasDelegate)
                await Loaded.InvokeAsync();
        }

        [JSInvokable]
        public async Task HandleIncludeError(int HttpErrorCode)
        {
            if (LoadError.HasDelegate)
                await LoadError.InvokeAsync(HttpErrorCode.ToString());
        }
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-include";
        #endregion        
    }

}
