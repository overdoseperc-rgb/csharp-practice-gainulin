namespace TextQuest.Core;

public static class GraphValidator
{
    public static IReadOnlyList<string> Validate(Quest quest)
    {
        var errors = new List<string>();
        var next = quest.Scenes.Keys.ToDictionary(id => id, _ => new List<string>());
        var previous = quest.Scenes.Keys.ToDictionary(id => id, _ => new List<string>());
        var endings = new List<string>();

        foreach (var scene in quest.Scenes.Values)
        {
            if (scene.Ending)
                endings.Add(scene.Id);
            foreach (var choice in scene.Choices)
            {
                if (!quest.Scenes.ContainsKey(choice.To))
                {
                    errors.Add($"Сцена {scene.Id}, действие {choice.Id} ведёт в неизвестную сцену {choice.To}.");
                    continue;
                }

                next[scene.Id].Add(choice.To);
                previous[choice.To].Add(scene.Id);
            }
        }

        var reachable = Traverse([quest.Start], next);
        // По обратным рёбрам из всех финалов находим сцены, где игру можно закончить.
        var canFinish = Traverse(endings, previous);
        foreach (string id in quest.Scenes.Keys)
        {
            if (!reachable.Contains(id))
                errors.Add($"Сцена {id} недостижима со старта.");
            if (!canFinish.Contains(id))
                errors.Add($"Из сцены {id} нет пути к финалу.");
        }
        return errors;
    }

    private static HashSet<string> Traverse(IEnumerable<string> starts, Dictionary<string, List<string>> edges)
    {
        var visited = new HashSet<string>(starts);
        var queue = new Queue<string>(visited);
        while (queue.TryDequeue(out var current))
        {
            foreach (var target in edges[current])
            {
                if (visited.Add(target))
                    queue.Enqueue(target);
            }
        }
        return visited;
    }
}
