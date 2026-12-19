using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Tahtanın olaylarını bahçeye ve bölüm oturumuna aktarır, parselleri metinle gösterir.
[RequireComponent(typeof(Board))]
public sealed class GardenController : MonoBehaviour
{
    [SerializeField] private GameTuning tuning;
    [SerializeField] private LevelDefinition level;
    [SerializeField] private Text[] plots;
    [SerializeField] private Text turn;
    [SerializeField] private Text message;

    private static readonly string[] Names = { "", "su", "ışık", "gübre", "tohum" };
    private Board board;
    private Garden garden;
    private LevelSession session;

    private void Awake()
    {
        board = GetComponent<Board>();
        // Eksik bağlantı, tahtanın coroutine'inde hata verip girdiyi kalıcı kilitlemesin.
        if (!tuning || !level || !level.autoPlant || level.goals == null)
        {
            Debug.LogError("GardenController: tuning, level ve level.autoPlant atanmalı.", this);
            enabled = false;
            return;
        }
        garden = new Garden(tuning.seedsToPlant, level.autoPlant);
        session = new LevelSession(tuning.movesPerLevel, level.goals);
    }

    private void OnEnable()
    {
        board.PiecesCleared += Receive;
        board.BoardSettled += Finish;
    }

    private void Start()
    {
        message.text = board.IsTutorial
            ? "3. sütunun en altındaki suyu yukarı kaydır"
            : $"{tuning.seedsToPlant} tohum topla, {level.autoPlant.displayName.ToLower()} ek";
        Refresh();
    }

    private void OnDisable()
    {
        board.PiecesCleared -= Receive;
        board.BoardSettled -= Finish;
    }

    private void Receive(int moveId, int wave, IReadOnlyList<ClearedPiece> pieces)
    {
        // Hasattan sonra parsel boşalır; hangi bitkinin toplandığını önceden oku.
        var before = new PlantDefinition[Garden.PlotCount];
        for (int i = 0; i < before.Length; i++)
            before[i] = garden[i].Plant;

        var changes = garden.ApplyWave(pieces);
        for (int i = 0; i < changes.Length; i++)
        {
            if (changes[i] == PlotChange.Harvested)
            {
                session.RecordHarvest(before[i]);
                message.text = $"P{i + 1}: {before[i].displayName} hasat edildi";
            }
            else if (changes[i] == PlotChange.Planted)
            {
                message.text = $"P{i + 1}: {garden[i].Plant.displayName} ekildi";
            }
        }
        Refresh();
    }

    private void Finish(int moveId, bool spentMove)
    {
        var outcome = session.EndMove(spentMove);
        Refresh();
        if (outcome == LevelOutcome.Playing) return;

        message.text = outcome == LevelOutcome.Won ? "Bahçe hazır! Kazandın" : "Hamleler bitti";
        if (TryGetComponent(out BoardInput input)) input.enabled = false;
        if (TryGetComponent(out BoardHints hints)) hints.enabled = false;
    }

    private void Refresh()
    {
        var goals = new List<string>();
        foreach (var goal in level.goals)
            goals.Add($"{goal.plant.displayName}  {session.Harvested(goal.plant)}/{goal.count}");
        turn.text = $"Hamle  {session.MovesLeft}  ·  {string.Join("  ", goals)}";

        for (int i = 0; i < plots.Length; i++)
            plots[i].text = Describe(garden[i]);
    }

    private string Describe(Plot plot)
    {
        if (plot.Plant == null)
            return $"Boş\ntohum {plot.Seeds}/{tuning.seedsToPlant}";

        var stage = plot.Plant.stages[plot.StageIndex];
        var lines = new List<string> { $"{plot.Plant.displayName} · {stage.name}" };
        foreach (var need in stage.needs)
            lines.Add($"{plot.Filled(need.kind)}/{need.amount} {Names[(int)need.kind]}");
        return string.Join("\n", lines);
    }
}
