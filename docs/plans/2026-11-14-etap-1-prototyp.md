# Етап 1 «Прототип»: план реалізації

**Мета.** Вежі ставляться на сітку, вороги обходять їх за A*, працюють хвилі, золото й життя (GDD, «План розробки», етап 1).

**Архітектура.** Чиста логіка (сітка, A*, правила розміщення, гаманець, життя, бій, хвилі) живе в окремій збірці `Rii.Logic` без `MonoBehaviour`. Її покривають EditMode-тести. Сценний шар `Rii.Game` лише показує стан і передає ввід. Модулі спілкуються через C#-події, як вимагає GDD («Технології та архітектура»).

**Технології.** Unity 6.3 LTS, 2D URP, C#, Input System, Unity Test Framework (NUnit).

**Джерело вимог.** `GDD-Rii.docx` у корені репозиторію.

**Оцінка з GDD.** Задачі розробника на етапі 1: 2 + 4 + 4 + 3 + 4 = 17 год, плюс запас ~20%.

---

## Рішення 14.11.2026 там, де GDD мовчить

| Питання | Рішення |
|---|---|
| Рух ворогів | Лише 4 напрямки, без діагоналей. Вхід у клітинку коштує 10, як у формулі GDD `cost = 10 + α × danger` |
| Вхід і Ядро на «Шлюзі» | Вхід — клітинка (0, 4), Ядро — (15, 4): середина лівого й правого краю. На них будувати не можна |
| Вежа під час атаки | Не можна ставити на клітинку з ворогом і так, щоб будь-який ворог на полі втратив шлях до Ядра |
| Постріл Лазера | Миттєвий промінь: шкода в момент пострілу, лінію видно ~0,1 с |
| Інтервал спавну | 0,8 с між ворогами; значення лежить у конфігу хвиль |
| Вибір цілі | Ворог, якому лишилося найменше йти маршрутом до Ядра |
| +25 золота за хвилю | Нараховується, коли хвиля скінчилася, а Ядро ще живе, навіть якщо хтось прорвався |

## Технічні рішення

- **Підпапка `Rii/`.** Unity-проєкт лежить у `game-lab/Rii/`, бо Hub створює цю папку сам. У корені репозиторію лишаються GDD, `docs/`, `.gitignore` і `.gitattributes`.
- **Unity 6.3 LTS.** Беремо найновіший патч 6000.3.x у Hub. Підтримка Unity 6.0 LTS закінчилася в жовтні 2026.
- **Меню «Rii → Зібрати сцену прототипу».** Воно створює сцену й ScriptableObject-и з числами GDD. Наявні ассети даних меню не перезаписує, тож підкручені числа зберігаються. Сцену `Level1_Gateway` воно щоразу збирає заново, тому на етапі 1 її руками не правимо.
- **Тимчасова графіка.** Вежі й вороги — прості фігури, які малює код. У кожному конфігу є поле `Sprite`: фінальні спрайти Сюсюкова підставляються туди без змін у коді (ризик «Графіка не готова до інтеграції» з GDD).
- **Тимчасовий HUD.** Налагоджувальний текст через IMGUI: він показує кирилицю без окремого шрифту. Справжній HUD, магазин і меню робимо на етапі 2, спершу як макет у .pen.
- **Без статичного змінного стану.** У шаблоні вимкнено перезавантаження домену при вході в Play mode, тому статичні поля переживають перезапуск гри. Стан гри зберігаємо лише в екземплярах.
- **Ввід.** Input System, на етапі 1 — напряму через `Mouse.current` і `Keyboard.current`. Гарячі клавіші 1–4, U/S, F, Esc і скасування вибору ПКМ — етап 2, разом із магазином. Поки що вибрано завжди Лазер.
- **Гілки.** На кожен крок — окрема гілка `feature/...`. Вона зливається в `main` через `--no-ff`, коли тести зелені й перевірку в Play mode підтверджено. `main` завжди збирається.
- **GitHub.** Віддалений репозиторій створюємо окремим кроком: потрібні назва, приватність і доступ для викладача.

