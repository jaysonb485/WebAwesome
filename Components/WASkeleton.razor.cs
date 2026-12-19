using Microsoft.AspNetCore.Components;

namespace WebAwesomeBlazor.Components
{
    public partial class WASkeleton : WAComponentBase<WASkeleton>
    {
        #region Parameters
        /// <summary>
        /// Determines which effect the skeleton will use.
        /// </summary>
        [Parameter]
        public SkeletonEffect Effect { get; set; } = SkeletonEffect.None;

        /// <summary>
        /// The height of the skeleton.
        /// </summary>
        [Parameter]
        public string? Height { get; set; }

        /// <summary>
        /// The width of the skeleton.
        /// </summary>
        [Parameter]
        public string? Width { get; set; }
        /// <summary>
        /// The color of the skeleton.
        /// </summary>
        [Parameter]
        public string? Color { get; set; }
        /// <summary>
        /// The sheen color when the skeleton is in its loading state.
        /// </summary>
        [Parameter]
        public string? SheenColor { get; set; }

        /// <summary>
        /// The border radius of the skeleton.
        /// </summary>
        [Parameter]
        public string? BorderRadius { get; set; }
        #endregion

        #region Computed  Properties
        string EffectString => Effect switch
        {
            SkeletonEffect.None => "none",
            SkeletonEffect.Sheen => "sheen",
            SkeletonEffect.Pulse => "pulse",
            _ => "none"
        };


        protected override string StyleNames => BuildStyleNames(Style,
            ($"height: {Height}", !string.IsNullOrEmpty(Height)),
            ($"width: {Width}", !string.IsNullOrEmpty(Width)),
            ($"--color: {Color}", !string.IsNullOrEmpty(Color)),
            ($"--sheen-color: {SheenColor}", !string.IsNullOrEmpty(SheenColor)),
            ($"--border-radius: {BorderRadius}", !string.IsNullOrEmpty(BorderRadius))
        );
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-skeleton";
        #endregion    


    }


}
