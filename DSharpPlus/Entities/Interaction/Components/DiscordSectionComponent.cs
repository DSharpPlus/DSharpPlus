using System.Collections.Generic;

using Newtonsoft.Json;

namespace DSharpPlus.Entities;

/// <summary>
/// A section for components (as of now, just text) and an accessory on the side.
/// </summary>
public class DiscordSectionComponent : DiscordComponent
{
    
    /// <summary>
    /// Gets the trailing accessory for this section.
    ///</summary>
    /// <remarks>
    /// The (trailing) accessory is placed in the top right of a section, and text reflows below it.
    /// </remarks>
    [JsonProperty("trailing_accessory", NullValueHandling = NullValueHandling.Ignore)]
    public DiscordComponent? Accessory { get; internal set; }

    /// <summary>
    /// Gets the leading accessory for this section.
    ///</summary>
    /// <remarks>
    /// The leading accessory is placed in the top right of a section, and text reflows below it.
    /// </remarks>
    [JsonProperty("leading_accessory", NullValueHandling = NullValueHandling.Ignore)]
    public DiscordComponent? LeadingAccessory { get; internal set;}
    
    /// <summary>
    /// Gets the components for this section.
    /// As of now, this is only text components, but may allow for more components in the future.
    /// </summary>
    /// <remarks>This is a Discord limitation.</remarks>
    [JsonProperty("components", NullValueHandling = NullValueHandling.Ignore)]
    public IReadOnlyList<DiscordComponent> Components { get; internal set; }

    /// <inheritdoc cref="DiscordSectionComponent(IReadOnlyList{DiscordComponent}, DiscordComponent, DiscordComponent)"/>
    public DiscordSectionComponent(DiscordComponent textDisplayComponent, DiscordComponent? trailingAccessory = null, DiscordComponent? leadingAccessory = null)
        : this([textDisplayComponent], trailingAccessory, leadingAccessory)
    {
    }

    /// <summary>
    /// Constructs a new <see cref="DiscordSectionComponent"/>
    /// </summary>
    /// <param name="text">The text for this section.</param>
    /// <param name="trailingAccessory">The accessory for this section.</param>
    /// <param name="leadingAccessory"> The leading accessory to this section.</param>
    public DiscordSectionComponent(string text, DiscordComponent? trailingAccessory = null, DiscordComponent? leadingAccessory = null) 
        : this(new DiscordTextDisplayComponent(text), trailingAccessory, leadingAccessory)
    {
    }

    /// <summary>
    /// Constructs a new section component.
    /// </summary>
    /// <param name="sections">The sections (generally text) that this section contains.</param>
    /// <param name="trailingAccessory"> The accessory to this section.</param>
    /// <param name="leadingAccessory"> The leading accessory to this section.</param>
    public DiscordSectionComponent(IReadOnlyList<DiscordComponent> sections, DiscordComponent? trailingAccessory = null, DiscordComponent? leadingAccessory = null)
        : this()
    {
        this.Accessory = trailingAccessory;
        this.LeadingAccessory = leadingAccessory;
        this.Components = sections;
    }
    
    internal DiscordSectionComponent() => this.Type = DiscordComponentType.Section;
}
