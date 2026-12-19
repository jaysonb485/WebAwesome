using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace WebAwesomeBlazor
{
    public abstract partial class WAInputComponentBase<TComponent> : WAComponentBase<WAInputComponentBase<TComponent>>
        where TComponent : class
    {
        [CascadingParameter] internal EditContext EditContext { get; set; } = default!;

        internal FieldIdentifier? fieldIdentifier;


        internal void NotifyFieldChanged()
        {
            if (EditContext is not null && fieldIdentifier is { } identifier)
            {
                EditContext.NotifyFieldChanged(identifier);
            }
        }
    }
}
