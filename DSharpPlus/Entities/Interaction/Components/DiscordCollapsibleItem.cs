using System;
using System.Collections.Generic;

using Newtonsoft.Json;

namespace DSharpPlus.Entities;

/// <summary>
/// Represents an item within a <see cref="DiscordCollapsibleComponent"/>. 
/// </summary>
public sealed class DiscordCollapsibleItem
{
    /// <summary>
    /// The label of this collapsible item, up to 100 characters.
    /// </summary>
    [JsonProperty("label")]
    public string Label { get; init; }

    /// <summary>
    /// An optional description for this collapsible item, up to 100 characters.
    /// </summary>
    [JsonProperty("description", NullValueHandling = NullValueHandling.Ignore)]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether the item is expanded by default. Defaults to false.
    /// </summary>
    [JsonProperty("expanded", DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool? Expand { get; init; }

    /// <summary>
    /// The components to show when this item is expanded, up to 10 components.
    /// </summary>
    [JsonProperty("components")]
    public IReadOnlyList<DiscordComponent> Components { get; init; }

    /// <summary>
    /// Creates a new instance of this type.
    /// </summary>
    /// <param name="label">The label of this collapsible item, up to 100 characters.</param>
    /// <param name="components">The components to show when this item is expanded, up to 10.</param>
    /// <param name="description">An optional description for this collapsible item, up to 100 characters.</param>
    /// <param name="expand">Indicates whether to expand this item by default. Defaults to false.</param>
    public DiscordCollapsibleItem(string label, IReadOnlyList<DiscordComponent> components, string? description, bool? expand)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label, nameof(label));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(label.Length, 100, nameof(label));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(description?.Length ?? 0, 100, nameof(description));
        ArgumentOutOfRangeException.ThrowIfGreaterThan(components.Count, 10, nameof(components));

        this.Label = label;
        this.Components = components;
        this.Description = description;
        this.Expand = expand;
    }
}
