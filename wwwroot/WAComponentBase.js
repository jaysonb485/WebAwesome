export async function waitComponentReady(dotnetHelper, wacomponent) {
    if (wacomponent) {
        await customElements.whenDefined(wacomponent);
        dotnetHelper.invokeMethodAsync('HandleComponentDefined');
    }
}

