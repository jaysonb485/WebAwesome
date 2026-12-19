using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace WebAwesomeBlazor.Components
{
    public partial class WAAmbiance : WAComponentBase<WAAmbiance>
    {
        #region Parameters
        /// <summary>
        /// Set to true to recolor brand components, focus rings, links, and form controls inside with the image's accent color. Takes effect once colors are available.
        /// </summary>
        [Parameter]
        public bool RecolorBrand { get; set; } = false;

        /// <summary>
        /// Emitted each time colors are extracted from the image.
        /// </summary>
        [Parameter]
        public EventCallback PaletteLoaded { get; set; }

        /// <summary>
        /// Emitted when the image fails to load or its pixels can't be read.
        /// </summary>
        [Parameter]
        public EventCallback LoadError { get; set; }

        #endregion

        #region Lifecycle


        protected override async ValueTask DisposeAsyncCore(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    if (_instance is not null)
                        await _instance.InvokeVoidAsync("dispose");

                }
                catch (JSDisconnectedException)
                {
                }
                ObjRef?.Dispose();
            }

        }

        protected override async Task OnInitializedAsync()
        {
            //objRef ??= DotNetObjectReference.Create(this);
            Debug.WriteLine("WAAmbiance OnItializedAsync");
            InitJS = true;
            await base.OnInitializedAsync();
        }

        #endregion


        #region Event Handlers
        [JSInvokable]
        public async Task HandleLoadError()
        {
            if (LoadError.HasDelegate)
                await LoadError.InvokeAsync();
        }

        [JSInvokable]
        public async Task HandlePaletteLoaded()
        {
            if (PaletteLoaded.HasDelegate)
                await PaletteLoaded.InvokeAsync();
        }

        #endregion

        #region Public Methods
        /// <summary>
        /// Get the accent color as an AmbiancePallete object. Null until colors are available.
        /// </summary>
        /// <returns>AmbaincePallete</returns>
        public async Task<AmbiancePalette> GetAccentPaletteAsync()
        {

            var palette = await SafeInvokeAsync<AmbiancePalette>("getAccentPalette", Element);
            return palette;
        }
        /// <summary>
        /// Get the darkest color as an AmbiancePallete object. Null until colors are available.
        /// </summary>
        /// <returns>AmbaincePallete</returns>
        public async Task<AmbiancePalette> GetDarkestPaletteAsync()
        {
            var palette = await SafeInvokeAsync<AmbiancePalette>("getDarkestPalette", Element);
            return palette;
        }
        /// <summary>
        /// Get the lightest color as an AmbiancePallete object. Null until colors are available.
        /// </summary>
        /// <returns>AmbaincePallete</returns>
        public async Task<AmbiancePalette> GetLightestPaletteAsync()
        {
            var palette = await SafeInvokeAsync<AmbiancePalette>("getLightestPalette", Element);
            return palette;
        }
        /// <summary>
        /// Get up to five extracted colors, most common first as an array of AmbiancePallete objects. Null until colors are available.
        /// </summary>
        /// <returns>AmbaincePallete[]</returns>
        public async Task<AmbiancePalette[]> GetPaletteAsync()
        {
            var palette = await SafeInvokeAsync<AmbiancePalette[]>("getPalette", Element);
            return palette;
        }

        #endregion

        #region Private Properties
        protected override string? WAComponent => "wa-ambiance";
        #endregion

        protected override async Task OnComponentDefined()
        {
            var palette = await GetPaletteAsync();
            if (palette is not null)
            {
                await HandlePaletteLoaded();
            }
        }
    }

    public class AmbiancePalette
    {
        /// <summary>
        /// The color as a hex value
        /// </summary>
        public string Color { get; set; } = string.Empty;
        /// <summary>
        /// Black or white as a hex value, whichever has more contrast with color
        /// </summary>
        [JsonPropertyName("on")]
        public string OnColor { get; set; } = string.Empty;
        /// <summary>
        /// How much of the image the color covers, from 0 to 1
        /// </summary>
        public decimal Proportion { get; set; } = decimal.Zero;
    }
}
