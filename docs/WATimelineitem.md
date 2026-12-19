# WATimelineItem
## WebAwesomeBlazor.Components.WATimelineItem

```HTML+Razor
<WATimeline>
	<WATimelineItem>Item 1</WATimelineItem>
	<WATimelineItem>Item 2</WATimelineItem>
</WATimeline>
```

### Description
Timeline items represent a single entry inside a [`<WATimeline>`](/docs/WATimeline.md), such as one event in an order history or activity feed.


[Web Awesome docs](https://webawesome.com/docs/components/timeline-item/)

### Properties
| Property | Type   | Default | Description                              |
|----------|--------|---------|------------------------------------------|
| Icon | WAIcon | | The icon to show inside the marker. Available names depend on the icon library being used. |
| IconName | string | | The icon to show inside the marker. Use this parameter instead of IconName when you want to specify the icon library and name. |
| OppositeContent | RenderFragment |  | Optional content shown on the opposite side of the rail from the main content, commonly a date or timestamp, such as a [`<WARelativeTime>`](/docs/WARelativeTime.md). |
| Variant | TimelineItemVariant | `TimelineItemVariant.Neutral` | Colors the item's marker. Neutral items keep a quiet marker, so a variant stands out against them. The color is cosmetic; pair it with an icon and a clear label when an entry needs to read as failed or flagged. |

