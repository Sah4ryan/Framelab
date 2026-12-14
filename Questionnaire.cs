using System.Net.Mail;

namespace FrameLab;

internal sealed record Questionnaire(
    string Name, string Email, string Topic, DateTime Day, int Participants,
    string Experience, bool StudioCamera, bool Tripod, bool Reflector, string Notes)
{
    public static bool ValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Any(char.IsLetter);

    public static bool ValidEmail(string? input)
    {
        var address = input?.Trim();
        if (string.IsNullOrEmpty(address) || address.Any(char.IsWhiteSpace))
            return false;

        return MailAddress.TryCreate(address, out var mail)
            && mail.Address == address
            && mail.Host.Contains('.')
            && !mail.Host.EndsWith('.');
    }

    public string Summary()
    {
        var gear = new List<string>();
        if (Tripod) gear.Add("штатив");
        if (Reflector) gear.Add("отражатель");

        var equipment = gear.Count == 0 ? "не требуется" : string.Join(", ", gear);
        var camera = StudioCamera ? "студийная" : "своя";
        var wishes = string.IsNullOrWhiteSpace(Notes) ? "нет" : Notes.Trim();

        return string.Join("\n",
            Name.Trim(), Email.Trim(), "",
            Topic, $"Дата - {Day:dd.MM.yyyy}",
            $"Участников - {Participants}",
            $"Опыт - {Experience.ToLowerInvariant()}",
            $"Камера - {camera}",
            $"Дополнительно - {equipment}", "",
            $"Пожелания - {wishes}");
    }
}
