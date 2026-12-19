using Microsoft.AspNetCore.Components;

namespace WebAwesomeBlazor.Components
{
    public partial class WATimeline : WAComponentBase<WATimeline>
    {
        #region Parameters
        /// <summary>
        /// A label that describes the timeline to assistive devices. Especially useful when more than one is on the page.
        /// </summary>
        [Parameter]
        public string? Label { get; set; }

        /// <summary>
        /// Where the marker sits along its item. start lines it up with the first line of text. center centers it on the item's full height and runs the connector behind it as one line, which suits cards. Only applies while the timeline is laid out as a column.
        /// </summary>
        [Parameter]
        public TimelineMarkerAlignment MarkerAlignment { get; set; } = TimelineMarkerAlignment.Start;
        /// <summary>
        /// Which side of each item's content the marker sits on. start puts the marker before the content and end puts it after. alternate switches sides on every other item, so the rail runs down the middle. An alternating timeline narrower than 30em lays every item out like start until it has room. Only applies while the timeline is laid out as a column.
        /// </summary>
        [Parameter]
        public TimelineMarkerPlacement MarkerPlacement { get; set; } = TimelineMarkerPlacement.Start;
        /// <summary>
        /// The timeline's layout direction. auto lays the items out in a row when there's room and in a column when the timeline is too narrow. 
        /// </summary>
        [Parameter]
        public TimelineOrientation Orientation { get; set; } = TimelineOrientation.Vertical;


        #endregion


        #region Private properties
        protected override string? WAComponent => "wa-timeline";
        #endregion  
    }


}
