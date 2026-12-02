using System;

namespace DSharpPlus.Entities;

/// <summary>
/// Represents additional flags applied to a channel.
/// </summary>
[Flags]
public enum DiscordChannelFlags
{
    /// <summary>
    /// The channel is pinned.
    /// </summary>
    Pinned = 1 << 1,

    /// <summary>
    /// The [forum] channel requires tags to be applied.
    /// </summary>
    RequiresTag = 1 << 4,

    /// <summary>
    /// Indicates whether to hide the options to download media sent in this channel. This is only available for media channels.
    /// </summary>
    HideMediaDownloadOptions = 1 << 15,

    /// <summary>
    /// Indicates that this channel's metadata has been obfuscated because the channel is invisible to the current user.
    /// </summary>
    ChannelObfuscated = 1 << 17,

    /// <summary>
    /// Indicates that this channel is a spoiler channel.
    /// </summary>
    IsSpoilerChannel = 1 << 21
}
