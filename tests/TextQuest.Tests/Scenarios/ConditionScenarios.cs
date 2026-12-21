using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Scenarios;

public class ConditionScenarios
{
    [Fact, Trait("Story", "US-04"), Trait("TestStory", "TS-07")]
    public void TS07_EvaluateCombinedRules()
    {
        const string json = """
            {
              "id":"station", "version":1, "title":"Студия", "start":"hall",
              "hp":2, "items":["key"], "flags":[],
              "scenes":[
                {"id":"hall", "text":"Холл", "choices":[
                  {"id":"take","text":"Взять ключ","to":"hall","when":{"not":{"item":"key"}}},
                  {"id":"open","text":"Войти","to":"studio","when":{"all":[{"item":"key"},{"minHp":2}]}}
                ]},
                {"id":"studio", "text":"Студия", "choices":[
                  {"id":"send","text":"Сигнал","to":"end","when":{"any":[{"flag":"powerOn"},{"item":"battery"}]}},
                  {"id":"back","text":"Назад","to":"hall"}
                ]},
                {"id":"end", "text":"Конец","ending":true,"choices":[]}
              ]
            }
            """;
        var hall = new GameSession(Load(json));
        string batteryStart = json.Replace("\"start\":\"hall\"", "\"start\":\"studio\"")
            .Replace("[\"key\"]", "[\"battery\"]");
        var studio = new GameSession(Load(batteryStart));

        var choices = hall.GetChoices();

        Assert.False(choices[0].Available);
        Assert.True(choices[1].Available);
        hall.Choose(2);
        Assert.Equal("studio", hall.SceneId);
        Assert.False(hall.GetChoices()[0].Available);
        Assert.Empty(studio.Flags);
        Assert.True(studio.GetChoices()[0].Available);
        studio.Choose(1);
        Assert.Equal("end", studio.SceneId);
    }

    [Fact, Trait("Story", "US-04"), Trait("TestStory", "TS-08")]
    public void TS08_DenyLockedDoor()
    {
        var session = new GameSession(Load(Demo("radio")));
        var door = session.GetChoices()[1];

        var error = Assert.Throws<ChoiceException>(() => session.Choose(2));

        Assert.Equal((2, "open", false), (door.Number, door.Id, door.Available));
        Assert.Contains("ключ", error.Message);
        Assert.Equal(door.BlockReason, error.Message);
        Assert.Equal("hall", session.SceneId);
        Assert.Equal(100, session.Hp);
        Assert.Empty(session.Items);
    }
}
