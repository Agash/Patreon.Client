using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// A person on Patreon. Patreon hides the name, the pictures and the addresses of members who ask for it. An attribute
/// is null when it was not asked for or Patreon has no value.
/// </summary>
public sealed class UserAttributes
{
    /// <summary>Gets the full name.</summary>
    [JsonPropertyName("full_name")]
    public string? FullName { get; init; }

    /// <summary>Gets the first name.</summary>
    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    /// <summary>Gets the last name.</summary>
    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    /// <summary>Gets the email address. Needs an email scope and is only returned when asked for by name.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>Gets a value indicating whether the email address is confirmed.</summary>
    [JsonPropertyName("is_email_verified")]
    public bool? IsEmailVerified { get; init; }

    /// <summary>Gets what the person wrote about themself.</summary>
    [JsonPropertyName("about")]
    public string? About { get; init; }

    /// <summary>Gets when the account was created.</summary>
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>Gets the profile's address.</summary>
    [JsonPropertyName("url")]
    public Uri? Url { get; init; }

    /// <summary>Gets the profile picture's address, 400 pixels wide.</summary>
    [JsonPropertyName("image_url")]
    public Uri? ImageUrl { get; init; }

    /// <summary>Gets the small profile picture's address, 100 pixels wide.</summary>
    [JsonPropertyName("thumb_url")]
    public Uri? ThumbUrl { get; init; }

    /// <summary>Gets a value indicating whether the person has an active campaign.</summary>
    [JsonPropertyName("is_creator")]
    public bool? IsCreator { get; init; }

    /// <summary>Gets a value indicating whether the person may see adult content.</summary>
    [JsonPropertyName("can_see_nsfw")]
    public bool? CanSeeNsfw { get; init; }

    /// <summary>Gets a value indicating whether the person hides whom they support.</summary>
    [JsonPropertyName("hide_pledges")]
    public bool? HidePledges { get; init; }

    /// <summary>Gets how many posts the person likes.</summary>
    [JsonPropertyName("like_count")]
    public int? LikeCount { get; init; }

    /// <summary>Gets the linked accounts by service, for example <c>discord</c>; null for a service without one.</summary>
    [JsonPropertyName("social_connections")]
    public IReadOnlyDictionary<string, SocialConnection?>? SocialConnections { get; init; }
}