## Як перевіряємо тести й консоль

- У `Rii.Editor` є два помічники:
  - дзеркало консолі пише всі повідомлення Console і помилки компіляції в `Rii/Logs/rii-console.log` і очищає файл при вході в Play mode;
  - звіт тестів після кожного запуску Test Runner записує підсумок у `Rii/Logs/rii-tests.txt`.
  
  Папка `Logs/` у `.gitignore`.
- Unity компілює код, коли переходиш у її вікно. Після кожного кроку:
  1. відкрити Unity;
  2. Window → General → Test Runner → EditMode → Run All;
  3. пройти перевірку в Play mode зі списку кроку.
- Тести пишемо в тому самому кроці, що й код. У Unity тест на ще не наявний тип ламає компіляцію всього проєкту, тому окремого «червоного» запуску немає.
- Коли редактор закрито, EditMode-тести можна прогнати в batchmode:
  `Unity.exe -batchmode -projectPath Rii -runTests -testPlatform EditMode -testResults Logs/editmode.xml`.

## Структура

```
game-lab/
  GDD-Rii.docx, GDD-Rii.pdf
  docs/plans/                    цей план
  Rii/                           Unity-проєкт
    Assets/
      Art/                       графіка й звуки (Сюсюков)
      Data/                      ScriptableObject: рівень, вежі, вороги, хвилі
      Scenes/Level1_Gateway.unity
      Prefabs/                   з етапу 2, коли з'явиться графіка
      Settings/                  URP-ассети з шаблону
      Scripts/Logic/             Rii.Logic: Grid, Navigation, Combat, Economy, Waves
      Scripts/Game/              Rii.Game: GameSession, Config, Grid, Towers, Enemies, Waves, UI
      Scripts/Editor/            Rii.Editor: будівник сцени, дзеркало консолі, звіт тестів
      Tests/EditMode/            Rii.Tests.EditMode
      Tests/PlayMode/            Rii.Tests.PlayMode
```

`Rii.Logic` використовує з Unity лише `Vector2Int`, `Vector2` і `Mathf`. `MonoBehaviour`, `GameObject` і `Time` у ній заборонені.

## Ризикові випадки

Тести на кожен випадок входять до відповідного кроку.

1. Вежу ставлять на клітинку, куди якраз заходить ворог. Очікуємо `EnemyOnCell`, золото не списується (крок 4).
2. Дві вежі вбивають ворога в одному кадрі. `EnemyKilled` і нагорода спрацьовують рівно один раз (крок 6).
3. Ядро гине посеред хвилі. `Defeat` настає один раз, +25 не нараховується, спавн зупиняється, наступних хвиль немає (крок 7).
4. Останній ворог хвилі не гине, а доходить до Ядра. Хвиля все одно завершується (крок 7).
5. Золота рівно на вежу — вежа ставиться. Золота на 1 менше — не ставиться, і сума не змінюється (крок 4).

---

### Крок 0. Встановлення (робиш ти)

1. Встановити Unity Hub, увійти в Unity ID, активувати Personal-ліцензію.
2. Installs → Install Editor → **Unity 6.3 LTS** (6000.3.x). Windows Build Support (Mono) зазвичай уже входить. IDE за бажанням: Visual Studio Community як модуль Hub або Rider.
3. New project → шаблон **Universal 2D** → Project name `Rii`, Location `D:\programming\projects\game-lab` → Create.
4. Дочекатися першого відкриття. Редактор можна не закривати.

### Крок 1. Каркас: репозиторій, збірки, інструменти перевірки (GDD: «Проєкт Unity, репозиторій, структура папок», 2 год)

Гілка: `main`, початковий коміт.

