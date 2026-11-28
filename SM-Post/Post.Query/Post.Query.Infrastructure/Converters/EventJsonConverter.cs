using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using CQRS.Core.Events;
using Post.Common.Events;
using System.Text.Json.Serialization;

namespace Post.Query.Infrastructure.Converters
{
    public class EventJsonConverter : JsonConverter<BaseEvent>
    {
        public override bool CanConvert(Type typeToConvert)
        {
            return typeToConvert.IsAssignableFrom(typeof(BaseEvent));
        }
        private static readonly Dictionary<string, Type> EventTypes = new()
        {
            [nameof(PostCreatedEvent)] = typeof(PostCreatedEvent),
            [nameof(MessageUpdatedEvent)] = typeof(MessageUpdatedEvent),
            [nameof(PostLikedEvent)] = typeof(PostLikedEvent),
            [nameof(PostRemovedEvent)] = typeof(PostRemovedEvent),
            [nameof(CommentAddedEvent)] = typeof(CommentAddedEvent),
            [nameof(CommentUpdatedEvent)] = typeof(CommentUpdatedEvent),
            [nameof(CommentRemovedEvent)] = typeof(CommentRemovedEvent),
        };
        public override BaseEvent? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (!JsonDocument.TryParseValue(ref reader, out var doc))
            {
                throw new JsonException($"Failed to parse {nameof(JsonDocument)}!");
            }

            if (!doc.RootElement.TryGetProperty("Type", out var type))
            {
                throw new JsonException("Could not detect the Type discriminator property!");
            }

            var typeDiscriminator = type.GetString();
            var json = doc.RootElement.GetRawText();

            if (typeDiscriminator is null || !EventTypes.TryGetValue(typeDiscriminator, out var eventType))
                throw new JsonException($"{typeDiscriminator} is not supported yet!");

            return JsonSerializer.Deserialize(json, eventType, options) as BaseEvent;
        }

        public override void Write(Utf8JsonWriter writer, BaseEvent value, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }
    }
}