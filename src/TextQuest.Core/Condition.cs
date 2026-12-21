using System.Collections.Immutable;

namespace TextQuest.Core;

public sealed record Condition(string? Item = null, string? Flag = null, int? MinHp = null,
    Condition? Not = null, ImmutableArray<Condition>? All = null, ImmutableArray<Condition>? Any = null)
{
    internal void Validate(string path)
    {
        object?[] fields = [Item, Flag, MinHp, Not, All, Any];
        if (fields.Count(field => field is not null) != 1)
            throw new QuestFormatException($"{path} должен содержать одно условие.");

        if (Item is not null && string.IsNullOrWhiteSpace(Item))
            throw new QuestFormatException($"Пустое имя предмета в {path}.item.");
        if (Flag is not null && string.IsNullOrWhiteSpace(Flag))
            throw new QuestFormatException($"Пустой флаг в {path}.flag.");
        if (MinHp is < 0 or > 100)
            throw new QuestFormatException($"Порог {path}.minHp должен быть от 0 до 100.");

        Not?.Validate($"{path}.not");
        if ((All ?? Any) is { } group)
        {
            string groupPath = All.HasValue ? $"{path}.all" : $"{path}.any";
            if (group.IsEmpty)
                throw new QuestFormatException($"В {groupPath} нет условий.");
            for (int i = 0; i < group.Length; i++)
            {
                if (group[i] is null)
                    throw new QuestFormatException($"Пропущено условие {groupPath}[{i}].");
                group[i].Validate($"{groupPath}[{i}]");
            }
        }
    }

    // Одну и ту же причину отказа показываем в меню и при попытке сделать ход.
    internal string? BlockReason(GameSession session)
    {
        if (Item is not null)
            return session.Items.Contains(Item) ? null : $"Нужен предмет «{Item}».";
        if (Flag is not null)
            return session.Flags.Contains(Flag) ? null : $"Нужен флаг «{Flag}».";
        if (MinHp is int hp)
            return session.Hp >= hp ? null : $"Нужно не менее {hp} HP.";
        if (Not is not null)
        {
            if (Not.BlockReason(session) is not null)
                return null;
            return Not.Item is string item ? $"Предмет «{item}» уже есть." : "Действие уже недоступно.";
        }
        if (All is { } all)
        {
            foreach (var child in all)
                if (child.BlockReason(session) is string reason)
                    return reason;
            return null;
        }
        if (Any is { } any)
        {
            foreach (var child in any)
                if (child.BlockReason(session) is null)
                    return null;
            return "Не выполнено ни одно из условий действия.";
        }

        throw new InvalidOperationException("Неизвестный вид условия.");
    }
}
