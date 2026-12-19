using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.Diagnostics;
using System.Reflection;

namespace WebAwesomeBlazor
{
    public abstract class WAComponentBase<TComponent> : ComponentBase
        where TComponent : class
    {
        #region Private properties

        protected bool InitJS { get; set; } = false;
        protected abstract string? WAComponent { get; }
        protected string? ModuleFileName { get; set; } = string.Empty;

        #endregion

        #region Parameters
        [Parameter(CaptureUnmatchedValues = true)] public Dictionary<string, object> AdditionalAttributes { get; set; } = default!;

        [Parameter] public string? Class { get; set; }

        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter] public string? Id { get; set; }
        [Parameter] public string? Slot { get; set; }

        [Parameter] public string? Style { get; set; }

        [Parameter] public EventCallback ComponentReady { get; set; }

        #endregion

        #region Dependencies
        [Inject] protected IJSRuntime JSRuntime { get; set; } = default!;
        #endregion

        #region Computed  Properties
        protected virtual string? ClassNames => Class;
        protected virtual string? StyleNames => Style;
        #endregion

        #region Lifecycle
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            // process queued tasks
            //while (queuedTasks.TryDequeue(out var taskToExecute))
            //    await taskToExecute.Invoke();
            Debug.WriteLine($"ComponentBaSe {GetType().Name} OnAfterRenderAsync. firstrender: {firstRender}");

