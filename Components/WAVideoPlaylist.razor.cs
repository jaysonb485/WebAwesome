using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace WebAwesomeBlazor.Components
{
    public partial class WAVideoPlaylist : WAComponentBase<WAVideoPlaylist>
    {
        #region Parameters
        /// <summary>
        /// The WAVideos to render in the playlist.
        /// </summary>
        [Parameter]
        public RenderFragment? Videos { get; set; }

        /// <summary>
        /// The controls preset forwarded to each child WAVideo
        /// </summary>
        [Parameter]
        public VideoControls DefaultVideoControls { get; set; } = VideoControls.Full;

        /// <summary>
        /// Emitted when the active video changes.
        /// </summary>
        [Parameter]
        public EventCallback<VideoChangedCallbackArgs> VideoChanged { get; set; }
        #endregion

        #region Computed  Properties
        string ControlsString => DefaultVideoControls switch
        {
            VideoControls.None => "none",
            VideoControls.Full => "full",
            VideoControls.Standard => "standard",
            _ => "standard"
        };


        #endregion

        #region Lifecycle

        protected override async Task OnInitializedAsync()
        {
            InitJS = true;
            await base.OnInitializedAsync();
        }
        #endregion

        #region Event Handlers
        /// <summary>
        /// 	Emitted when the active video changes.
        /// </summary>
        [JSInvokable]
        public async Task HandleVideoChanged(VideoChangedCallbackArgs args)
        {
            if (VideoChanged.HasDelegate)
                await VideoChanged.InvokeAsync(args);
        }


        #endregion

        #region Public Methods
        /// <summary>
        /// Jumps to the video at the given index
        /// </summary>
        /// <param name="VideoIndex">The index of the video to jump to.</param>
        public async Task GoToVideoIndexAsync(int VideoIndex)
        {
            await SafeInvokeVoidAsync("goToVideo", Id!, VideoIndex);
        }

        /// <summary>
        /// Plays the next video in the playlist.
        /// </summary>
        public async Task NextVideoAsync()
        {
            await SafeInvokeVoidAsync("nextVideo", Id!);
        }

        /// <summary>
        /// Plays the previous video in the playlist.
        /// </summary>
        public async Task PreviousVideoAsync()
        {
            await SafeInvokeVoidAsync("previousVideo", Id!);
        }
        #endregion

        #region Private properties
        protected override string? WAComponent => "wa-video-playlist";
        #endregion  



    }



}
