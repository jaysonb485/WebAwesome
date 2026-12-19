# WAAmbiance
## WebAwesomeBlazor.Components.WAAmbiance

```HTML+Razor
<WAAmbiance>
	<img src="https://picsum.photos/200/300" />
</WAAmbiance>
```

### Description
Ambiance pulls a color palette from the image inside it and shares the colors with its content as CSS custom properties. Use it to color a music player, product card, or profile header to match its image.

[Web Awesome docs](https://webawesome.com/docs/components/ambiance/)

### Properties
| Property | Type   | Default | Description                              |
|----------|--------|---------|------------------------------------------|
| RecolorBrand | bool | `false` | Set to brand to recolor brand components, focus rings, links, and form controls inside with the image's accent color. Takes effect once colors are available. |
| LoadError | EventCallback |  | Emitted when the image fails to load or its pixels can't be read |
| PaletteLoaded | EventCallback |  |  Emitted each time colors are extracted from the image. |

### Methods
| Method      | Parameters       | Description                              |
|-------------|------------------|------------------------------------------|
| GetAccentPaletteAsync  |   | Get the accent color as an AmbiancePallete object. Null until colors are available.      |
| GetDarkestPaletteAsync  |   | Get the darkest color as an AmbiancePallete object. Null until colors are available.      |
| GetLightestPaletteAsync  |   | Get the lightest color as an AmbiancePallete object. Null until colors are available.      |
| GetPaletteAsync  |   | Get up to five extracted colors, most common first as an array of AmbiancePallete objects.      |

#### AmbiancePallete
| Property | Type   | Default | Description                              |
|----------|--------|---------|------------------------------------------|
| Color | string | | The color as a hex value |
| OnColor | string | | Black or white as a hex value, whichever has more contrast with color |
| Proportion | decimal | How much of the image the color covers, from 0 to 1 |

### Examples

#### Recolor brand components
```HTML+Razor
<div class="wa-grid ambiance-recolor">
<WAAmbiance RecolorBrand="true">
    <WACard>
        <CardMedia>
            <div class="wa-frame:landscape">
                <img src="https://images.unsplash.com/photo-1590872000386-4348c6393115?auto=format&fit=crop&w=600&q=80"
                     alt="An orange poppy against a blue sky"
                     crossorigin="anonymous" />
            </div>
        </CardMedia>

        <CardBody>
            <div class="wa-stack">
                <div class="wa-cluster wa-gap-xs">
                    <span class="wa-heading-m">Poppy Seeds</span>
                    <wa-badge appearance="filled-outlined" pill>New</wa-badge>
                </div>
                <wa-callout>Blooms by summer.</wa-callout>
                <wa-switch checked>Restock alerts</wa-switch>
            </div>
        </CardBody>
        <CardFooter>
            <div class="wa-stack wa-align-items-start">
                <wa-button variant="brand">Add to Cart</wa-button>
                <a href="https://example.com/">Growing guide</a>
            </div>

        </CardFooter>
    </WACard>
</WAAmbiance>
    <WAAmbiance RecolorBrand="true">
        <WACard>
            <CardMedia>
                <div class="wa-frame:landscape">
                    <img src="https://images.unsplash.com/photo-1563601841845-74a0a8ab7c8a?auto=format&fit=crop&w=600&q=80"
                         alt="A white daisy against a magenta background"
                         crossorigin="anonymous" />
                </div>
            </CardMedia>

            <CardBody>
                <div class="wa-stack">
                    <div class="wa-cluster wa-gap-xs">
                        <span class="wa-heading-m">Daisy Seeds</span>
                        <wa-badge appearance="filled-outlined" pill>New</wa-badge>
                    </div>
                    <wa-callout>Blooms by summer.</wa-callout>
                    <wa-switch checked>Restock alerts</wa-switch>
                </div>
            </CardBody>
            <CardFooter>
                <div class="wa-stack wa-align-items-start">
                    <wa-button variant="brand">Add to Cart</wa-button>
                    <a href="https://example.com/">Growing guide</a>
                </div>

            </CardFooter>
        </WACard>
    </WAAmbiance>
</div>
<style>
    .ambiance-recolor {
        --min-column-size: 14rem;

        wa-card {
            block-size: 100%;
        }

            wa-card::part(body) {
                flex-grow: 1;
            }
    }
</style>
```

#### Get palette colours and show in table
```HTML+Razor
<WAAmbiance class="ambiance-overview wa-stack" @ref="ambiance" PaletteLoaded="GetPalettes">
    <div class="ambiance-overview-player wa-flank">
        <img src="https://images.unsplash.com/photo-1499002238440-d264edd596ec?auto=format&fit=crop&w=400&h=400&q=80"
             alt="Rows of purple lavender under an orange sunset"
             crossorigin="anonymous" />
        <div class="wa-stack wa-gap-s">
            <div class="wa-stack wa-gap-2xs">
                <span class="wa-body-s">Now Playing</span>
                <span class="wa-heading-2xl">Golden Hour</span>
                <span class="wa-body-m">Lavender Fields</span>
            </div>
            <wa-progress-bar value="42" label="Playback progress"></wa-progress-bar>
            <div class="wa-split wa-body-xs">
                <span>1:38</span>
                <span>3:54</span>
            </div>
        </div>
    </div>
    <div class="ambiance-overview-swatches">
        <div style="background: var(--ambiance-1)"></div>
        <div style="background: var(--ambiance-2)"></div>
        <div style="background: var(--ambiance-3)"></div>
        <div style="background: var(--ambiance-4)"></div>
        <div style="background: var(--ambiance-5)"></div>
        <div style="background: var(--ambiance-accent)"></div>
    </div>
</WAAmbiance>
<style>
    .ambiance-overview {
        .ambiance-overview-player {
            --flank-size: 10rem;
            gap: var(--wa-space-xl);
            padding: var(--wa-space-xl);
            border: var(--wa-border-width-s) var(--wa-border-style) color-mix(in oklab, var(--ambiance-on-2) 15%, transparent);
            border-radius: var(--wa-border-radius-l);
            background: radial-gradient( circle at 100% 0% in oklab, color-mix(in oklab, var(--ambiance-1) 25%, var(--ambiance-2)), transparent 65% ), radial-gradient( circle at 0% 100% in oklab, color-mix(in oklab, var(--ambiance-accent) 55%, var(--ambiance-2)), transparent 60% ), var(--ambiance-2);
            color: var(--ambiance-on-2);
            box-shadow: var(--wa-shadow-l);
        }

        img {
            min-inline-size: 0;
            aspect-ratio: 1;
            object-fit: cover;
            border-radius: var(--wa-border-radius-m);
            box-shadow: 0 var(--wa-space-xs) var(--wa-space-2xl) color-mix(in oklab, var(--ambiance-accent) 50%, transparent);
        }

        wa-progress-bar {
            --track-height: var(--wa-space-2xs);
            --track-color: color-mix(in oklab, var(--ambiance-on-2) 20%, transparent);
            --indicator-color: var(--ambiance-accent);
        }

        .ambiance-overview-swatches {
            display: grid;
            grid-template-columns: repeat(6, 1fr);
            gap: var(--wa-space-xs);

            div {
                block-size: var(--wa-space-3xl);
                border-radius: var(--wa-border-radius-m);
                box-shadow: inset 0 0 0 var(--wa-border-width-s) var(--wa-color-surface-border);
            }
        }
    }
</style>
<table>
    <thead>
        <tr>
            <th>Palette</th>
            <th>Color</th>
            <th>On Color</th>
            <th>Proportion</th>
        </tr>
    </thead>
    <tr>
        <td>Accent</td>
        <td>@accent.Color</td>
        <td>@accent.OnColor</td>
        <td>@(accent.Proportion.ToString("
    </tr>
    <tr><td>darkest</td><td>@darkest.Color</td></tr>
    <tr><td>lightest</td><td>@lightest.Color</td></tr>
</table>

@code
{
    AmbiancePalette accent { get; set; } = new();
    AmbiancePalette darkest { get; set; } = new();
    AmbiancePalette lightest { get; set; } = new();
    WAAmbiance ambiance { get; set; } = default!;

    
    async Task GetPalettes()
    {
        accent = await ambiance.GetAccentPaletteAsync();
        darkest = await ambiance.GetDarkestPaletteAsync();
        lightest = await ambiance.GetLightestPaletteAsync();
         
    }
}
```