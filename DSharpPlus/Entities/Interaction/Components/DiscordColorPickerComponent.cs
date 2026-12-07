using Newtonsoft.Json;

namespace DSharpPlus.Entities;

/// <summary>
/// Represents a color picker in a modal.
/// </summary>
public sealed class DiscordColorPickerComponent : DiscordComponent
{
    /// <summary>
    /// Indicates whether selecting a colour is required to submit the modal.
    /// </summary>
    [JsonProperty("required", NullValueHandling = NullValueHandling.Ignore)]
    public bool? IsRequired { get; internal set; }

    /// <summary>
    /// An optional default colour for this component.
    /// </summary>
    [JsonIgnore]
    public DiscordColor? DefaultValue => this.defaultValue.HasValue ? new(this.defaultValue!.Value) : null;

    // who could've thought that our colour serialization sucks? let's do it manually
    [JsonProperty("default", NullValueHandling = NullValueHandling.Ignore)]
    internal int? defaultValue { get; set; }

    // this is there for the modal submitted event because our entity modeling is too abysmal to understand that submitted components
    // are, actually, not the same type as sent components. you know how this goes by now.
    [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
    internal int? Value { get; set; }

    internal DiscordColorPickerComponent()
        => this.Type = DiscordComponentType.ColorPicker;

    /// <summary>
    /// Creates a new color picker component.
    /// </summary>
    /// <param name="customId">The custom ID for this component.</param>
    /// <param name="isRequired">Indicates whether responding to this component is required.</param>
    /// <param name="defaultValue">An optional default value for this component.</param>
    /// <param name="id">An optional numeric ID for this component.</param>
    public DiscordColorPickerComponent(string customId, bool? isRequired = null, DiscordColor? defaultValue = null, int id = 0)
        : this()
    {
        this.CustomId = customId;
        this.Id = id;
        this.IsRequired = isRequired;
        this.defaultValue = defaultValue?.Value;
    }
}
