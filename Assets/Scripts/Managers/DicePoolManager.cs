using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DicePoolManager : MonoBehaviour
{
    [SerializeField]
    private CameraManager cameraManager;
    public static DicePoolManager Instance { get => instance; private set => instance = value; }

    [SerializeField]
    private DiceGroup green = new DiceGroup { label = "Green", total = 6, inPool = true };
    [SerializeField]
    private DiceGroup red = new DiceGroup { label = "Red", total = 1 };
    [SerializeField]
    private DiceGroup yellow = new DiceGroup { label = "Yellow", total = 1 };

    [SerializeField]
    private DiceTray activeTray;
    public float throwForce = 3f;
    public float spinTorque = 2f;
    public float downwardBias = 0.5f;
    public float restTimeout = 10f;
    public float spawnRadius = 0.15f;   // metà del lato utile del vassoio
    public float spawnHeight = 0.4f;    // appena sopra il bordo, non 1.5
    private static DicePoolManager instance;

    public List<DiceFace> LastResults { get; } = new List<DiceFace>();
    public bool IsRolling { get; private set; }

    readonly List<GameObject> spawned = new List<GameObject>();

    public List<DieResult> Results { get; } = new List<DieResult>();

    [ContextMenu("Throw Dice")]
    public void ThrowDice()
    {
        if (IsRolling) { Debug.LogWarning("Tiro già in corso."); return; }
        StartCoroutine(RollRoutine());
    }
    void Awake()
    {
        // Se esiste già un'istanza diversa da questa, distruggi il duplicato
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
       
    }

    void OnDestroy()
    {
        // Evita che una Instance "morta" resti appesa
        if (Instance == this) Instance = null;
    }

    void CollectResults()
    {
        int i = 0;
        foreach (var go in spawned)
        {
            var reader = go.GetComponent<DiceReader>();
            var face = reader != null ? reader.ReadResult() : null;
            
            if (!face.HasValue) { Debug.LogError($"{go.name}: lettura fallita."); continue; }
            
            if (i < Results.Count)
            {
                var r = Results[i];
                // aggiorna la faccia solo se quel dado è stato ritirato
                if (r.state == DieState.AVAILABLE)
                    r.face = face.Value;
            }
            else
            {
                Results.Add(new DieResult { face = face.Value, state = DieState.AVAILABLE , color = reader.color});
            }
            i++;
        }

        if (Results.Count > i) Results.RemoveRange(i, Results.Count - i);

        Debug.Log($"Risultati: {string.Join(", ", Results.ConvertAll(r => $"{r.face}:{r.state}"))}");
        
    }
   

    IEnumerator RollRoutine()
    {
        IsRolling = true;
        if (activeTray == null) { 
            Debug.LogWarning("Nessun vassoio attivo.");
            IsRolling = false; 
            yield break; 
        }
        cameraManager.FocusOn(activeTray.diceCamera);
        foreach (var d in spawned) Destroy(d);
        spawned.Clear();
        LastResults.Clear();

        var launched = new List<GameObject>();
        int idx = 0;
        for (int i = 0; i < green.AvailableCount; i++) launched.Add(Spawn(green.prefab, idx++, DiceColor.GREEN));
        for (int i = 0; i < red.AvailableCount; i++) launched.Add(Spawn(red.prefab, idx++, DiceColor.RED));
        for (int i = 0; i < yellow.AvailableCount; i++) launched.Add(Spawn(yellow.prefab, idx++, DiceColor.YELLOW));

        yield return WaitForRest(launched);
        CollectResults();
        IsRolling = false;
        CardResolutionManager.Instance?.SetDice(Results);

        GameEvents.Hub?.DiceRolled?.Raise(GameContextBuilder.Build());

    }

    public void RerollDice(List<DieResult> rerollable)
    {
        if (IsRolling || activeTray == null || rerollable == null || rerollable.Count == 0) return;
        StartCoroutine(RerollRoutine(rerollable));
    }

    IEnumerator RerollRoutine(List<DieResult> rerollable)
    {
        IsRolling = true;

        var toRoll = new List<GameObject>();
        foreach (var go in spawned)
        {
            var reader = go.GetComponent<DiceReader>();
            if (reader == null) continue;
            // rilancia solo i dadi che corrispondono a un DieResult ritirabile
            if (!rerollable.Exists(d => d.face == reader.ReadResult())) continue;
            Relaunch(go);
            toRoll.Add(go);
        }

        yield return WaitForRest(toRoll);
        CollectResults();
        IsRolling = false;
        CardResolutionManager.Instance?.SetDice(Results);
        GameEvents.Hub?.DiceRolled?.Raise(GameContextBuilder.Build());

    }
    public void SetActiveTray(RoomAnchor currentRoom)
    {
        if (currentRoom == null || currentRoom.diceTray == null)
        {
            activeTray = null;
            Debug.LogWarning("Questa stanza non ha un vassoio: il tiro fisico non è disponibile.");
            return;
        }
        activeTray = currentRoom.diceTray;
    }
    GameObject Spawn(GameObject prefab, int resultIndex, DiceColor color)
    {
        if (prefab == null) return null;
        Vector3 offset = new Vector3(Random.Range(-spawnRadius, spawnRadius), 0f, Random.Range(-spawnRadius, spawnRadius));
        var go = Instantiate(prefab, activeTray.trayCenter.position + Vector3.up * spawnHeight + offset, Random.rotation);
        spawned.Add(go);

        var reader = go.GetComponent<DiceReader>();
        if (reader != null)
        {
            reader.spawnIndex = resultIndex;
            reader.color = color;
        }

        var rb = go.GetComponent<Rigidbody>();
        rb.velocity = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f)) * throwForce;
        rb.angularVelocity = Random.insideUnitSphere * spinTorque;

        return go;
    }
    void OnDrawGizmosSelected()
    {
        if (activeTray == null || activeTray.trayCenter == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(activeTray.trayCenter.position + Vector3.up * spawnHeight, spawnRadius);
    }
    void Relaunch(GameObject go)
    {
        go.transform.position = activeTray.trayCenter.position + Vector3.up * spawnHeight 
            + new Vector3(Random.Range(-spawnRadius, spawnRadius), 0f,
            Random.Range(-spawnRadius, spawnRadius));
        go.transform.rotation = Random.rotation;

        var rb = go.GetComponent<Rigidbody>();
        rb.velocity = new Vector3(
            Random.Range(-1f, 1f) * throwForce,
            -downwardBias,
            Random.Range(-1f, 1f) * throwForce);
        rb.angularVelocity = Random.insideUnitSphere * spinTorque;
    }

    IEnumerator WaitForRest(List<GameObject> dice)
    {
        float elapsed = 0f;
        while (elapsed < restTimeout)
        {
            bool allResting = true;
            foreach (var go in dice)
            {
                var reader = go.GetComponent<DiceReader>();
                if (reader != null && !reader.IsAtRest()) { allResting = false; break; }
            }
            if (allResting) break;

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

}
