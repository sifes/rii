# Етап 2 «Контент та інтерфейс»: план реалізації

**Мета.** На рівні 1 працюють 4 вежі, 5 типів ворогів із босом, HUD із магазином, меню, пауза й екрани перемоги та поразки (GDD, «План розробки», етап 2).

**Архітектура.** Як на етапі 1: чиста логіка в `Rii.Logic` з EditMode-тестами, сценний шар у `Rii.Game`. Вежі діляться на спільну базу `Tower` і чотири нащадки. Інтерфейс — uGUI з TextMeshPro, його будує код за затвердженим макетом, а кольори, шрифт та іконки лежать в одному ассеті `UiTheme`.

**Технології.** Unity 6.3 LTS (6000.3.29f1), 2D URP, C#, Input System, uGUI 2.0 + TextMeshPro, Unity Test Framework.

**Джерело вимог.** `GDD-Rii.docx` у корені репозиторію.

**Оцінка з GDD.** 5 + 4 + 4 = 13 год, плюс запас ~20%.

---

## Вже погоджено 13.12.2026

| Питання | Рішення |
|---|---|
| Імпульс | Вибух радіусом 1,5 навколо цілі; ціль шукаємо в межах дальності 2,5 |
| Ворог «Рій» | 8 ворогів по 8 HP щільною групою. На екрані — «Рійок», у коді — `EnemyKind.Swarm` |
| Склад хвиль до появи Директора | Хвилі 1–3 — лише Біти, із 4-ї Щити, із 5-ї Стрибуни, із 6-ї Рійки, на 15-й бос |
| Зірки | Видно на екрані перемоги. Без збереження й відкриття рівнів |

## Інші прогалини GDD (затверджено 13.12.2026)

| № | Питання | Рішення |
|---|---|---|
| 1 | Лаг сповільнює одну ціль чи всіх? | Усіх у дальності 2,5 одночасно. По одній цілі раз на 2 с він був би безсилий проти груп |
| 2 | Кілька Лагів на одному ворогу | Сповільнення не додається, лише поновлюється до 1,5 с |
| 3 | Майнер у фазі будівництва | Працює завжди, поки рівень триває. На паузі й після кінця рівня — ні |
| 4 | Частки ворогів у хвилі | Бюджет хвилі: Щити 30%, Стрибуни 20%, Рійки 20%, решта — Біти. Боса на 15-й купуємо першим, він виходить останнім |
| 5 | Скільки життів забирає Рійок | 1 за кожного, як звичайний ворог. Уся група — 8 |
| 6 | Що робить складність до Директора | Множить бюджет на стартове k із GDD: 0,85 / 1,0 / 1,15. Дробове округлюємо вниз |
| 7 | Вибір вежі після розміщення | Лишається: можна ставити кілька поспіль. Знімають ПКМ або Esc. На старті не вибрано нічого |
| 8 | «Найкраща вежа» на екрані підсумку | Тип вежі, що завдав найбільше шкоди за гру, і ця шкода |
| 9 | «Зароблене золото» | Нагороди, бонуси за хвилі й Майнери, без стартових 300 |
| 10 | Рівні 2 і 3 у виборі рівня | Картки є, але з написом «Скоро». Зірок на картках немає, бо їх збереження — після MVP |

## Глобальні обмеження

- Усі числа балансу — у ScriptableObject; у коді лише значення за замовчуванням із GDD.
- Мова інтерфейсу — українська. Хвиля показується як «7 / 15».
- Палітра: тло темно-синє, вежі бірюзові, Рій пурпурно-червоний, золото жовте. Кожен тип вежі й ворога має свій силует.
- Статичного змінного стану немає: домен при вході в Play mode не перезавантажується.
- Ввід — лише через Input System.
- Тести пишемо в тому самому кроці, що й код. На кожен крок — гілка `feature/…`, злиття в `main` через `--no-ff`, коли тести зелені й консоль чиста.
- `Time.timeScale` змінює лише `GameSession`.

## Технічні рішення

