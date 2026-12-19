export function initialize(element, dotnetHelper) {
    if (!element) return null;

    // Capture handler so it can be removed later
    const onReposition = () => {
        dotnetHelper.invokeMethodAsync('HandleDividerChange', element.position);
    };

    // Register listener
    element.addEventListener('wa-reposition', onReposition);

    // Return cleanup object
    return {
        dispose: () => {
            element.removeEventListener('wa-reposition', onReposition);
        }
    };
}
