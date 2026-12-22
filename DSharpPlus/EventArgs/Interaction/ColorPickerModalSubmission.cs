using DSharpPlus.Entities;

namespace DSharpPlus.EventArgs;

/// <summary>
/// Provides the result of a color picker submitted through a modal.
/// </summary>
public sealed class ColorPickerModalSubmission : IModalSubmission
{
    /// <inheritdoc/>
    public DiscordComponentType ComponentType => DiscordComponentType.ColorPicker;

    /// <inheritdoc/>
    public string CustomId { get; }

    /// <summary>
    /// The color selected by the user, or null if there was no default value and the user did not submit a value.
    /// </summary>
    public DiscordColor? Color { get; }

    internal ColorPickerModalSubmission(string customId, DiscordColor? color)
    {
        this.CustomId = customId;
        this.Color = color;
    }
}
