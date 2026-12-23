using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TaskSprites
{
    private static readonly Dictionary<SingleTask, Sprite> cache = new Dictionary<SingleTask, Sprite>();

    public static Sprite Get(SingleTask task)
    {
        if (cache.TryGetValue(task, out var cached)) return cached;

        var name = FileName(task);
        var sprite = name != null ? Resources.Load<Sprite>($"Images/Tasks/{name}") : null;
        if (sprite == null) Debug.LogWarning($"[Tasks] Sprite mancante per {task} ({name})");
        else cache[task] = sprite;   // non cachare i fallimenti
        return sprite;
    }

    private static string FileName(SingleTask task) => task switch
    {
        SingleTask.CLOCK => "TaskOrologio",
        SingleTask.INVESTIGATION => "TaskInvestigazione",
        SingleTask.LOCK_RED => "TaskLucchettoDadoRosso",
        SingleTask.LOCK_YELLOW => "TaskLucchettoDadoGiallo",
        SingleTask.LOCK_GREEN => "TaskLucchettoDadoVerde",
        SingleTask.PARCHMENT => "TaskPergamena",
        SingleTask.SANITY => "TaskSanita",
        SingleTask.STAMINA => "TaskStamina",
        SingleTask.SKULL => "TaskTeschio",
        SingleTask.TENTACLES => "TaskTentacolo",
        _ => null,
    };
}
