using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace WebAwesomeBlazor.Components
{
    public partial class WAResizeObserver : WAComponentBase<WAResizeObserver>
    {
        #region Parameters
        /// <summary>
        /// Disables the observer.
        /// </summary>
        [Parameter]
        public bool Disabled { get; set; } = false;

        [Parameter]
        public EventCallback<ResizeEventArgs> Resized { get; set; }
        #endregion

        #region Lifecycle

        protected override void OnInitialized()
        {
            InitJS = true;
            base.OnInitialized();
        }


        #endregion


        #region Event Handlers
        [JSInvokable]
        public async Task HandleResize(decimal? height, decimal? width)
        {
            if (Resized.HasDelegate) await Resized.InvokeAsync(new() { Height = height, Width = width });
        }
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-resize-observer";
        #endregion    
        public class ResizeEventArgs
        {
            public decimal? Height { get; set; }
            public decimal? Width { get; set; }
        }
    }


}
