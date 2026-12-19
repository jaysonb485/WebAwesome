using Microsoft.AspNetCore.Components;

namespace WebAwesomeBlazor.Components
{
    public partial class WASpinner : WAComponentBase<WASpinner>
    {
        #region Parameters
        /// <summary>
        /// A custom label for assistive devices.
        /// </summary>
        [Parameter]
        public string? Label { get; set; }

        /// <summary>
        /// Size of the spinner in CSS font-size units. If not defined, the parent element's font size will be used.
        /// </summary>
        [Parameter]
        public string? Size { get; set; }

        /// <summary>
        /// The width of the track  in CSS units.
        /// </summary>
        [Parameter]
        public string? TrackWidth { get; set; }

        /// <summary>
        /// The colour of the track  in CSS units.
        /// </summary>
        [Parameter]
        public string? TrackColor { get; set; }

        /// <summary>
        /// The colour of the indicator. Defaults to the track width.
        /// </summary>
        [Parameter]
        public string? IndicatorColor { get; set; }

        /// <summary>
        /// The time it takes for the spinner to complete one animation cycle. Default is two seconds.
        /// </summary>
        [Parameter]
        public string? Speed { get; set; } = "2s";
        #endregion

        #region Computed  Properties
        protected override string StyleNames => BuildStyleNames(Style,
    ($"font-size: {Size}", !string.IsNullOrEmpty(Size)),
    ($"--track-width: {TrackWidth}", !string.IsNullOrEmpty(TrackWidth)),
    ($"--track-color: {TrackColor}", !string.IsNullOrEmpty(TrackColor)),
    ($"--indicator-color: {IndicatorColor}", !string.IsNullOrEmpty(IndicatorColor)),
    ($"--speed: {Speed}", !string.IsNullOrEmpty(Speed))
);
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-spinner";
        #endregion    
    }


}
