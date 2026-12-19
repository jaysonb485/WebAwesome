using Microsoft.AspNetCore.Components;

namespace WebAwesomeBlazor.Components
{
    public partial class WATimelineItem : WAComponentBase<WATimelineItem>
    {
        #region Parameters
        /// <summary>
        /// The icon to show inside the marker. Available names depend on the icon library being used. 
        /// </summary>
        [Parameter]
        public string? IconName { get; set; }

        /// <summary>
        /// The icon to show inside the marker. Use this parameter instead of IconName when you want to specify the icon library and name.
        /// </summary>
        [Parameter]
        public Icon? Icon { get; set; }

        /// <summary>
        /// Optional content shown on the opposite side of the rail from the main content, commonly a date or timestamp, such as a <WARelativeTime>.
        /// </summary>
        [Parameter]
        public RenderFragment? OppositeContent { get; set; }

        /// <summary>
        /// Colors the item's marker. Neutral items keep a quiet marker, so a variant stands out against them. The color is cosmetic; pair it with an icon and a clear label when an entry needs to read as failed or flagged.
        /// </summary>
        [Parameter]
        public TimelineItemVariant Variant { get; set; } = TimelineItemVariant.Neutral;



        #endregion
        #region Private properties
        protected override string? WAComponent => "wa-timeline-item";
        #endregion  

    }


}
