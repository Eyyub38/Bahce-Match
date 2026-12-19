using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Board), typeof(BoardView))]
public sealed class BoardHints : MonoBehaviour
{
    [SerializeField] private MeshRenderer haloTemplate;
    [SerializeField, Min(0)] private float openingDelay = 0.65f;
    [SerializeField, Min(0)] private float idleDelay = 3.5f;
    [SerializeField, Min(0)] private float repeatDelay = 2f;
    [SerializeField, Min(0.5f)] private float duration = 1.65f;

    private static readonly int HintId = Shader.PropertyToID("_Hint");
    private MaterialPropertyBlock properties;
    private readonly List<MeshRenderer> halos = new List<MeshRenderer>();
    private readonly List<(MeshRenderer tile, Vector3 home, Vector2 direction)> members = new();

    private Board board;
    private BoardInput input;
    private BoardView view;
    private float timer;

    private void Awake()
    {
        properties = new MaterialPropertyBlock();
        board = GetComponent<Board>();
        input = GetComponent<BoardInput>();
        view = GetComponent<BoardView>();
        timer = -openingDelay;
    }

    private void LateUpdate()
    {
        if (board.IsBusy || (input && input.IsInteracting))
        {
            Cancel();
            return;
        }

        timer += Time.deltaTime;
        if (timer < 0) return;
        if (members.Count == 0) Begin();
        if (members.Count == 0 || timer >= duration)
        {
            Cancel();
            timer = -repeatDelay;
            return;
        }
        Animate(timer / duration);
    }

    private void Begin()
    {
        var cells = board.GetHint(out var a, out var b);
        if (cells == null) return;

        foreach (var cell in cells)
        {
            var tile = view.TileAt(cell);
            Vector2Int direction = cell == a ? b - a : cell == b ? a - b : Vector2Int.zero;
            if (halos.Count == members.Count)
                halos.Add(Instantiate(haloTemplate, transform));
            halos[members.Count].gameObject.SetActive(true);
            members.Add((tile.GetComponent<MeshRenderer>(), tile.localPosition, direction));
        }
    }

    private void Animate(float progress)
    {
        // İki yumuşak vuruş. Sadece takasa girecek taş hedefe yaklaşır.
        float envelope = Mathf.SmoothStep(0, 1, Mathf.Min(progress, 1 - progress) * 6);
        for (int i = 0; i < members.Count; i++)
        {
            var (tile, home, direction) = members[i];
            float phase = progress * 2 - 0.12f * i / members.Count;
            float pulse = 0.5f - 0.5f * Mathf.Cos(phase * Mathf.PI * 2);
            float amount = pulse * envelope;
            bool moving = direction != Vector2.zero;
            var nudge = moving ? direction * 0.18f : Vector2.up * 0.055f;
            tile.transform.localPosition = home + (Vector3)nudge * amount;
            tile.transform.localScale = Vector3.one * (1 + amount * (moving ? 0.14f : 0.105f));

            var halo = halos[i];
            halo.transform.localPosition = tile.transform.localPosition + Vector3.back * 0.5f;
            properties.SetVector(HintId, new Vector4(envelope * (0.36f + 0.64f * pulse),
                Mathf.Repeat(phase, 1), direction.x, direction.y));
            halo.SetPropertyBlock(properties);
            tile.SetPropertyBlock(properties);
        }
    }

    public void Cancel()
    {
        for (int i = 0; i < members.Count; i++)
        {
            var tile = members[i].tile;
            if (tile)
            {
                tile.transform.localPosition = members[i].home;
                tile.transform.localScale = Vector3.one;
                tile.SetPropertyBlock(null);
            }
            halos[i].gameObject.SetActive(false);
        }
        members.Clear();
        timer = -idleDelay;
    }

    private void OnDisable() => Cancel();
}