- **Інтерфейс із коду, а не з префабів.** Так його можна зібрати в PlayMode-тесті й побачити зміни в git. Іконки й спрайти Сюсюков підставить у `UiTheme` та конфіги, код не зміниться.
- **Canvas у режимі Screen Space — Camera**, масштаб від 1280 × 720 (Expand). Тоді інтерфейс потрапляє на знімки з тестів, і макет можна звірити з грою.
- **Шрифт Exo 2** з Google Fonts, ліцензія OFL. Треба завантажити `Exo2-Regular.ttf`, `Exo2-Bold.ttf` (по ~150 КБ) і `OFL.txt`, покласти в `Assets/Fonts/`. Український набір літер у шрифті є. Рядок для `CREDITS.md` готую, додає його Сюсюков.
- **Складність і гучність** між сценами передає `PlayerPrefs` через `GameSettings`.
- **Ввід у тестах.** Натискання миші й клавіш перевіряємо через `InputTestFixture` з пакета Input System. Це закриває хвіст етапу 1: кліки й Пробіл досі не перевірялися автоматично.

## Ризикові випадки

Тест на кожен входить до вказаного кроку.

1. Вибух Імпульсу вбиває кількох ворогів одразу. Нагорода за кожного рівно одна, помилок немає (крок 1).
2. Ядро гине, коли на поле вийшла лише частина групи Рійків. Решта не виходить, поразка одна (крок 3).
3. Клік по кнопці чи картці над полем не ставить вежу під нею (крок 5).
4. Після кліку мишею по кнопці Пробіл починає хвилю, але не натискає ту саму кнопку вдруге (крок 5).
5. Вихід у меню з паузи або з ×2. Меню й наступна гра йдуть зі швидкістю ×1 (крок 7).

## Структура

```
Scripts/Logic/
  Combat/SlowEffect.cs            сповільнення з таймером
  Economy/IncomeTimer.cs          такти Майнера
  Economy/SessionStats.cs         вбиті, шкода за типом вежі, найкраща вежа
  Economy/StarRating.cs           1–3 зірки
  Waves/MixPlanner.cs             склад хвилі (замінює BitsOnlyPlanner)
  Waves/Difficulty.cs             складність і стартове k
  Session/GameSpeed.cs            пауза й ×2
  Session/EscapeRule.cs           що робить Esc
  Session/GameSettings.cs         гучність і складність, ISettingsStore
Scripts/Game/
  Towers/Tower.cs                 спільна база; LaserTower, ImpulseTower, LagTower, MinerTower
  Input/LevelInput.cs             гарячі клавіші рівня
  UI/UiTheme.cs, UiFactory.cs     стиль і збирання елементів
  UI/Hud.cs, ShopPanel.cs, HintBar.cs, PauseMenu.cs, SettingsPanel.cs, ResultScreen.cs
  UI/Menu/                        MainMenu, LevelSelectPanel, AuthorsPanel та їхні частини
  Debugging/DebugKeys.cs          лише в редакторі, замінює DebugHud
Scripts/Editor/UiAssetsBuilder.cs шрифтові ассети TMP і UiTheme
Scenes/MainMenu.unity
docs/mockups/etap-2.pen           макети екранів
```

---

### Крок 1. Вибір вежі та Імпульс (GDD: «Вежі», «Керування»)

Гілка `feature/tower-impulse`.

**Інтерфейси**
- `TowerConfig`: нові поля `BlastRadius`, `Slow`, `SlowSeconds`, `Income`, `IncomeInterval`; `static TowerConfig CreateDefault(TowerKind)` з числами GDD. Так само `EnemyConfig.CreateDefault(EnemyKind)` — у кроці 3.
- `abstract class Tower : MonoBehaviour`: `Config`, `Cell`, `void Init(TowerConfig, Vector2Int, EnemyRegistry, Wallet, ShapeFactory)`, `abstract void Tick(float)`. `LaserTower` стає нащадком без зміни поведінки.
- `TargetSelector.InRadius<T>(Vector2 from, float radius, IEnumerable<T> candidates, List<T> result)`: лише живі, межа радіуса входить.
- `TowerBuilder`: `TowerConfig Selected`, `void Select(TowerConfig)`, `void Deselect()`, `event Action SelectionChanged`. Без вибору `TryPlace` повертає `false`, а рамка на полі нейтральна.
- `GameSession.Configure(LevelConfig, WaveConfig, TowerConfig[], EnemyConfig[])`; властивості `TowerConfigs` (порядок магазину й клавіш 1–4), `EnemyConfigs`. Поля сцени теж стають масивами. Складність додається в кроці 3, разом із кодом, що її використовує.
- `LevelInput`: 1–4 вибирають вежу, ЛКМ ставить, ПКМ знімає вибір, Пробіл починає хвилю (переїжджає з `WaveRunner`).

