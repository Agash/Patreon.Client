using Patreon.Client.JsonApi;
using Patreon.Client.Models;

namespace Patreon.Client.Events;

/// <summary><c>posts:publish</c>, <c>posts:update</c> or <c>posts:delete</c>: a post was published, changed or deleted.</summary>
public sealed record PatreonPostWebhookEvent : PatreonWebhookEvent
{
    /// <summary>Gets the post's document as Patreon sent it.</summary>
    public required JsonApiDocument<PostAttributes> Document { get; init; }

    /// <summary>Gets the post's id.</summary>
    public string PostId => Document.Data.Id;

    /// <summary>Gets the post's attributes.</summary>
    public PostAttributes? Attributes => Document.Data.Attributes;
}
