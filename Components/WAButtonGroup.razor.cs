using Microsoft.AspNetCore.Components;

namespace WebAwesomeBlazor.Components
{
    public partial class WAButtonGroup : WAComponentBase<WAButtonGroup>
    {
        #region Parameters

        /// <summary>
        /// The button group's theme variant. Defaults to neutral if not within another element with a variant.
        /// </summary>
        [Parameter]
        public ButtonGroupVariant Variant { get; set; } = ButtonGroupVariant.Neutral;
        /// <summary>
        /// A label to use for the button group. This won't be displayed on the screen, but it will be announced by assistive devices when interacting with the control and is strongly recommended.
        /// </summary>
        [Parameter]
        public string? Label { get; set; }

        /// <summary>
        /// The button group's orientation.
        /// </summary>
        [Parameter]
        public ButtonGroupOrientation Orientation { get; set; } = ButtonGroupOrientation.Horizontal;
        #endregion

        #region Computed  Properties
        string VariantString => Variant switch
        {
            ButtonGroupVariant.Brand => "brand",
            ButtonGroupVariant.Success => "success",
            ButtonGroupVariant.Neutral => "neutral",
            ButtonGroupVariant.Warning => "warning",
            ButtonGroupVariant.Danger => "danger",
            ButtonGroupVariant.Inherit => "inherit",
            _ => "inherit"
        };
        string OrientationString => (Orientation == ButtonGroupOrientation.Horizontal) ? "horizontal" : "vertical";
        #endregion
        #region Private properties
        protected override string? WAComponent => "wa-button-group";
        #endregion


    }
}
