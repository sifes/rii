using System;
using Rii.Game.Visual;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Rii.Game.UI
{
    /// <summary>Збирає елементи інтерфейсу в одному стилі: панелі, написи, кнопки.</summary>
    public sealed class UiFactory : IDisposable
    {
        private const float HeaderHeight = 44f;

        private static readonly Vector2 TopLeft = new Vector2(0f, 1f);

        private readonly UiTheme _theme;

        public UiFactory(UiTheme theme)
        {
            if (theme == null)
                throw new ArgumentNullException(nameof(theme));
            _theme = theme;
        }

        /// <summary>Гравець натиснув будь-яку кнопку. Настає до дії самої кнопки.</summary>
        public event Action Clicked;

        public UiShapes Shapes { get; } = new UiShapes();

        public void Dispose() => Shapes.Dispose();

        public RectTransform Group(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        /// <param name="sprite">null — звичайний прямокутник.</param>
        /// <param name="blocksClicks">Чи перехоплює панель кліки, щоб вони не дійшли до поля.</param>
        public Image Panel(Transform parent, string name, Color color, Sprite sprite = null, bool blocksClicks = false)
        {
            var image = Group(parent, name).gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = blocksClicks;
            if (sprite != null && sprite.border != Vector4.zero)
                image.type = Image.Type.Sliced;
            else
                image.preserveAspect = sprite != null;
            return image;
        }

        /// <summary>Заокруглена панель із тонкою рамкою.</summary>
        public Image FramedPanel(Transform parent, string name, Color color, bool blocksClicks = false)
        {
            var panel = Panel(parent, name, color, Shapes.Panel, blocksClicks);
            Panel(panel.transform, "Frame", Palette.Line, Shapes.Frame).Stretch();
            return panel;
        }

        /// <summary>Вікно поверх гри: панель із товстою рамкою.</summary>
        public Image Window(Transform parent, string name, Color color, out Image frame)
        {
            var window = Panel(parent, name, color, Shapes.Panel);
            frame = Panel(window.transform, "Frame", Palette.Line, Shapes.BoldFrame).Stretch();
            return window;
        }

        /// <summary>Смужка заввишки height із круглими кінцями; за ширини height — круг.</summary>
        public Image Pill(Transform parent, string name, Color color, float height, bool blocksClicks = false)
        {
            var pill = Panel(parent, name, color, Shapes.Disc, blocksClicks);
            pill.pixelsPerUnitMultiplier = UiShapes.DiscSize / height;
            return pill;
        }

        /// <summary>Верх екрана меню: кнопка «Назад» і заголовок.</summary>
        public UiButton Header(Transform parent, string title, Action onBack)
        {
            var back = Button(parent, "Back", string.Empty, 18f, onBack).Place(TopLeft, 0f, 0f, HeaderHeight, HeaderHeight);
            Panel(back.transform, "Arrow", Palette.Text, Shapes.Arrow).Place(Vector2.one * 0.5f, 0f, 0f, 22f, 22f);
            Label(parent, "Title", title, 36f, Palette.Text, true).PlaceRow(0f, HeaderHeight, HeaderHeight + 20f);
            return back;
        }

        public void SetBold(TMP_Text label, bool bold) => label.font = bold ? _theme.Bold : _theme.Regular;

        public TMP_Text Label(Transform parent, string name, string text, float size, Color color,
            bool bold = false, TextAlignmentOptions align = TextAlignmentOptions.Left)
        {
            var label = Group(parent, name).gameObject.AddComponent<TextMeshProUGUI>();
            label.font = bold ? _theme.Bold : _theme.Regular;
            label.fontSize = size;
            label.color = color;
            label.alignment = align;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        /// <summary>Ряд, де кожен елемент має власну ширину, а між сусідами — проміжок spacing.</summary>
        public HorizontalLayoutGroup Row(Transform parent, string name, float spacing, TextAnchor align)
        {
            var row = Group(parent, name).gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = spacing;
            row.childAlignment = align;
            row.childControlWidth = true;
            row.childControlHeight = true;
            row.childForceExpandWidth = false;
            row.childForceExpandHeight = false;
            return row;
        }

        /// <summary>Іконка сталого розміру для ряду.</summary>
        public Image RowIcon(Transform row, string name, Sprite sprite, Color color, float size)
        {
            var icon = Panel(row, name, color, sprite);
            var layout = icon.gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = layout.preferredHeight = size;
            return icon;
        }

        public UiButton Button(Transform parent, string name, string text, float fontSize, Action onClick,
            ButtonStyle style = ButtonStyle.Normal)
        {
            var fill = Panel(parent, name, Palette.Cell, Shapes.Panel, blocksClicks: true);
            var frame = Panel(fill.transform, "Frame", Palette.Line, Shapes.Frame).Stretch();
            var label = Label(fill.transform, "Label", text, fontSize, Palette.Text, true, TextAlignmentOptions.Center)
                .Stretch();

            var button = fill.gameObject.AddComponent<UiButton>();
            button.Init(MakeClickable(fill, onClick), fill, frame, label, Shapes);
            button.SetStyle(style);
            return button;
        }

        /// <summary>
        /// Робить панель клікабельною: під курсором вона світлішає. Клавіатурою кнопки
        /// не натискаються, бо Пробіл і цифри належать рівню.
        /// </summary>
        public Button MakeClickable(Image panel, Action onClick)
        {
            var light = Panel(panel.transform, "Light", Color.white, panel.sprite).Stretch();
            var button = panel.gameObject.AddComponent<Button>();
            button.targetGraphic = light;
            button.navigation = new UnityEngine.UI.Navigation { mode = UnityEngine.UI.Navigation.Mode.None };
            button.colors = LightOn(isBright: false);
            button.onClick.AddListener(() =>
            {
                Clicked?.Invoke();
                onClick();
            });
            return button;
        }

        /// <summary>
        /// Підсвітка під курсором. Кольори змішуються в лінійному просторі, де біле на темному
        /// видно набагато сильніше, тому темним кнопкам його треба вдесятеро менше.
        /// </summary>
        public static ColorBlock LightOn(bool isBright) => new ColorBlock
        {
            normalColor = White(0f),
            highlightedColor = White(isBright ? 0.2f : 0.015f),
            pressedColor = White(isBright ? 0.4f : 0.04f),
            selectedColor = White(0f),
            disabledColor = White(0f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f,
        };

        private static Color White(float alpha) => new Color(1f, 1f, 1f, alpha);
    }
}