**Файли**
- Створити `.gitignore`: стандартний для Unity, шляхи з префіксом `Rii/`.
- Створити `.gitattributes`: LFS для `*.png *.wav` (вимога GDD) і `*.ogg *.mp3 *.ttf *.otf` на майбутнє.
- Створити asmdef-и:
  - `Rii.Game`;
  - `Rii.Editor` (лише Editor) → Game, `Unity.RenderPipelines.Universal.Runtime`, `Unity.RenderPipelines.Universal.2D.Runtime` (там `Light2D`);
  - `Rii.Editor.TestReport` (лише Editor) → `UnityEditor.TestRunner`, `UnityEngine.TestRunner`, NUnit;
  - `Rii.Tests.EditMode` → Game, NUnit.
  
  `Rii.Logic` з'являється в кроці 2, `Rii.Tests.PlayMode` — у кроці 8, разом із першим кодом для них: збірка без скриптів дає попередження в консолі.
- Тест `LevelConfigTests.Defaults_MatchGddLevel1` перевіряє числа рівня 1 з GDD і заодно те, що звіт тестів пишеться.
- Створити скрипти:
  - `Scripts/Editor/ConsoleMirror.cs`, `TestReportWriter.cs`, `PrototypeSceneBuilder.cs`;
  - `Scripts/Game/GameSession.cs` — корінь композиції, поки порожній;
  - `Scripts/Game/Config/LevelConfig.cs` — 16 × 9, вхід (0, 4), Ядро (15, 4), 300 золота, 20 життів.
- Видалити `SampleScene` і Readme/TutorialInfo з шаблону, якщо вони є.

**Звірити.** У `Packages/manifest.json` є `com.unity.inputsystem` і `com.unity.test-framework`. Active Input Handling — «Input System Package (New)» або «Both».

**Перевірка в Play mode**
- Rii → Зібрати сцену прототипу: відкривається `Level1_Gateway`, а в `Assets/Data/` з'являється `Level1.asset`.
- Play: темно-синій екран.
- Консоль чиста, Test Runner відкривається без помилок.

### Крок 2. Сітка 16 × 9 (GDD: «Сітка і лабіринт»)

Гілка `feature/grid`.

**Логіка.** `Rii.Grid.GridMap`
- Конструктор: `GridMap(int width, int height, Vector2Int entrance, Vector2Int core)`. Вхід і Ядро мають бути всередині поля й різними, інакше `ArgumentException`.
- Властивості: `Width`, `Height`, `Entrance`, `Core`.
- Методи:
  - `IsInside(c)`;
  - `IsBlocked(c)` — на клітинці вежа;
  - `IsReserved(c)` — вхід або Ядро;
  - `IsWalkable(c)` — клітинка в полі й без вежі;
  - `SetBlocked(c, bool)`;
  - `Neighbours(c)` — 4 сусіди у фіксованому порядку: →, ↑, ←, ↓.

**Тести `GridMapTests`**
- `New_Level1Values_Is16x9WithEntranceAndCore`
- `IsInside_Bounds`: (−1, 0), (16, 0), (0, 9) → false; (15, 8) → true.
- `IsReserved_EntranceAndCore_True`
- `SetBlocked_TogglesWalkable`
- `Neighbours_Corner_ReturnsTwo`
- `Neighbours_Middle_FourInFixedOrder`
- `New_EntranceOutside_Throws`

**Сцена.** `GridView` малює клітинки з проміжками, маркери входу і Ядра. `CellHighlighter` підсвічує клітинку під мишею. Камера вміщує поле з полями під майбутній HUD.

**Перевірка в Play mode**
- Поле 16 × 9 по центру.
- Ліворуч у 5-му рядку — маркер входу, праворуч у тому ж рядку — Ядро.
- Клітинка під мишею підсвічується, поза полем підсвітки немає.

### Крок 3. A* і прогноз маршруту (GDD: «Навігатор»; задача «A* і рух ворогів маршрутом», частина 1)

Гілка `feature/pathfinding`.

**Логіка.** `Rii.Navigation.Pathfinder.FindPath(GridMap grid, Vector2Int from, Vector2Int to, Func<Vector2Int, float> enterCost = null) → List<Vector2Int>`
- `null` означає, що шляху немає. Знайдений шлях містить і `from`, і `to`.
- За замовчуванням вхід у клітинку коштує 10. На етапі 3 сюди підключиться `10 + α × danger`.
- Евристика — манхеттенська відстань × 10. Вона допустима, бо вхід у клітинку коштує щонайменше 10. Якщо `enterCost` поверне менше 10, метод кидає `ArgumentException`.
- Відкритий список — лінійний пошук: клітинок щонайбільше 180, тож купа не потрібна, а в .NET Standard 2.1 немає `PriorityQueue`.
- Нічия розв'язується так: менше f, потім менше h, потім раніше додана клітинка. Тому шлях детермінований.

