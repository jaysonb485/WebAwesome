export function initialize(element, dotnetHelper) {
    if (!element) return null;

    // Capture handler so it can be removed later
    const onChange = () => {
        dotnetHelper.invokeMethodAsync('OnValueChanged', element.value);
    };

    // Register listener
    element.addEventListener('change', onChange);

    // Return cleanup object
    return {
        dispose: () => {
            element.removeEventListener('change', onChange);
        }
    };
}
