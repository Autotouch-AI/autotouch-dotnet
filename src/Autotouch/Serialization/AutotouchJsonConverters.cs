using System.Text.Json;
using System.Text.Json.Serialization;

namespace Autotouch;

internal static class AutotouchJsonSerializerOptions
{
    public static readonly JsonSerializerOptions Default = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };
}

internal sealed class FlexibleStringConverter : JsonConverter<string?>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return null;
            case JsonTokenType.String:
                return reader.GetString();
            case JsonTokenType.Number:
                using (var doc = JsonDocument.ParseValue(ref reader))
                {
                    return doc.RootElement.GetRawText();
                }
            case JsonTokenType.True:
                return "true";
            case JsonTokenType.False:
                return "false";
            default:
                throw new JsonException($"Unexpected token {reader.TokenType} when parsing string value.");
        }
    }

    public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
    {
        if (value is null)
        {
            writer.WriteNullValue();
        }
        else
        {
            writer.WriteStringValue(value);
        }
    }
}

internal sealed class EmailAddressConverter : JsonConverter<EmailAddress>
{
    public override EmailAddress Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return new EmailAddress { Address = reader.GetString() };
        }

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected string or object for EmailAddress, got {reader.TokenType}.");
        }

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        return new EmailAddress
        {
            Address = ReadOptionalString(root, "address"),
            Email = ReadOptionalString(root, "email"),
            Type = ReadOptionalString(root, "type"),
            Status = ReadOptionalString(root, "status"),
            IsPrimary = ReadOptionalBool(root, "is_primary"),
            Primary = ReadOptionalBool(root, "primary"),
            Verified = ReadOptionalBool(root, "verified"),
        };
    }

    public override void Write(Utf8JsonWriter writer, EmailAddress value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        WriteOptionalString(writer, "address", value.Address);
        WriteOptionalString(writer, "email", value.Email);
        WriteOptionalString(writer, "type", value.Type);
        WriteOptionalString(writer, "status", value.Status);
        WriteOptionalBool(writer, "is_primary", value.IsPrimary);
        WriteOptionalBool(writer, "primary", value.Primary);
        WriteOptionalBool(writer, "verified", value.Verified);
        writer.WriteEndObject();
    }

    private static string? ReadOptionalString(JsonElement root, string name)
    {
        if (root.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
        {
            return prop.GetString();
        }

        return null;
    }

    private static bool? ReadOptionalBool(JsonElement root, string name)
    {
        if (root.TryGetProperty(name, out var prop) && prop.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return prop.GetBoolean();
        }

        return null;
    }

    private static void WriteOptionalString(Utf8JsonWriter writer, string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            writer.WriteString(name, value);
        }
    }

    private static void WriteOptionalBool(Utf8JsonWriter writer, string name, bool? value)
    {
        if (value.HasValue)
        {
            writer.WriteBoolean(name, value.Value);
        }
    }
}

internal sealed class PhoneNumberConverter : JsonConverter<PhoneNumber>
{
    public override PhoneNumber Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            return new PhoneNumber { Number = reader.GetString() };
        }

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException($"Expected string or object for PhoneNumber, got {reader.TokenType}.");
        }

        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        return new PhoneNumber
        {
            Number = ReadOptionalString(root, "number"),
            Phone = ReadOptionalString(root, "phone"),
            Type = ReadOptionalString(root, "type"),
            Status = ReadOptionalString(root, "status"),
            IsPrimary = ReadOptionalBool(root, "is_primary"),
            Primary = ReadOptionalBool(root, "primary"),
        };
    }

    public override void Write(Utf8JsonWriter writer, PhoneNumber value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        WriteOptionalString(writer, "number", value.Number);
        WriteOptionalString(writer, "phone", value.Phone);
        WriteOptionalString(writer, "type", value.Type);
        WriteOptionalString(writer, "status", value.Status);
        WriteOptionalBool(writer, "is_primary", value.IsPrimary);
        WriteOptionalBool(writer, "primary", value.Primary);
        writer.WriteEndObject();
    }

    private static string? ReadOptionalString(JsonElement root, string name)
    {
        if (root.TryGetProperty(name, out var prop) && prop.ValueKind == JsonValueKind.String)
        {
            return prop.GetString();
        }

        return null;
    }

    private static bool? ReadOptionalBool(JsonElement root, string name)
    {
        if (root.TryGetProperty(name, out var prop) && prop.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            return prop.GetBoolean();
        }

        return null;
    }

    private static void WriteOptionalString(Utf8JsonWriter writer, string name, string? value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            writer.WriteString(name, value);
        }
    }

    private static void WriteOptionalBool(Utf8JsonWriter writer, string name, bool? value)
    {
        if (value.HasValue)
        {
            writer.WriteBoolean(name, value.Value);
        }
    }
}