**Тести `PathfinderTests`** (перші три — з розділу «Тестування» GDD)
- `EmptyField_FindsStraightPath`: 16 клітинок, усі в рядку 4.
- `AvoidsTowers`: стіна x = 7, y = 0…7. Шлях проходить через (7, 8) і не містить заблокованих клітинок.
- `FullyBlocked_ReturnsNull`: стіна x = 7, y = 0…8.
- `Path_IsFourConnected`: сусідні клітинки шляху на манхеттенській відстані 1.
- `SameInput_SamePath`
- `EnterCost_MakesRouteDetour`: клітинки рядка 4 з x = 3…12 коштують 1000, шлях їх обходить. Це підготовка до теплокарти.
- `FromEqualsTo_SingleCell`
- `EnterCostBelowBase_Throws`

**Сцена.** `RoutePreview` малює пунктир із точок у центрах клітинок, від входу до Ядра.

**Перевірка в Play mode.** Від входу до Ядра йде пряма пунктирна лінія.

### Крок 4. Розміщення веж, перевірка проходу, золото (GDD: «Сітка і лабіринт», «Економіка»; сценарій T1)

Гілка `feature/placement`.

**Логіка**
- `Rii.Grid.PlacementRules.Check(GridMap grid, Vector2Int cell, IReadOnlyCollection<Vector2Int> enemyCells) → PlacementResult`
  - Результати перевіряються в такому порядку: `OutOfBounds`, `Reserved`, `Occupied`, `EnemyOnCell`, `BlocksPath`, `Ok`.
  - Метод тимчасово блокує клітинку й шукає шлях від входу до Ядра та від кожної клітинки з `enemyCells` до Ядра. Потім знімає блок.
  - `enemyCells` — це поточна й наступна клітинка кожного ворога.
- `Rii.Economy.Wallet(int startGold)`
  - Члени: `Gold`, `CanAfford(int)`, `TrySpend(int) → bool`, `Add(int)`, `event Action<int> Changed`.
  - Від'ємна сума → `ArgumentOutOfRangeException`.
- `Rii.GameEvents`: `event Action<Vector2Int, TowerKind> TowerPlaced` (у GDD — OnTowerPlaced). `TowerKind` = { Laser, Impulse, Lag, Miner }.

**Тести**
- `PlacementRulesTests`
  - `FreeCell_Ok`, `Entrance_Reserved`, `Core_Reserved`, `Outside_OutOfBounds`, `TowerCell_Occupied`.
  - `LastGapInWall_BlocksPath`: стіна x = 7, y = 0…7, ставимо в (7, 8).
  - `Check_NeverChangesGrid`
  - `CellUnderEnemy_EnemyOnCell`
  - `EnclosesEnemy_BlocksPath`: ворог у (3, 0), вежі в (2, 0) і (4, 0), ставимо в (3, 1).
- `WalletTests`
  - `TrySpend_ExactAmount_SucceedsToZero`
  - `TrySpend_NotEnough_FalseAndUnchanged`
  - `Add_RaisesChanged`
  - `NegativeAmount_Throws`

**Сцена**
- `TowerConfig` для Лазера: шкода 10, 2 постріли/с, дальність 3, ціна 100.
- `TowerBuilder` обробляє ЛКМ: `Check`, `TrySpend`, `SetBlocked`, потім показує фігуру вежі й викликає `TowerPlaced`.
- Підсвітка клітинки зелена або червона. Червона — і тоді, коли не вистачає золота.
- `RoutePreview` перераховує маршрут після `TowerPlaced`.
- `DebugHud` показує золото й має кнопку «+500 золота» (лише для налагодження).

