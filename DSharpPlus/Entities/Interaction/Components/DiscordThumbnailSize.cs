namespace DSharpPlus.Entities;

/// <summary>
/// Specifies the size of a <see cref="DiscordThumbnailComponent"/>.
/// </summary>
public enum DiscordThumbnailSize
{
    /// <summary>
    /// Large on large monitors, smaller on smaller monitors.
    /// </summary>
    LargeResponsive = 0,

    /// <summary>
    /// Large on all monitors
    /// </summary>
    LargeForce,

    /// <summary>
    /// Medium on large monitors, smaller on smaller monitors.
    /// </summary>
    MediumResponsive,

    /// <summary>
    /// Medium on all monitors.
    /// </summary>
    MediumForce,

    /// <summary>
    /// Small in size on all monitors.
    /// </summary>
    Small
}
