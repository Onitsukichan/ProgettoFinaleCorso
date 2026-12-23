using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.UI;

public class RewardPenalityIconView : MonoBehaviour
{
    [SerializeField] private Image icon;

    public void Bind(RewardPenality penality)
    {
        icon.sprite = RewardPenalitySprites.Get(penality);
    }

}
public static class RewardPenalitySprites
{
    private static readonly Dictionary<RewardPenality, Sprite> cache = new Dictionary<RewardPenality, Sprite>();

    public static Sprite Get(RewardPenality rewardPenality)
    {
        if (cache.TryGetValue(rewardPenality, out var cached)) return cached;

        var name = FileName(rewardPenality);
        var sprite = name != null ? Resources.Load<Sprite>($"Images/Symbols/{name}") : null;
        if (sprite == null) Debug.LogWarning($"[Symbols] Sprite mancante per {rewardPenality} ({name})");

        cache[rewardPenality] = sprite;
        return sprite;
    }

    private static string FileName(RewardPenality task) => task switch
    {
        RewardPenality.COMMON_ITEM => "SimboloOggettoComune",
        RewardPenality.UNIQUE_ITEM => "SimboloOggettoUnico",
        RewardPenality.SPELL => "SimboloIncantesimo",
        RewardPenality.ALLY => "SimboloAlleato",
        RewardPenality.CLUE => "SimboloIndizioToken",
        RewardPenality.ELDER_SIGN => "SimboloElderSign",
        RewardPenality.DOOM => "SimboloDoom",
        RewardPenality.SANITY => "SimboloSanity",
        RewardPenality.STAMINA => "SimboloStamina",
        RewardPenality.MONSTER => "SimboloMostro",
        RewardPenality.GATE => "SimboloGateOltremondo",
        _ => null,
    };
}