**Перевірка в Play mode (T1)**
- На старті 300 золота. Вежа ставиться, золото зменшується на 100, пунктир її обходить.
- Обставити вхід вежами в (1, 4) і (0, 3): третя клітинка (0, 5) червона, вежа не ставиться, золото лишається 100.
- Коли золота 0, будь-яка клітинка червона.

### Крок 5. Вороги йдуть маршрутом (GDD: «Навігатор», «Життя і прогресія»; сценарій T2)

Гілка `feature/enemies`.

**Логіка**
- `Rii.Combat.RouteFollower`
  - Конструктор: `RouteFollower(IReadOnlyList<Vector2Int> path)`.
  - Властивості:
    - `Position` (`Vector2`) — у координатах клітинок, центр клітинки = (x, y);
    - `CurrentCell` — остання досягнута клітинка;
    - `NextCell` — клітинка, куди ворог іде зараз;
    - `ReachedEnd`;
    - `RemainingPathLength` — у клітинках.
  - Методи: `Advance(float distanceCells)` і `Reroute(IReadOnlyList<Vector2Int> pathFromNextCell)`. Якщо `path[0] ≠ NextCell`, `Reroute` кидає `ArgumentException`.
  - Рух задається відстанню, а не часом, щоб сповільнення з етапу 2 лягло без змін.
- `Rii.Economy.CoreLives(int max)`
  - Члени: `Current`, `Max`, `IsDepleted`, `Lose(int)` (не опускається нижче 0), `event Action<int> Changed`.
  - `event Action Depleted` спрацьовує рівно один раз.

**Тести**
- `RouteFollowerTests` (шлях (0, 4) → (1, 4) → (2, 4))
  - `Advance_Half_BetweenFirstCells`: позиція (0.5, 4), `CurrentCell` (0, 4), `NextCell` (1, 4).
  - `Advance_OverSeveralCells_OneCall`
  - `Advance_PastEnd_ReachedEndAtLastCell`
  - `RemainingPathLength_Decreases`: 2,0 на старті, 1,5 після `Advance(0.5)`.
  - `Reroute_GoesToNextCellThenNewPath`
  - `Reroute_WrongStart_Throws`
- `CoreLivesTests`
  - `Lose_One`
  - `Lose_Five_Boss`
  - `Lose_BelowZero_ClampsAndDepletedOnce`

**Сцена**
- `EnemyConfig` для Біта: HP 30, 2 клітинки/с, нагорода 5, ціна в бюджеті 10, α = 1,0, забирає 1 життя.
- `Enemy` рухає `transform`, `EnemyRegistry` тримає список живих ворогів і їхні клітинки, `EnemySpawner` випускає ворога на вході.
- Після `TowerPlaced` кожен ворог отримує новий шлях від `NextCell`.
- Ворог, що дійшов до Ядра, забирає життя і зникає.
- HUD показує життя. Тимчасова кнопка «Тестовий Біт».

**Перевірка в Play mode (T2)**
- Біт іде пунктиром.
- Вежа попереду на його маршруті: він обходить її без застрягань і без смикання туди-назад.
- Клітинка під Бітом і та, куди він заходить, червоні.
- Біт дійшов до Ядра: життя 20 → 19.

### Крок 6. Лазер стріляє (GDD: задача «Лазер, снаряди, HP ворогів», 3 год)

Гілка `feature/laser`.

**Логіка**
- `Rii.Combat.Health(float max)`
  - Члени: `Current`, `Max`, `IsDead`. Смерть повідомляє `Enemy` після події про шкоду, щоб останній постріл потрапив у статистику хвилі.
  - `TakeDamage(float) → float` повертає застосовану шкоду; для мертвого ворога — 0.
- `Rii.Combat.ITargetable` { `Vector2 Position`; `float RemainingPathLength`; `bool IsAlive` }.
- `TargetSelector.ClosestToCore<T>(Vector2 from, float range, IEnumerable<T> candidates) where T : class, ITargetable → T`
  - Якщо нікого немає — `null`.
  - Межа дальності включна.
  - За рівності вибирається перший у списку.