**Імпульс.** Шкода 8, 0,5 пострілу/с, дальність 2,5, ціна 150. Вибух миттєвий: кільце радіусом 1,5 видно 0,25 с. Список цілей копіюємо до нанесення шкоди, бо вбиті зникають із реєстру.

**Тести EditMode**
- `TowerConfigTests.CreateDefault_MatchesGdd` — таблиця веж GDD, чотири рядки.
- `TargetSelectorTests`: `InRadius_IncludesBoundary`, `InRadius_IgnoresDead`.

**Тести PlayMode**
- `TowerSelectionTests`: `Start_NothingSelected_ClickPlacesNothing`, `Key2_ThenClick_PlacesImpulse` (золото 300 → 150), `RightClick_Deselects`, `Space_StartsWave`.
- `ImpulseTests`:
  - `Blast_HitsAllWithinRadius_NotOutside` — ворог на 1,4 від цілі втрачає 8 HP, на 1,6 — 0;
  - `Blast_KillsSeveral_RewardOncePerEnemy` — троє з ≤ 8 HP дають 3 нагороди й 3 події `EnemyKilled`.

**Перевірка в Play mode**
- 1 і 2 вибирають Лазер та Імпульс, вибір видно в тимчасовій панелі. ПКМ знімає.
- Імпульс б'є кільцем по всій купі Бітів.
- Коло дальності видно і для вибраної вежі під курсором, і для вже поставленої.

### Крок 2. Лаг і Майнер (GDD: «Вежі», «Економіка»)

Гілка `feature/tower-lag-miner`.

**Інтерфейси**
- `SlowEffect`: `void Apply(float slow, float seconds)`, `float Advance(float dt)` — повертає час, що залишився ворогу на рух, з урахуванням сповільнення; `bool IsActive`.
- `IncomeTimer(float interval)`: `int Tick(float dt)` — скільки виплат настало.
- `Enemy.ApplySlow(float slow, float seconds)`; сповільнений ворог блідіший.

**Лаг.** 0,5 такту/с, дальність 2,5, −50% на 1,5 с, ціна 120. Спрацьовує, лише коли в дальності хтось є.
**Майнер.** +15 золота кожні 5 с, ціна 150. Перша виплата — через 5 с; над вежею на мить з'являється жовтий спалах.

**Тести EditMode**
- `SlowEffectTests`: `HalfSpeed_WhileActive` (`Advance(1)` = 0,5), `ExpiresMidTick` (`Advance(2)` = 1,25), `Reapply_RefreshesNotStacks`.
- `IncomeTimerTests`: `FirstPayoutAfterInterval`, `LongTick_PaysSeveral` (12 с → 2, ще 3 с → 1).

**Тести PlayMode**
- `LagTests`: `SlowsEveryoneInRange`, `NoTargets_DoesNotFire`.
- `MinerTests`: `Pays15Every5Seconds_InBuildPhase`, `StopsAfterDefeat`.

**Перевірка в Play mode**
- Біт біля Лага йде вдвічі повільніше, за 1,5 с розганяється.
- Майнер дає +15 кожні 5 с і до, і під час хвилі.

### Крок 3. П'ять типів ворогів, бос і склад хвиль (GDD: «Вороги»)

Гілка `feature/enemies`.

**Дані `EnemyConfig.CreateDefault`**

| Ворог | HP | Швидкість | Нагорода | Бюджет | α | Група | Життя | Стійкість | Силует |
|---|---|---|---|---|---|---|---|---|---|
| Біт | 30 | 2 | 5 | 10 | 1,0 | 1 | 1 | — | коло |
| Стрибун | 20 | 3,5 | 6 | 12 | 0 | 1 | 1 | — | трикутник |
| Щит | 90 | 1,5 | 12 | 30 | 0,3 | 1 | 1 | Лазер −50% | шестикутник |
| Рійок | 8 | 2,5 | 2 | 24 за групу | 1,0 | 8, через 0,15 с | 1 | — | малий ромб |
| Ядро-бос | 1500 | 1 | 100 | 400 | 0 | 1 | 5 | сповільнення вдвічі слабше (25%) | велика зірка |

