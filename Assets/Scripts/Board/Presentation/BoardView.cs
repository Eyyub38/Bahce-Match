using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed class BoardView : MonoBehaviour
{
    [SerializeField] private Camera boardCamera;
    [SerializeField] private Transform water, lightPiece, fertilizer, seed, weed;
    [SerializeField] private Transform selection;
    [SerializeField] private Material rewardMaterial;
    private const int Size = BoardState.Size;
    private readonly Transform[,] tiles = new Transform[Size, Size];

    internal Transform TileAt(Vector2Int cell) => tiles[cell.x, cell.y];

    private void LateUpdate()
    {
        // Dikey ve yatay Game pencerelerinde bütün tahtayı kadraja al.
        boardCamera.orthographicSize = Mathf.Max(6.85f, 4.55f / boardCamera.aspect);
    }

    public Vector2 PointerPosition(Vector2 screenPosition)
    {
        var point = boardCamera.ScreenToWorldPoint(screenPosition);
        return transform.InverseTransformPoint(point);
    }

    public void Highlight(Vector2Int? cell)
    {
        selection.gameObject.SetActive(cell.HasValue);
        if (cell.HasValue) selection.localPosition = Position(cell.Value);
    }

    private static Vector3 Position(Vector2Int cell) => new Vector3(cell.x, cell.y, 0);

    private Transform Create(Piece kind, Vector2Int cell)
    {
        Transform prefab = kind switch
        {
            Piece.Water => water,
            Piece.Light => lightPiece,
            Piece.Fertilizer => fertilizer,
            Piece.Seed => seed,
            Piece.Trash => weed,
            Piece.RowBlast or Piece.Bomb or Piece.ColorBlast or Piece.ColumnBlast => null,
            _ when kind.IsLine() => null,
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        Transform tile = prefab ? Instantiate(prefab, transform) : CreateReward(kind);
        tile.localPosition = Position(cell);
        return tile;
    }

    // 3D model gelene kadar ödül taşları kodla çizilir; ışıksız köşe renkli malzemeyi kullanır.
    private Transform CreateReward(Piece kind)
    {
        var go = new GameObject(kind.ToString(), typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(transform, false);
        go.GetComponent<MeshFilter>().sharedMesh = RewardMesh.Get(kind);
        go.GetComponent<MeshRenderer>().sharedMaterial = rewardMaterial;
        return go.transform;
    }

    public void Show(BoardState board)
    {
        for (int y = 0; y < Size; y++)
        for (int x = 0; x < Size; x++)
        {
            if (tiles[x, y]) Destroy(tiles[x, y].gameObject);
            var cell = new Vector2Int(x, y);
            tiles[x, y] = Create(board[cell], cell);
        }
    }

    public IEnumerator Swap(Vector2Int a, Vector2Int b)
    {
        Transform first = tiles[a.x, a.y];
        Transform second = tiles[b.x, b.y];
        yield return Animate(0.16f, t =>
        {
            first.localPosition = Vector3.Lerp(Position(a), Position(b), t) + Vector3.back * Mathf.Sin(t * Mathf.PI);
            second.localPosition = Vector3.Lerp(Position(b), Position(a), t);
        });
        tiles[a.x, a.y] = second;
        tiles[b.x, b.y] = first;
    }

    // Temizlenen hücreye özel taşı koy (4'lü ve 5'li eşleşme).
    public void Place(Vector2Int cell, Piece kind)
    {
        if (tiles[cell.x, cell.y]) Destroy(tiles[cell.x, cell.y].gameObject);
        tiles[cell.x, cell.y] = Create(kind, cell);
    }

    public IEnumerator Clear(IReadOnlyList<ClearedPiece> pieces)
    {
        yield return Animate(0.23f, t =>
        {
            foreach (var piece in pieces)
                tiles[piece.Cell.x, piece.Cell.y].localScale = Vector3.one * (1f - t * t);
        });
        foreach (var piece in pieces)
        {
            Destroy(tiles[piece.Cell.x, piece.Cell.y].gameObject);
            tiles[piece.Cell.x, piece.Cell.y] = null;
        }
    }

    public IEnumerator Fall(BoardState board, List<(Vector2Int from, Vector2Int to)> falls)
    {
        foreach (var (from, to) in falls)
        {
            if (from.y >= Size)
                tiles[to.x, to.y] = Create(board[to], from);
            else
            {
                tiles[to.x, to.y] = tiles[from.x, from.y];
                tiles[from.x, from.y] = null;
            }
        }
        yield return Animate(0.32f, t =>
        {
            foreach (var (from, to) in falls)
            {
                Transform tile = tiles[to.x, to.y];
                tile.localPosition = Vector3.Lerp(Position(from), Position(to), t);
                tile.localScale = Vector3.one * Mathf.Clamp01(Size - tile.localPosition.y);
            }
        });
    }

    private static IEnumerator Animate(float seconds, Action<float> frame)
    {
        for (float time = 0; time < seconds; time += Time.deltaTime)
        {
            frame(Mathf.SmoothStep(0, 1, time / seconds));
            yield return null;
        }
        frame(1);
    }
}