- `Rii.Combat.FireCooldown(float shotsPerSecond)`: `Tick(float dt)`, `IsReady`, `Consume()`. На старті вежа готова стріляти.
- `GameEvents`:
  - `EnemyDamaged(EnemyDamage)` з полями `Vector2Int Cell`, `TowerKind Source`, `float Amount` (у GDD — OnEnemyDamaged). На етапі 3 з нього живитимуться теплокарта й контрпік.
  - `EnemyKilled`.

**Тести**
- `HealthTests`
  - `Bit_DiesAfterThreeLaserHits`
  - `TakeDamage_AfterDeath_Zero`
  - `Overkill_ReturnsRemainingAndClampsToZero`
- `TargetSelectorTests`
  - `PicksLeastRemainingPath_NotNearest`
  - `IgnoresOutOfRange`
  - `RangeBoundary_Inclusive` (рівно 3,0)
  - `IgnoresDead`
  - `NoCandidates_Null`
- `FireCooldownTests`
  - `StartsReady`
  - `TwoPerSecond_ReadyEveryHalfSecond`
  - `Consume_NotReadyUntilInterval`

**Сцена**
- `LaserTower` щокадру викликає `Tick`. Якщо вежа готова і ціль є, вона завдає шкоду, на ~0,1 с малює промінь і викликає `EnemyDamaged`.
- Над ворогом — `HpBar`.
- Смерть ворога: `wallet.Add(reward)`, `EnemyKilled`, ворог зникає.
- Наведення на вежу показує коло її дальності.

**Перевірка в Play mode**
- Лазер б'є Бітів променем, смужка HP зменшується.
- Після 3 пострілів Біт зникає, золото +5.
- Коли Бітів кілька, Лазер б'є переднього.
- Наведення на вежу показує коло радіусом 3 клітинки.

### Крок 7. Хвилі, фази, перемога й поразка (GDD: задача «Хвилі, спавнер, золото, життя», 4 год)

Гілка `feature/waves`.

**Логіка**
- `Rii.Waves.WaveRules`: `TotalWaves` 15, `BuildTime` 20, `SpawnInterval` 0,8, `WaveClearBonus` 25, `BaseBudget` 100, `BudgetPerWave` 40. Метод `BaseBudgetFor(int wave)` = 100 + 40 × (wave − 1).
- `Rii.Waves.IWavePlanner { IReadOnlyList<EnemyKind> Plan(int wave); }`
  - `BitsOnlyPlanner(WaveRules, int bitCost)` повертає `BaseBudgetFor(wave) / bitCost` Бітів. Це тимчасове рішення з k = 1; на етапі 3 його замінить Директор.
  - `EnemyKind` = { Bit, Jumper, Shield, Swarm, Boss }.
- `Rii.Waves.WaveCycle(WaveRules, IWavePlanner, Wallet, CoreLives)`
  - `Phase` = { Build, Attack, Victory, Defeat }.
  - Властивості: `Wave`, `BuildTimeLeft`.
  - Методи: `Tick(float dt)`, `StartWaveNow()`, `NotifyEnemyResolved()`.
  - Події: `PhaseChanged`, `WaveStarted(int)`, `WaveEnded(int)` (у GDD — OnWaveEnded; на етапі 3 тут підключиться «Хід Рою»), `SpawnRequested(EnemyKind)`.

**Тести**
- `WaveRulesTests`
  - `Wave1_Budget100`
  - `Wave15_Budget660`
- `BitsOnlyPlannerTests`
  - `Wave1_TenBits`
  - `Wave2_FourteenBits`
- `WaveCycleTests`
  - `Starts_Build_Wave1_Timer20`
  - `BuildTimerExpires_StartsAttack`
  - `StartWaveNow_InBuild_StartsAttack`
  - `StartWaveNow_InAttack_Ignored`
  - `Attack_FirstSpawnAtOnce_ThenEvery0_8s`
  - `Attack_SpawnsExactlyPlannedCount`
  - `LargeDt_SpawnsCatchUp`
  - `NotEndedUntilAllSpawnedAndResolved`
  - `AllResolved_Bonus25_NextBuildWave2_WaveEndedOnce`
  - `LastEnemyReachesCore_WaveStillEnds`
  - `LivesDepleted_DefeatOnce_NoBonus_NoMoreSpawns`
  - `Wave15Resolved_Victory`

