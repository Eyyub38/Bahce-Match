using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Board), typeof(BoardView))]
public sealed class BoardInput : MonoBehaviour
{
    private Board board;
    private BoardView view;
    private Vector2Int? selected;
    private Vector2Int? pressed;
    private Vector2 start;

    internal bool IsInteracting => pressed.HasValue || selected.HasValue ||
                                   Pointer.current?.press.wasPressedThisFrame == true;

    private void Awake()
    {
        board = GetComponent<Board>();
        view = GetComponent<BoardView>();
    }

    private void Update()
    {
        var pointer = Pointer.current;
        if (pointer == null || board.IsBusy)
        {
            pressed = null;
            return;
        }

        Vector2 point = view.PointerPosition(pointer.position.ReadValue());
        if (pointer.press.wasPressedThisFrame)
        {
            start = point;
            Vector2Int cell = Vector2Int.RoundToInt(point);
            pressed = BoardState.Contains(cell) ? cell : null;
            if (!pressed.HasValue) Select(null);
        }
        if (!pressed.HasValue) return;

        Vector2Int from = pressed.Value;
        Vector2 drag = point - start;
        if (drag.magnitude >= 0.35f)
        {
            Vector2Int step = Mathf.Abs(drag.x) > Mathf.Abs(drag.y)
                ? (drag.x > 0 ? Vector2Int.right : Vector2Int.left)
                : (drag.y > 0 ? Vector2Int.up : Vector2Int.down);
            TryMove(from, from + step);
        }
        else if (pointer.press.wasReleasedThisFrame)
        {
            if (selected.HasValue && (selected.Value - from).sqrMagnitude == 1)
                TryMove(selected.Value, from);
            else
                Select(selected == from ? null : from);
        }
    }

    internal void ClearSelection() => Select(null);

    private void TryMove(Vector2Int from, Vector2Int to)
    {
        Select(null);
        board.RequestSwap(from, to);
    }

    private void Select(Vector2Int? cell)
    {
        pressed = null;
        selected = cell;
        view.Highlight(cell);
    }
}
