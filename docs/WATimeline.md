# WATimeline
## WebAwesomeBlazor.Components.WATimeline

```HTML+Razor
<WATimeline>
	<WATimelineItem>Item 1</WATimelineItem>
	<WATimelineItem>Item 2</WATimelineItem>
</WATimeline>
```

### Description
Timelines lay out a chronological list of events, such as an order history, activity feed, or changelog.

[Web Awesome docs](https://webawesome.com/docs/components/timeline/)

### Properties
| Property | Type   | Default | Description                              |
|----------|--------|---------|------------------------------------------|
| Label | string |  | A label that describes the timeline to assistive devices. Especially useful when more than one is on the page. |
| MarkerAlignment | TimelineMarkerAlignment | `TimelineMarkerAlignment.Start` | Where the marker sits along its item. start lines it up with the first line of text. center centers it on the item's full height and runs the connector behind it as one line, which suits cards. Only applies while the timeline is laid out as a column. |
| MarkerPlacement | TimelineMarkerPlacement | `TimelineMarkerPlacement.Start` | Which side of each item's content the marker sits on. start puts the marker before the content and end puts it after. `Alternate` switches sides on every other item, so the rail runs down the middle. An alternating timeline narrower than 30em lays every item out like start until it has room. Only applies while the timeline is laid out as a column.|
| Orientation | TimelineOrientation | `TimelineOrientation.Vertical` | The timeline's layout direction. `Auto` lays the items out in a row when there's room and in a column when the timeline is too narrow. 

### Examples

#### Basic usage
```HTML+Razor
<WATimeline>
	<WATimelineItem>Item 1</WATimelineItem>
	<WATimelineItem>Item 2</WATimelineItem>
    <WATimelineItem>Item 2</WATimelineItem>
</WATimeline>
```

#### With opposite content and variant
```HTML+Razor
<WATimeline Label="Order history">
    <WATimelineItem>
        <OppositeContent>
            <WARelativeTime DateTimeValue="@DateTime.Now.AddDays(-3)" />
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Order placed</span>
            <p>We received your order and will begin processing it shortly.</p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem>
        <OppositeContent>
            <WARelativeTime DateTimeValue="@DateTime.Now.AddDays(-2)" />
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Order shipped</span>
            <p>
                Your package left the warehouse and is on its way.
                </p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem Variant="TimelineItemVariant.Brand">
        <OppositeContent>
            <WARelativeTime DateTimeValue="@DateTime.Now.AddDays(-1)" />
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Out for delivery</span>
            <p>Your package is on the truck and should arrive today.</p>
        </ChildContent>
    </WATimelineItem>
</WATimeline>
```

#### Horizontal with icons
```HTML+Razor
<WATimeline class="timeline-space-race" Orientation="TimelineOrientation.Horizontal">
    <WATimelineItem IconName="satellite-dish">
        <OppositeContent>
            04 Oct 1957
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Sputnik 1</span>
            <p>First artificial satellite.</p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem IconName="user-astronaut">
        <OppositeContent>
            12 Apr 1961
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Vostok 1</span>
            <p>First human in orbit.</p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem IconName="moon">
        <OppositeContent>
            20 Jul 1969
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Apollo 11</span>
            <p>First crewed lunar landing.</p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem IconName="shuttle-space">
        <OppositeContent>
            <span>12 Apr 1981</span>
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Columbia</span>
            <p>First reusable orbiter flies.</p>
        </ChildContent>
    </WATimelineItem>
    <WATimelineItem IconName="satellite">
        <OppositeContent>
            <span>20 Nov 1998</span>
        </OppositeContent>
        <ChildContent>
            <span class="wa-heading-m">Zarya</span>
            <p>First ISS module.</p>
        </ChildContent>
    </WATimelineItem>
</WATimeline>
```