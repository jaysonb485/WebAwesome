export function collapse(element) {
    if (!element) return;
    element.collapse();
}

export function expand(element) {
    if (!element) return;
    element.expand();
}

export function toggle(element) {
    if (!element) return;
    element.toggle();
}

export function focus(element, focusOptions) {
    if (!element) return;
    element.focus(focusOptions);
}