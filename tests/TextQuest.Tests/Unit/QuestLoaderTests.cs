using TextQuest.Core;
using static TextQuest.Tests.QuestFixture;

namespace TextQuest.Tests.Unit;

public class QuestLoaderTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void MissingId(string value)
    {
        var error = Assert.Throws<QuestFormatException>(() => Load(Minimal.Replace("walk", value)));
        Assert.Contains("id", error.Message);
    }

    [Fact]
    public void DuplicateScene()
    {
        var error = Assert.Throws<QuestFormatException>(() => Load(Minimal.Replace("street", "hall")));
        Assert.Contains("hall", error.Message);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("[]")]
    public void MalformedJson(string json) =>
        Assert.Throws<QuestFormatException>(() => Load(json));

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public void BadStartingHealth(int hp)
    {
        var error = Assert.Throws<QuestFormatException>(() => Load(Minimal.Replace("70", hp.ToString())));
        Assert.Contains("hp", error.Message);
    }

    [Theory]
    [InlineData("\"flags\":[]", "\"flags\":[\"x\",\"x\"]")]
    [InlineData("\"version\":1", "\"version\":0")]
    [InlineData("\"title\":\"Прогулка\"", "\"title\":null")]
    [InlineData("\"items\":[\"map\"]", "\"items\":[null]")]
    [InlineData("\"choices\":[]", "\"choices\":[null]")]
    [InlineData("\"scenes\":[", "\"scenes\":[null,")]
    [InlineData("\"hp\":70", "\"hp\":70,\"hp\":2")]
    [InlineData("\"choices\":[{", "\"choices\":[null,{")]
    [InlineData("\"items\":[\"map\"]", "\"items\":null")]
    [InlineData("\"choices\":[]", "\"choices\":null")]
    [InlineData("\"title\":\"Прогулка\",", "")]
    [InlineData("\"flags\":[]", "\"flag\":[]")]
    public void InvalidFields(string field, string replacement) =>
        Assert.Throws<QuestFormatException>(() => Load(Minimal.Replace(field, replacement)));

    [Fact]
    public void DuplicateChoiceWithinScene()
    {
        const string choice = """{"id":"go","text":"Выйти","to":"street"}""";
        var error = Assert.Throws<QuestFormatException>(() => Load(Minimal.Replace(choice, $"{choice},{choice}")));
        Assert.Contains("go", error.Message);
    }
}
