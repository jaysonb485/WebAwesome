
export function initialize(element, dotnetHelper) {

    if (!element) return;

    const onChange = (event) => {
        dotentHelper.invokeMethodAsync('HandleDividerChange', element.position);
    };

    element.addEventListener('change', onChange);

    return {
        dispose: () => {
            element.removeEventListener('change', onChange);
        }
    };
}