α поки лише зберігається: теплокарта з'явиться на етапі 3, доти всі йдуть найкоротшим шляхом.

**Інтерфейси**
- `EnemyConfig`: нові поля `DisplayName`, `GroupSize`, `GroupInterval`, `ResistTo`, `Resistance`, `LagResistance`, `VisualSize`.
- `readonly struct SpawnOrder { EnemyKind Kind; float DelayAfter; }`. `IWavePlanner.Plan(int wave)` повертає `IReadOnlyList<SpawnOrder>`, `WaveCycle` бере паузу звідти. Куплена група Рійків розгортається у 8 замовлень.
- `WaveConfig`: список `{ Kind, FromWave, SharePercent }` і `BossWave` = 15.
- `MixPlanner(WaveRules, float budgetFactor, IReadOnlyDictionary<EnemyKind, EnemyPrice>, IReadOnlyList<MixShare>, int bossWave) : IWavePlanner`. `BitsOnlyPlanner` видаляємо.
- `DifficultyRules.StartFactor(Difficulty)` → 0,85 / 1,0 / 1,15. `GameSession.Configure` отримує п'ятий параметр `Difficulty = Normal`.

**Порядок виходу.** Покупка номер j із c однакових отримує ключ (j + 0,5) / c; сортуємо за ключем, за рівних — у порядку `EnemyKind`. Типи перемішані рівномірно, результат завжди однаковий.

**Тести EditMode**
- `EnemyConfigTests.CreateDefault_MatchesGdd` — таблиця вище.
- `MixPlannerTests`, покупки для нормальної складності:

| Хвиля | Бюджет | Біти | Щити | Стрибуни | Групи Рійків | Бос |
|---|---|---|---|---|---|---|
| 1 | 100 | 10 | 0 | 0 | 0 | 0 |
| 4 | 220 | 16 | 2 | 0 | 0 | 0 |
| 5 | 260 | 15 | 2 | 4 | 0 | 0 |
| 6 | 300 | 10 | 3 | 5 | 2 | 0 |
| 15 | 660 | 10 | 2 | 4 | 2 | 1 |

  - `Wave4_ShieldsSpread` — Щити на позиціях 4 і 13 (з нуля).
  - `Wave15_BossIsLast`.
  - `SwarmGroup_EightOrders_TightThenPause` — 7 пауз по 0,15 с, восьма 0,8 с.
  - `Difficulty_ScalesBudget` — хвиля 1: Легка 8 Бітів, Складна 11.
- `WaveCycleTests.LivesDepletedMidGroup_NoMoreSpawns_OneDefeat`. Наявні тести циклу лишаються з тими самими очікуваннями.

**Тести PlayMode**
- `EnemyKindsTests`: `Shield_LaserDealsHalf` (10 → 5), `Shield_ImpulseDealsFull` (8), `Boss_LagSlowsBy25Percent`, `Boss_TakesFiveLives`, `SwarmGroup_EightEnemies_EightRewards`.
- Тест хвилі з GDD (`WavePlayModeTests`) лишається без змін у перевірках.

**Перевірка в Play mode**
- Хвиля 4 — перші Щити, 5 — Стрибуни, 6 — щільні групи Рійків.
- Для боса: у редакторі є клавіші G (+500 золота) і K (знищити всіх на полі).

### Крок 4. Макети екранів (GDD: «Керування та інтерфейс»)

Гілка `feature/ui-mockups`. Коду немає. **Далі йдемо лише після твого «так» на скріншоти.**

Файл `docs/mockups/etap-2.pen`, екрани 1280 × 720:
1. HUD у фазі будівництва: зверху золото, життя, «7 / 15», таймер; знизу чотири картки веж (іконка, назва, ціна, клавіша), «Почати хвилю», ×2, пауза; праворуч місце панелі намірів. Окремо стани картки: звичайна, вибрана, не вистачає золота.
2. HUD під час атаки.
3. Головне меню: Грати, Налаштування, Автори, Вихід.
4. Вибір рівня: три картки, перемикач складності.
5. Налаштування: музика, ефекти, повноекранний режим.
6. Автори.
7. Пауза: Продовжити, Перезапустити, Налаштування, В меню.
8. Перемога і поразка: зірки, вбиті вороги, зароблене й витрачене золото, найкраща вежа; місце для графіка k.

