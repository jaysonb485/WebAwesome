export function initialize(element, dotnetHelper) {
    if (!element) return null;

    // Capture handler so it can be removed later
    const onSelect = (event) => {
        if (event.target.id === element.id) {
            dotnetHelper.invokeMethodAsync(
                'HandleItemSelected',
                event.detail.item.value
            );
        }
    };

    // Register listener
    element.addEventListener('wa-select', onSelect);

    // Return cleanup object
    return {
        dispose: () => {
            element.removeEventListener('wa-select', onSelect);
        }
    };
}
