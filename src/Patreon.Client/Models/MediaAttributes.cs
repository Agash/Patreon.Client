using System.Text.Json;
using System.Text.Json.Serialization;

namespace Patreon.Client.Models;

/// <summary>An uploaded file. An attribute is null when it was not asked for or Patreon has no value.</summary>
public sealed class MediaAttributes
{
    /// <summary>Gets the file's name.</summary>
    [JsonPropertyName("file_name")]
    public string? FileName { get; init; }

    /// <summary>Gets the file's size.</summary>
    [JsonPropertyName("size_bytes")]
    public long? SizeBytes { get; init; }

    /// <summary>Gets the file's media type.</summary>
    [JsonPropertyName("mimetype")]
    public string? Mimetype { get; init; }

    /// <summary>Gets how far Patreon has processed the file.</summary>
    [JsonPropertyName("state")]
    public string? State { get; init; }

    /// <summary>Gets the kind of resource the file belongs to.</summary>
    [JsonPropertyName("owner_type")]
    public string? OwnerType { get; init; }

    /// <summary>Gets the id of the resource the file belongs to.</summary>
    [JsonPropertyName("owner_id")]
    public string? OwnerId { get; init; }

    /// <summary>Gets what the file is to that resource.</summary>
    [JsonPropertyName("owner_relationship")]
    public string? OwnerRelationship { get; init; }

    /// <summary>Gets when the file was created.</summary>
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>Gets the address to download the file from, valid for 24 hours.</summary>
    [JsonPropertyName("download_url")]
    public Uri? DownloadUrl { get; init; }

    /// <summary>Gets the addresses of the picture in several sizes, valid for two weeks.</summary>
    [JsonPropertyName("image_urls")]
    public IReadOnlyDictionary<string, Uri?>? ImageUrls { get; init; }

    /// <summary>Gets what is known about the file, for example its dimensions; its shape is not documented.</summary>
    [JsonPropertyName("metadata")]
    public JsonElement? Metadata { get; init; }

    /// <summary>Gets the address to upload the file to.</summary>
    [JsonPropertyName("upload_url")]
    public Uri? UploadUrl { get; init; }

    /// <summary>Gets the form fields the upload needs.</summary>
    [JsonPropertyName("upload_parameters")]
    public IReadOnlyDictionary<string, string?>? UploadParameters { get; init; }

    /// <summary>Gets when the upload address stops working.</summary>
    [JsonPropertyName("upload_expires_at")]
    public DateTimeOffset? UploadExpiresAt { get; init; }
}
