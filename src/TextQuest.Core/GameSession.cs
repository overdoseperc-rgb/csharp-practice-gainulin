namespace TextQuest.Core;

public sealed class GameSession;
public sealed record Turn(string From, string ChoiceId, string To, int HpAfter);
public enum GameStatus { Playing, Completed, Dead }