Панель намірів намальована одразу, щоб розкладка не змінювалася, але в Unity вона з'явиться на етапі 3, а графік k — після MVP.

Підказки для новачка на хвилях 1–3 (GDD вимагає їх, але текстів не дає) теж затверджуєш на макеті:
- Хвиля 1: «Вибери вежу внизу або клавішею 1–4 і постав її біля пунктиру».
- Хвиля 2: «Вежа — це стіна. Змусь Рій іти довшою дорогою».
- Хвиля 3: «Із наступної хвилі прийдуть Щити: Лазер б'є їх удвічі слабше».

### Крок 5. HUD і магазин

Гілка `feature/hud`.

**Інтерфейси**
- Меню «Rii → Зібрати ассети інтерфейсу» (`UiAssetsBuilder.Build`): імпортує TMP Essential Resources, створює статичні шрифтові атласи Exo 2 і `Assets/Data/UiTheme.asset`.
- `UiTheme`: `TMP_FontAsset Regular, Bold`, іконки веж за `TowerKind`, спрайти зірки й замка; `null` — тимчасова фігура з коду.
- `UiFactory(UiTheme)`: `Label`, `Button`, `Panel`, `Slider`, `Toggle`. У кнопок `Navigation.None`, тому Пробіл і Enter їх не натискають.
- `GameSpeed`: `bool IsPaused`, `bool IsFast`, `float Scale` (0 / 1 / 2), `event Action Changed`.
- `Hud.Init(Wallet, CoreLives, WaveCycle, TowerBuilder, GameSpeed, …)`; `ShopPanel`, `HintBar`.
- `CameraFitter` отримує відступи в пікселях макета замість клітинок: поле завжди між панелями.
- `TowerBuilder` і `CellHighlighter` не реагують, коли курсор над інтерфейсом. `LevelInput`: F — ×2.
- `DebugHud` видаляємо, G і K переїжджають у `DebugKeys` під `#if UNITY_EDITOR`.

**Тести EditMode**
- `GameSpeedTests`: `Fast_Doubles`, `Pause_ZeroEvenWhenFast`, `Resume_KeepsFast`.
- `UiThemeTests.Fonts_HaveUkrainianLetters` — «АБВГҐДЕЄЖЗИІЇЙ…ЬЮЯ», малі літери, «×», «—», «’», «« »».

**Тести PlayMode**, `HudTests`
- `ShowsGoldLivesWaveTimer` — «300», «20», «1 / 15», «20».
- `CardClick_SelectsTower`, `CardDisabled_WhenNotEnoughGold`.
- `ClickOnUi_DoesNotPlaceTower`.
- `SpaceAfterButtonClick_StartsWaveOnly` — ×2 не перемикається вдруге.
- `Hints_OnlyOnWaves1To3`.
- `Field_NotUnderHud_AtCommonAspects` — 16:9, 16:10, 4:3.

**Перевірка в Play mode**
- HUD збігається з макетом, у вікні будь-якого розміру не закриває поле.
- Картка сіріє, коли золота мало.
- ×2 і F прискорюють гру.

### Крок 6. Головне меню, вибір рівня, налаштування

Гілка `feature/menu`.

**Інтерфейси**
- `ISettingsStore { float GetFloat(string, float); void SetFloat(string, float); int GetInt(string, int); void SetInt(string, int); }`, реалізація `PlayerPrefsStore`.
- `GameSettings(ISettingsStore)`: `MusicVolume`, `EffectsVolume` (0–1, за замовчуванням 0,7), `Difficulty` (за замовчуванням Нормальна). Запис одразу після зміни.
- Сцена `MainMenu` — перша в Build Settings. `MainMenu` перемикає панелі: меню, вибір рівня, налаштування, автори.
- `SettingsPanel` — один для меню й паузи. Повноекранний режим вмикає через `Screen.fullScreenMode`, стан між запусками пам'ятає сам Unity.
- `GameSession` бере складність із `GameSettings`, якщо її не задав `Configure`.
- У Player Settings назва компанії `Rii` замість `DefaultCompany`: від неї залежить, де лежать налаштування.

Звуків ще немає, тому повзунки поки лише зберігають значення. До мікшера їх під'єднає етап 4.

