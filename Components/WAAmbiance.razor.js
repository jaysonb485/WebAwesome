// JavaScript for WAAmbience component
export async function initialize(element, dotnetHelper) {

    if (!element) return null;
    console.log('init',element);
    // Store handlers so we can remove them later
    const onError = () => dotnetHelper.invokeMethodAsync('HandleLoadError');
    const onLoad = (event) => {
        console.log('palette loaded', event);
        dotnetHelper.invokeMethodAsync('HandlePaletteLoaded');
    };

    element.addEventListener('wa-error', onError);
    element.addEventListener('wa-load', onLoad);

    

    // Return a cleanup function to be called by .NET
    return {
        dispose: () => {
            element.removeEventListener('wa-error', onError);
            element.removeEventListener('wa-load', onLoad);
        }
    };
}

export function getAccentPalette(element) {
    if (!element) return null;
    return element.accent;
}

export function getDarkestPalette(element) {
    if (!element) return null;
    return element.darkest;
}

export function getLightestPalette(element) {
    if (!element) return null;
    return element.lightest;
}

export function getPalette(element) {
    if (!element) return null;
    return element.palette;
}