            if (firstRender)
            {

                //Check for component ready.
                if (InitJS || ComponentReady.HasDelegate)
                {
                    Debug.WriteLine($"ComponentBaSe {GetType().Name} OnAfterRenderAsync initJs {InitJS} ComponentReadyHasDelegate {ComponentReady.HasDelegate}");
                    var _globalModule = await JSRuntime.InvokeAsync<IJSObjectReference>("import", $"./_content/WebAwesomeBlazor/WAComponentBase.js");
                    await _globalModule.InvokeVoidAsync("waitComponentReady", ObjRef!, WAComponent);
                }
            }
        }

        /// <inheritdoc />
        protected override async Task OnInitializedAsync()
        {
            Debug.WriteLine($"ComponentBaSe {GetType().Name} OnInitialized.");
            AdditionalAttributes ??= [];
            Id ??= IdUtility.GetNextId();
            ObjRef ??= DotNetObjectReference.Create((TComponent)(object)this);
        }


        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // cleanup
                }

                disposed = true;
            }
        }

        protected virtual async ValueTask DisposeAsyncCore(bool disposing)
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

        ~WAComponentBase()
        {
            Dispose(false);
        }
        #endregion

        #region State
        private bool InitComplete { get; set; } = false;
        public ElementReference Element { get; set; }
        private bool disposed = false;
        private IJSObjectReference? _module;
        public IJSObjectReference? _instance;

        protected DotNetObjectReference<TComponent>? ObjRef { get; private set; }


        #endregion

        #region Public Methods
        public static string BuildClassNames(params (string? cssClass, bool when)[] cssClassList)
        {
            var list = new HashSet<string>();

            if (cssClassList is not null && cssClassList.Any())
                foreach (var (cssClass, when) in cssClassList)
                {
                    if (!string.IsNullOrWhiteSpace(cssClass) && when)
                        list.Add(cssClass);
                }

            if (list.Any())
                return string.Join(" ", list);
            else
                return string.Empty;
        }

        public static string BuildClassNames(string? userDefinedCssClass, params (string? cssClass, bool when)[] cssClassList)
        {
            var list = new HashSet<string>();

            if (cssClassList is not null && cssClassList.Any())
                foreach (var (cssClass, when) in cssClassList)
                {
                    if (!string.IsNullOrWhiteSpace(cssClass) && when)
                        list.Add(cssClass);
                }

            if (!string.IsNullOrWhiteSpace(userDefinedCssClass))
                list.Add(userDefinedCssClass.Trim());

            if (list.Any())
                return string.Join(" ", list);
            else
                return string.Empty;
        }

        public static string BuildStyleNames(string? userDefinedCssStyle, params (string? cssStyle, bool when)[] cssStyleList)
        {
            var list = new HashSet<string>();

            if (cssStyleList is not null && cssStyleList.Any())
                foreach (var (cssStyle, when) in cssStyleList)
                {
                    if (!string.IsNullOrWhiteSpace(cssStyle) && when)
                        list.Add(cssStyle);
                }

            if (!string.IsNullOrWhiteSpace(userDefinedCssStyle))
                list.Add(userDefinedCssStyle.Trim());

            if (list.Any())
                return string.Join(';', list);
            else
                return string.Empty;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <inheritdoc />
        /// <see href="https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/implementing-disposeasync#implement-both-dispose-and-async-dispose-patterns" />
        public async ValueTask DisposeAsync()
        {
            await DisposeAsyncCore(true).ConfigureAwait(false);

            if (_module is not null)
            {
                try
                {
                    await _module.DisposeAsync();
                }
                catch
                {
                    // swallow — Blazor may already be shutting down
                }
            }

            Dispose(false);
            GC.SuppressFinalize(this);
        }

        #endregion

        #region Private Methods
        protected async Task TryInit()
        {
            try
            {
                Debug.WriteLine($"ComponentBaSe {GetType().Name} TryInit");
                await LoadModuleAsync();
                if (_module is not null) _instance ??= await _module.InvokeAsync<IJSObjectReference>("initialize", Element!, ObjRef!);
            }
            catch (JSDisconnectedException)
            {
                // Circuit is gone — ignore
            }
            catch (ObjectDisposedException)
            {
                // JSRuntime disposed — ignore
            }

        }

        protected async Task<IJSObjectReference> LoadModuleAsync()
        {
            Debug.WriteLine($"ComponentBaSe {GetType().Name} LoadModule");
            var projectVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0";

            if (string.IsNullOrWhiteSpace(ModuleFileName)) ModuleFileName = $"./_content/WebAwesomeBlazor/Components/{GetType().Name}.razor.js";

            _module ??= await JSRuntime.InvokeAsync<IJSObjectReference>("import", $"{ModuleFileName}?{projectVersion}");

            return _module;
        }

        //protected async Task<IJSObjectReference> LoadModuleAsync(string moduleFileName)
        //{
        //    var projectVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "0";

        //    var module = await JSRuntime.InvokeAsync<IJSObjectReference>("import", $"{moduleFileName}?{projectVersion}");

        //    return module;
        //}

        protected async Task SafeInvokeVoidAsync(string methodName, params object[] args)
        {

            await LoadModuleAsync();
            if (_module is not null)
            {
                try
                {
                    Debug.WriteLine($"ComponentBaSe {GetType().Name} InvokeVoid {methodName}");
                    await _module!.InvokeVoidAsync(methodName, args);


                }
                catch (JSDisconnectedException)
                {
                    // Circuit is gone — ignore
                }
                catch (ObjectDisposedException)
                {
                    // JSRuntime disposed — ignore
                }
            }
            else
            {
                throw new InvalidOperationException("Module state is invalid. Ensure JS calls are only made after render.");
            }
        }

        protected async Task<T> SafeInvokeAsync<T>(string methodName, params object[] args)
        {
            await LoadModuleAsync();
            if (_module is not null)
            {
                try
                {
                    Debug.WriteLine($"ComponentBaSe {GetType().Name} Invoke {methodName}");
                    return await _module!.InvokeAsync<T>(methodName, args);
                }
                catch (JSDisconnectedException)
                {
                    // Circuit is gone — ignore
                    return default!;
                }
                catch (ObjectDisposedException)
                {
                    // JSRuntime disposed — ignore
                    return default!;
                }

            }
            else
            {
                throw new InvalidOperationException("Module state is invalid. Ensure JS calls are only made after render.");
            }
        }
        #endregion

        #region Event Handlers
        [JSInvokable]
        public async Task HandleComponentDefined()
        {
            Debug.WriteLine($"ComponentBaSe {GetType().Name} HandleComponentDefined");
            if (InitJS && !InitComplete)
            {
                Debug.WriteLine($"ComponentBaSe {GetType().Name} HandleComponentDefined TryInit first");
                await TryInit();
            }

            InitComplete = true;

            await OnComponentDefined();

            Debug.WriteLine($"ComponentBaSe {GetType().Name} HandleComponentDefined InitComplete. ComponentReady invoked.");

            await ComponentReady.InvokeAsync();
        }

        protected virtual Task OnComponentDefined()
        {
            return Task.CompletedTask;
        }
        #endregion
    }
}
