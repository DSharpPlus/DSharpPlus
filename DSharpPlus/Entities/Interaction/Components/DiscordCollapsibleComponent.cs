using System.Collections.Generic;

using Newtonsoft.Json;

namespace DSharpPlus.Entities;

/// <summary>
/// Represents a list of collapsible subsections.
/// </summary>
public sealed class DiscordCollapsibleComponent : DiscordComponent
{
    /// <summary>
    /// The individual collapsible items held by this component.
    /// </summary>
    [JsonProperty("items")]
    public IReadOnlyList<DiscordCollapsibleItem> Items { get; internal set; }

    internal DiscordCollapsibleComponent()
        => this.Type = DiscordComponentType.Collapsible;

    /// <summary>
    /// Creates a new collapsible component.
    /// </summary>
    /// <param name="items">The collapsible items for this component.</param>
    /// <param name="id">A numeric ID for this component.</param>
    public DiscordCollapsibleComponent(IReadOnlyList<DiscordCollapsibleItem> items, int id = 0)
        : this()
    {
        this.Items = items;
        this.Id = id;
    }
}
