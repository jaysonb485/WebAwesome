export function initialize(element, dotnetHelper) {
    
    if (!element) return null;

    // Capture handler so it can be removed later
    const onExpanded = (event) => {
        const selection = event.detail.item.id;
        dotnetHelper.invokeMethodAsync('HandleItemExpanded', selection);
    };

    const onCollapsed = (evemt) => {
        const selection = event.detail.item.id;
        dotnetHelper.invokeMethodAsync('HandleItemCollapsed', selection);
    }
    // Register listener
    element.addEventListener('wa-after-expand', onExpanded);
    element.addEventListener('wa-after-collapse', onCollapsed);

    // Return cleanup object
    return {
        dispose: () => {
            element.removeEventListener('wa-after-expand', onExpanded);
            element.removeEventListener('wa-after-collapse', onCollapsed);
        }
    };
}

export function collapseAll(elementId) {
    if (!element) return;

    element.collapseAll();
}

export function expandAll(elementId) {
    if (!element) return;

    element.expandAll();
}
