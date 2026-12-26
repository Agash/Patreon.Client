using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>A creator's page. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class CampaignAttributes
{
    /// <summary>Gets the creator's or the page's name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Gets what the creator makes, as in "is creating ...".</summary>
    [JsonPropertyName("creation_name")]
    public string? CreationName { get; init; }

    /// <summary>Gets the page's introduction, as HTML.</summary>
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>Gets the pitch shown below the name.</summary>
    [JsonPropertyName("one_liner")]
    public string? OneLiner { get; init; }

    /// <summary>Gets the name in the page's address.</summary>
    [JsonPropertyName("vanity")]
    public string? Vanity { get; init; }

    /// <summary>Gets the page's address.</summary>
    [JsonPropertyName("url")]
    public Uri? Url { get; init; }

    /// <summary>Gets the checkout's address, relative to patreon.com.</summary>
    [JsonPropertyName("pledge_url")]
    public Uri? PledgeUrl { get; init; }

    /// <summary>Gets the banner's address.</summary>
    [JsonPropertyName("image_url")]
    public Uri? ImageUrl { get; init; }

    /// <summary>Gets the profile picture's address.</summary>
    [JsonPropertyName("image_small_url")]
    public Uri? ImageSmallUrl { get; init; }

    /// <summary>Gets the currency the campaign is charged in.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>Gets how many patrons the campaign has.</summary>
    [JsonPropertyName("patron_count")]
    public int? PatronCount { get; init; }

    /// <summary>Gets when the campaign was created.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets when the campaign was published.</summary>
    [JsonPropertyName("published_at")]
    public DateTimeOffset? PublishedAt { get; init; }

    /// <summary>Gets a value indicating whether patrons are charged each month.</summary>
    [JsonPropertyName("is_monthly")]
    public bool? IsMonthly { get; init; }

    /// <summary>Gets a value indicating whether new members are charged at once.</summary>
    [JsonPropertyName("is_charged_immediately")]
    public bool? IsChargedImmediately { get; init; }

    /// <summary>Gets a value indicating whether the campaign may stream on Patreon.</summary>
    [JsonPropertyName("is_eligible_for_live")]
    public bool? IsEligibleForLive { get; init; }

    /// <summary>Gets a value indicating whether the campaign has adult content.</summary>
    [JsonPropertyName("is_nsfw")]
    public bool? IsNsfw { get; init; }

    /// <summary>Gets a value indicating whether the page shows what the campaign earns.</summary>
    [JsonPropertyName("show_earnings")]
    public bool? ShowEarnings { get; init; }

    /// <summary>Gets what patrons are charged for, for example <c>month</c>.</summary>
    [JsonPropertyName("pay_per_name")]
    public string? PayPerName { get; init; }

    /// <summary>Gets the page's main video.</summary>
    [JsonPropertyName("main_video_url")]
    public Uri? MainVideoUrl { get; init; }

    /// <summary>Gets the HTML that embeds the main video.</summary>
    [JsonPropertyName("main_video_embed")]
    public string? MainVideoEmbed { get; init; }

    /// <summary>Gets the message new patrons get.</summary>
    [JsonPropertyName("thanks_msg")]
    public string? ThanksMsg { get; init; }

    /// <summary>Gets the video new patrons get.</summary>
    [JsonPropertyName("thanks_video_url")]
    public Uri? ThanksVideoUrl { get; init; }

    /// <summary>Gets the HTML that embeds that video.</summary>
    [JsonPropertyName("thanks_embed")]
    public string? ThanksEmbed { get; init; }

    /// <summary>Gets the linked Discord server.</summary>
    [JsonPropertyName("discord_server_id")]
    public string? DiscordServerId { get; init; }

    /// <summary>Gets the Google Analytics tracking id.</summary>
    [JsonPropertyName("google_analytics_id")]
    public string? GoogleAnalyticsId { get; init; }

    /// <summary>Gets a value indicating whether patrons get an RSS feed of the posts.</summary>
    [JsonPropertyName("has_rss")]
    public bool? HasRss { get; init; }

    /// <summary>Gets a value indicating whether patrons were told about the RSS feed.</summary>
    [JsonPropertyName("has_sent_rss_notify")]
    public bool? HasSentRssNotify { get; init; }

    /// <summary>Gets the RSS feed's title.</summary>
    [JsonPropertyName("rss_feed_title")]
    public string? RssFeedTitle { get; init; }

    /// <summary>Gets the RSS feed's cover.</summary>
    [JsonPropertyName("rss_artwork_url")]
    public Uri? RssArtworkUrl { get; init; }
}