**Тести EditMode**, `GameSettingsTests`
- `Defaults`, `SavedValues_AreReadBack`, `Volume_ClampedTo01`, `UnknownDifficulty_FallsBackToNormal`.

**Тести PlayMode**, `MainMenuTests`
- `Play_OpensLevelSelect`, `Level1_LoadsScene`, `Levels2And3_AreLocked`.
- `Hard_Wave1Has11Bits` — складність дійшла до хвиль.
- `Settings_BackReturnsToMenu`.

**Перевірка в Play mode**
- Меню → Грати → Складна → рівень 1: у першій хвилі 11 Бітів.
- Зміни гучність, вийди й запусти знову: значення збереглося.
- У зібраній грі працюють «Вихід» і повноекранний режим.

### Крок 7. Пауза, перемога й поразка

Гілка `feature/pause-result`.

**Інтерфейси**
- `EscapeRule.Decide(bool settingsOpen, bool paused, bool towerSelected, bool finished)` → `CloseSettings | Resume | Deselect | Pause | None`, саме в такому порядку. Після кінця рівня — `None`.
- `StarRating.For(int lives, int maxLives)`: 0 за поразку, 1 за перемогу, 2 від 50% життів, 3 без втрат.
- `Wallet`: `TotalEarned`, `TotalSpent` (стартове золото не рахується).
- `SessionStats(GameEvents)`: `Kills`, `float DamageBy(TowerKind)`, `TowerKind? BestTower`. За рівної шкоди — раніший у `TowerKind`, без шкоди — `null`, на екрані «—».
- `GameSession.Restart()`, `GameSession.ExitToMenu()`: обидва повертають `Time.timeScale` = 1; те саме робить `OnDestroy`.
- На паузі й після кінця рівня `LevelInput` не приймає нічого, крім Esc.

**Тести EditMode**
- `EscapeRuleTests` — п'ять результатів і пріоритет «спершу зняти вибір, потім пауза».
- `StarRatingTests`: 0 → 0, 1 → 1, 9 → 1, 10 → 2, 19 → 2, 20 → 3 (із 20).
- `SessionStatsTests`: `BestTower_ByDamage`, `NoDamage_Null`, `Kills_Counted`.
- `WalletTests.Totals_ExcludeStartGold`.

**Тести PlayMode**, `PauseAndResultTests`
- `Pause_StopsEnemiesAndTimer`, `Paused_ClicksAndSpaceIgnored`.
- `EscWithSelection_DeselectsFirst`.
- `ExitToMenu_FromPauseAndFast_TimeScaleIsOne`.
- `Defeat_ShowsStats`, `Victory_ShowsStars` — перемога з 20 життями дає 3 зірки.

**Перевірка в Play mode** — сценарії GDD
- T7: пауза, налаштування, вихід у меню.
- T8: перемога на 15-й хвилі й поразка, правильні екран і статистика.

### Крок 8. Закриття етапу

Гілка `feature/stage-2-close`.

- `FullLevelTests.Level1_AllWavesFinish`: 15 хвиль на прискореній грі, усіх ворогів знищує тест. Очікуємо `Victory` і боса рівно один раз.
- Збірка для Windows, знімки всіх екранів поруч із макетом.
- Короткий перелік для Сафронова: які сценарії T1–T8 уже можна проходити. T3 — без панелі намірів, T4–T6 ще рано.
- Тег `etap-2`.

---

## Не входить в етап 2

| Що | Коли |
|---|---|
| Теплокарта, Директор, панель намірів, індикатор стану | етап 3 |
| Звуки, музика, Bloom, частинки | етап 4, якщо лишиться час |
| Покращення й продаж веж (панель вежі, U / S) | після MVP |
| Графік k, збереження зірок, рівні 2 і 3, шар F3 | після MVP |
| Фінальні спрайти й іконки | Сюсюков; підставляються в конфіги та `UiTheme` |

## Питання, що лишаються на етап 3

1. Як Директор ділить бюджет між типами поза контрпіком: за частками з пункту 4 чи інакше?
2. Що робити із залишком бюджету, на який нікого не купиш?
3. Теплокарта «нормована до 0–100»: відносно найнебезпечнішої клітинки чи з обрізанням на 100? Навпіл ділимо сире значення чи нормоване?
4. «Нагорода за ворогів +10%» діє лише на наступну хвилю чи накопичується?
