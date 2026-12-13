using Rii.Adaptation;
using Rii.Game.Visual;
using Rii.Navigation;
using Rii.Waves;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>
    /// Панель намірів за макетом docs/mockups/etap-3.pen: стан Рою, що він побачив,
    /// чим відповість і куди піде. Оновлюється з новою хвилею і з кожною зміною маршруту.
    /// </summary>
    public sealed class IntentPanel : MonoBehaviour
    {
        private const float BlockSpacing = 20f;
        private const float LineSpacing = 6f;
        private const float MoodHeight = 30f;

        private readonly EnemyDebuts _debuts = new EnemyDebuts();

        private GameSession _session;
        private GameObject _reward;
        private TMP_Text _rewardText;
        private TMP_Text _observation;
        private TMP_Text _waveCaption;
        private TMP_Text _wave;
        private TMP_Text _route;

        public MoodScale Mood { get; private set; }

        /// <summary>Надбавка до золота; порожньо, якщо її немає.</summary>
        public string RewardText => _reward.activeSelf ? _rewardText.text : string.Empty;

        public string ObservationText => _observation.text;
        public string WaveCaption => _waveCaption.text;
        public string WaveText => _wave.text;
        public string RouteText => _route.text;

        /// <summary>Останній рядок панелі: нижче за нього тексту немає.</summary>
        public RectTransform LastLine => _route.rectTransform;

        public void Init(UiFactory ui, GameSession session)
        {
            _session = session;
            Column(gameObject, BlockSpacing);
            ui.Label(transform, "Title", "Наміри Рою", 20f, Palette.Text, true);

            var state = ui.Group(transform, "State");
            Column(state.gameObject, 8f);
            Mood = ui.Group(state, "Mood").gameObject.AddComponent<MoodScale>();
            var moodSize = Mood.gameObject.AddComponent<LayoutElement>();
            moodSize.preferredHeight = MoodHeight;
            // Без цього ряд забрав би собі всю вільну висоту панелі.
            moodSize.flexibleHeight = 0f;
            Mood.Init(ui);

            var reward = ui.Row(state, "Reward", 8f, TextAnchor.MiddleLeft);
            ui.RowIcon(reward.transform, "Coin", ui.Shapes.Coin, Palette.Gold, 14f);
            _rewardText = ui.Label(reward.transform, "Text", string.Empty, 15f, Palette.Gold, true);
            _reward = reward.gameObject;

            _observation = Block(ui, "Observation", "Що побачив Рій", out _);
            _wave = Block(ui, "Wave", string.Empty, out _waveCaption);
            _route = Block(ui, "Route", "Маршрут", out _);

            _session.Waves.PhaseChanged += OnPhaseChanged;
            _session.RouteChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_session == null)
                return;

            _session.Waves.PhaseChanged -= OnPhaseChanged;
            _session.RouteChanged -= Refresh;
        }

        /// <summary>Читає наміри щодо хвилі, яка готується або йде.</summary>
        public void Refresh()
        {
            var waves = _session.Waves;
            var purchases = _session.Planner.Purchases(waves.Wave);
            Show(IntentText.For(_session.Director, purchases, _debuts.On(waves.Wave, purchases), _session.RouteTrend),
                isWaveComing: waves.Phase == WavePhase.Build);
        }

        public void Show(SwarmIntent intent, bool isWaveComing)
        {
            Mood.Show(intent.Mood);
            _reward.SetActive(!string.IsNullOrEmpty(intent.Reward));
            _rewardText.text = intent.Reward;
            _observation.text = intent.Observation;
            _waveCaption.text = isWaveComing ? "Наступна хвиля" : "Ця хвиля";
            _wave.text = intent.Wave;
            _route.text = intent.Route;
        }

        private void OnPhaseChanged(WavePhase phase) => Refresh();

        private TMP_Text Block(UiFactory ui, string blockName, string caption, out TMP_Text captionLabel)
        {
            var block = ui.Group(transform, blockName);
            Column(block.gameObject, 4f);
            captionLabel = ui.Label(block, "Caption", caption, 14f, Palette.TextMuted);
            var text = ui.Label(block, "Text", string.Empty, 17f, Palette.Text, align: TextAlignmentOptions.TopLeft);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.lineSpacing = LineSpacing;
            return text;
        }

        private static void Column(GameObject target, float spacing)
        {
            var column = target.AddComponent<VerticalLayoutGroup>();
            column.spacing = spacing;
            column.childControlWidth = column.childControlHeight = true;
            column.childForceExpandHeight = false;
        }
    }
}
