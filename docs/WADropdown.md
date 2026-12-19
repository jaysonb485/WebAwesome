# WADropdown
## WebAwesomeBlazor.Components.WADropdown

```HTML+Razor
<WADropdown>
    <TriggerButtonContent></TriggerButtonContent>
    <DropdownItems>
        <WADropdownItem></WADropdownItem>
    </DropdownItems>
</WADropdown>
```

### Description
Dropdowns display a list of options triggered by a button or other element. They support keyboard navigation, submenus, and checkable items for building menus and context actions.

[Web Awesome docs](https://webawesome.com/docs/components/dropdown/)

### Properties
| Property | Type   | Default | Description                              |
|----------|--------|---------|------------------------------------------|
| Disabled | bool | false | Disables the dropdown so the panel will not open. |
| Distance | int | 0 | The distance in pixels from which to offset the panel away from its trigger. |
| DropdownItems | RenderFragment |  | The dropdown options to be shown - use [<WADropdownItem>](/docs/WADropdownItem.md) |
| HideTriggerButton | bool | false | Gets or sets a value indicating whether the trigger button should be hidden. |
| Offset | int | 0 | The distance in pixels from which to offset the panel along its trigger. |
| Open | bool | false | Opens or closes the dropdown. |
| OpenOnHover | bool | false | Opens and closes the menu when the user hovers over the trigger button. |
| PanelPlacement | DropdownPlacement | DropdownPlacement.BottomStart | The placement of the dropdown menu in reference to the trigger. The menu will shift to a more optimal location if the preferred placement doesn't have enough room. |
| ShowTriggerCaret | bool | true | Show the caret arrow indicating a dropdown action. Defaults to true. |
| StayOpenOnSelect | bool | false | By default, the dropdown is closed when an item is selected. This attribute will keep it open instead. Useful for dropdowns that allow for multiple interactions. |
| TriggerButtonAppearance | ButtonAppearance | ButtonAppearance.Accent | The trigger button's visual appearance. |
| TriggerButtonContent | RenderFragment |  | Text to display on the trigger button |
| TriggerButtonVariant | ButtonVariant | ButtonVariant.Inherit | The trigger button's theme variant. Defaults to neutral if not within another element with a variant. |

### Events
| Event Name  | Description                              |
|-------------|------------------------------------------|
| ItemSelected (string)  | Emitted when a dropdown item is selected. Provides the dropdown value. |

### Examples

#### Basic Usage
```HTML+Razor
<WADropdown>
    <TriggerButtonContent>
        Options
    </TriggerButtonContent>
    <DropdownItems>
        <WADropdownItem>Option 1</WADropdownItem>
        <WADropdownItem>Option 2</WADropdownItem>
        <WADropdownItem>Option 3</WADropdownItem>
    </DropdownItems>
</WADropdown>
```

#### Add an icon to the trigger button
```HTML+Razor
<WADropdown TriggerButtonAppearance="ButtonAppearance.Outlined" TriggerButtonVariant="ButtonVariant.Brand">
    <TriggerButtonContent>
        <WAIcon Slot="start" IconName="gear" />
    </TriggerButtonContent>
    <DropdownItems>
        <WADropdownItem>Option 1</WADropdownItem>
        <WADropdownItem>Option 2</WADropdownItem>
        <WADropdownItem>Option 3</WADropdownItem>
    </DropdownItems>
</WADropdown>

```
<img width="280" height="189" alt="image" src="https://github.com/user-attachments/assets/70ab8fe0-a026-4521-998e-5eec2d93801b" />
