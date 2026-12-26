using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>
/// A member's postal address. Needs the <c>campaigns.members.address</c> scope. An attribute is null when it was not
/// asked for or Patreon has no value.
/// </summary>
public sealed class AddressAttributes
{
    /// <summary>Gets the recipient's full name.</summary>
    [JsonPropertyName("addressee")]
    public string? Addressee { get; init; }

    /// <summary>Gets the first line of the street address.</summary>
    [JsonPropertyName("line_1")]
    public string? Line1 { get; init; }

    /// <summary>Gets the second line of the street address.</summary>
    [JsonPropertyName("line_2")]
    public string? Line2 { get; init; }

    /// <summary>Gets the city.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Gets the state or province.</summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>Gets the postal code.</summary>
    [JsonPropertyName("postal_code")]
    public string? PostalCode { get; init; }

    /// <summary>Gets the country.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>Gets the phone number, which only addresses outside the United States have.</summary>
    [JsonPropertyName("phone_number")]
    public string? PhoneNumber { get; init; }

    /// <summary>Gets when the address was first entered.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }
}
