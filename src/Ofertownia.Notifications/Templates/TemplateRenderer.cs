using System.Globalization;
using System.Text.RegularExpressions;

namespace Ofertownia.Notifications.Templates;

/// <summary>
/// Fills <c>{{key}}</c> placeholders in the subject and body of a template. A placeholder without
/// a value is left as it is; values are inserted once and are not scanned for placeholders again.
/// </summary>
public sealed partial class TemplateRenderer
{
    public RenderedTemplate Render(EmailTemplate template, IReadOnlyDictionary<string, string> values) =>
        new(Fill(template.Subject, values), Fill(template.Body, values));

    /// <summary>Date and time as written in e-mails, e.g. <c>10.11.2026 11:05 UTC</c>.</summary>
    public static string FormatDateTime(DateTimeOffset value) =>
        value.UtcDateTime.ToString("dd.MM.yyyy HH:mm 'UTC'", CultureInfo.InvariantCulture);

    private static string Fill(string text, IReadOnlyDictionary<string, string> values) =>
        Placeholder().Replace(text, match =>
            values.TryGetValue(match.Groups["key"].Value, out var value) ? value : match.Value);

    [GeneratedRegex(@"\{\{(?<key>[A-Za-z][A-Za-z0-9]*)\}\}")]
    private static partial Regex Placeholder();
}

public sealed record RenderedTemplate(string Subject, string Body);
