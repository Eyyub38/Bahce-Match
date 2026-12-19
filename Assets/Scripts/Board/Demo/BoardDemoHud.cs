using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Kod 2 bağlanana kadar sadece son başarılı hamlenin kaynaklarını gösterir.
[RequireComponent(typeof(Board))]
public sealed class BoardDemoHud : MonoBehaviour
{
    [SerializeField] private Text[] plots;
    [SerializeField] private Text turn;
    [SerializeField] private Text message;

    private readonly int[,] totals = new int[4, 5];
    private static readonly string[] Names = { "", "su", "ışık", "gübre", "tohum" };
    private int waves;
    private Board board;

    private void OnEnable()
    {
        board = GetComponent<Board>();
        board.PiecesCleared += Receive;
        board.BoardSettled += Finish;
    }

    private void Start()
    {
        message.text = board.IsTutorial
            ? "3. sütunun en altındaki suyu yukarı kaydır"
            : "Aynı türden 3 taşı yatay veya dikey eşleştir";
    }

    private void OnDisable()
    {
        board.PiecesCleared -= Receive;
        board.BoardSettled -= Finish;
    }

    private void Receive(int moveId, int wave, IReadOnlyList<ClearedPiece> pieces)
    {
        if (wave == 0)
            System.Array.Clear(totals, 0, totals.Length);

        foreach (var piece in pieces)
        {
            int plot = piece.Cell.x / 2;
            totals[plot, (int)piece.Kind]++;
        }

        for (int plot = 0; plot < plots.Length; plot++)
        {
            var lines = new List<string>();
            for (int kind = 1; kind < Names.Length; kind++)
                if (totals[plot, kind] > 0)
                    lines.Add($"+{totals[plot, kind]} {Names[kind]}");
            plots[plot].text = lines.Count > 0 ? string.Join("\n", lines) : "—";
        }

        waves = wave + 1;
        message.text = wave == 0 ? "Kaynaklar parsellere gidiyor" : $"Kaskad  {wave}";
    }

    private void Finish(int moveId, bool spentMove)
    {
        if (spentMove) turn.text = $"Hamle  {moveId}";
        message.text = waves > 1 ? $"Son hamlede {waves} dalga oluştu" : "Son hamlede 1 dalga oluştu";
    }
}
