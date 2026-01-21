using MuzoCRM.Domain.Models;

namespace MuzoCRM.Telegram.Formatters;

internal static class CargoTelegramFormatter
{
    public static string Format(Cargo cargo)
    {
        var status = cargo.IsActive ? "🟢 Активний" : "🔴 Неактивний";

        return $"""
                Номер вантажу #{cargo.Id}, {cargo.DirectionForward}
                ({cargo.AvailableFrom:dd.MM.yyyy} - {cargo.AvailableTo:dd.MM.yyyy})
                {cargo.FromLocation} ➝ {cargo.ToLocation}
                📦 *{cargo.Description}*
                ⚖️ Вага: {cargo.WeightKg} кг
                📐 Габарити: {cargo.Dimensions ?? "—"}
                📝 Примітки: {cargo.Notes ?? "—"}
                💰 Ціна: {cargo.Price} {cargo.Currency}

                📌 Статус: *{status}*
                """;
    }
}