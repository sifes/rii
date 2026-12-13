using System;
using System.Collections.Generic;
using Rii.Game.Visual;
using Rii.Session;
using UnityEngine;

namespace Rii.Game.UI
{
    /// <summary>Вибір рівня і складності.</summary>
    public sealed class LevelSelectPanel : MonoBehaviour
    {
        private const float CardWidth = 347f;
        private const float CardHeight = 254f;
        private const float CardStep = 371f;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        // У порядку Rii.Waves.Difficulty.
        private static readonly string[] DifficultyNames = { "Легка", "Нормальна", "Складна" };

        private readonly List<LevelCard> _cards = new List<LevelCard>();
        private int _selected;

        public UiButton BackButton { get; private set; }
        public UiButton PlayButton { get; private set; }
        public SegmentSwitch Difficulty { get; private set; }
        public IReadOnlyList<LevelCard> Cards => _cards;

        public void Init(UiFactory ui, IReadOnlyList<LevelEntry> levels, GameSettings settings, Action onBack,
            Action<LevelEntry> onPlay)
        {
            BackButton = ui.Header(transform, "Вибір рівня", onBack);

            for (var i = 0; i < levels.Count; i++)
            {
                var index = i;
                var card = ui.Group(transform, "Level" + (i + 1))
                    .Place(TopLeft, i * CardStep, 80f, CardWidth, CardHeight)
                    .gameObject.AddComponent<LevelCard>();
                card.Init(levels[i], i + 1, ui, () => Select(index));
                _cards.Add(card);
            }

            ui.Label(transform, "DifficultyCaption", "Складність", 18f, Palette.TextMuted).PlaceRow(370f, 24f);
            Difficulty = ui.Group(transform, "Difficulty").Place(TopLeft, 0f, 404f, 541f, 53f)
                .gameObject.AddComponent<SegmentSwitch>();
            Difficulty.Init(ui, DifficultyNames, (int)settings.Difficulty,
                index => settings.Difficulty = (Rii.Waves.Difficulty)index);

            PlayButton = ui.Button(transform, "Play", "Грати", 19f, () => onPlay(levels[_selected]), ButtonStyle.Primary)
                .Place(TopLeft, 0f, 492f, 340f, 52f);

            Select(_cards.FindIndex(card => !card.IsLocked));
        }

        private void Select(int index)
        {
            _selected = index;
            for (var i = 0; i < _cards.Count; i++)
                _cards[i].SetSelected(i == index);
        }
    }
}