**Сцена**
- `WaveRunner` тікає з `Time.deltaTime` і передає `SpawnRequested` у `EnemySpawner`. Коли ворога вбито або він дійшов до Ядра, викликає `NotifyEnemyResolved`.
- HUD показує:
  - хвилю «n / 15», фазу й таймер;
  - кнопку «Почати хвилю», яку дублює Пробіл;
  - текст «Перемога» або «Поразка» з кнопкою «Ще раз» (перезавантажує сцену).

**Перевірка в Play mode**
- Через 20 с атака починається сама. Пробіл починає її раніше.
- Хвиля 1 — 10 Бітів з інтервалом 0,8 с. Після останнього: +25 золота і хвиля 2 з 14 Бітів.
- Вежі можна ставити й під час атаки.
- Пропустити 20 Бітів → «Поразка».
- Пройти всі хвилі → «Перемога». Для швидкої перевірки можна тимчасово поставити 3 хвилі в `WaveConfig`.

### Крок 8. PlayMode-тест і закриття етапу

Гілка `feature/playmode-test`.

- `GameSession.Configure(LevelConfig, WaveConfig, TowerConfig[], EnemyConfig[])` дає зібрати сесію без сцени.
- `Tests/PlayMode/WavePlayModeTests.Wave1_SpawnsBudgetCount_ThenBuildPhase` — тест із розділу «Тестування» GDD:
  - сесію зібрано з коду, `Time.timeScale = 10`, веж немає;
  - очікуємо 10 заспавнених Бітів (100 / 10), потім `Phase.Build` і `Wave == 2`;
  - тест обмежено 30 с реального часу.
- Прибирання, `main` збирається, ставимо тег `etap-1`.

**Перевірка**
- EditMode і PlayMode тести зелені.
- 3–4 хвилі в Play mode проходять без помилок.
- Консоль чиста.

---

## Не входить в етап 1

| Що | Коли |
|---|---|
| Імпульс, Лаг, Майнер; Стрибун, Щит, Рій, бос | етап 2 |
| HUD, магазин, меню, пауза, ×2, гарячі клавіші (спершу макети в .pen) | етап 2 |
| Теплокарта, Директор, панель намірів | етап 3 |
| Windows-білд | етап 4 |

## Питання на наступні етапи

GDD на них не відповідає. Їх треба вирішити до початку відповідного етапу.

1. **Етапи 2–3.** Як Директор купує ворогів поза контрпіком: які типи доступні з якої хвилі й у якій пропорції? Сценарій T3 натякає, що до 4-ї хвилі Щитів немає.
2. **Етап 3.** `B = B₀ × k` — дробове число. Округлювати вниз? Що робити із залишком бюджету, на який не купиш жодного ворога?
3. **Етап 3.** Теплокарта «нормована до 0–100»: відносно найнебезпечнішої клітинки чи з обрізанням на 100? Навпіл ділимо сире значення чи нормоване?
4. **Етап 3.** «Нагорода за ворогів +10%» при домінуванні діє лише на наступну хвилю чи накопичується?
5. **Після MVP.** Апгрейд «ще +40%» рахується від базового значення (разом +80%) чи від рівня 2 (×1,96)? Що є головним параметром Лагу й Майнера?
6. **Етап 2.** Імпульс вибухає радіусом 1,5 навколо цілі (при дальності 2,5) чи б'є хвилею навколо самої вежі?
7. **Етап 2.** Ворог «Рій»: «8 × 8 штук» — це 8 HP у кожного з 8 ворогів групи? Група виходить разом? Назва збігається з назвою всієї армії — залишаємо?
8. **Етап 2.** Зірки й відкриття рівнів стоять у списку «Після MVP», а екрани вибору рівня й перемоги в MVP мають зірки. Що показуємо в MVP?
