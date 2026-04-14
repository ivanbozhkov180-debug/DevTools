# DevTools - Структура проекта

```
mod/
├── README.md              # 📖 Основная документация (русский)
├── SETUP.md              # ⚙️ Подробная инструкция по настройке путей DLL
├── QUICKSTART.md         # ⚡ Быстрая инструкция для начала
├── .gitignore            # 🔒 Файлы, которые не коммитить
│
└── DevTools/             # 📁 Основная папка проекта
    ├── DevTools.csproj   # 🔧 Файл проекта (обновить пути!)
    │
    ├── DevToolsPlugin.cs         # 🎮 Основной класс плагина BepInEx
    │                             # - Инициализация плагина
    │                             # - Управление Harmony патчами
    │                             # - Привязка горячих клавиш (F7)
    │
    ├── DevToolsUI.cs             # 🎨 Пользовательский интерфейс
    │                             # - Создание Canvas и Panel
    │                             # - Переключатели (Toggles)
    │                             # - Кнопки (Buttons)
    │                             # - Обновление статуса
    │
    ├── DevToolsFeatures.cs       # ⚡ Функциональность и Harmony патчи
    │                             # - SetInfiniteStamina() - бесконечная стамина
    │                             # - SetGodMode() - неуязвимость
    │                             # - SpawnItem() - создание предметов
    │                             # - Harmony патчи для игры
    │
    └── Properties/
        └── AssemblyInfo.cs       # ℹ️ Информация о сборке версии
```

## 📝 Описание файлов

### DevToolsPlugin.cs
Точка входа для BепInEx плагина. Здесь:
- `Awake()` - инициализация плагина
- Применение Harmony патчей
- Создание UI
- Обработка горячих клавиш (**Home**)

### DevToolsUI.cs
Создает в-игровой интерфейс. Код создает:
- Невидимый Canvas поверх всего
- Панель с темным фоном
- Переключатели для функций
- Кнопки для действий
- Управление видимостью меню (F7)

### DevToolsFeatures.cs
Реализует все функции:
- `InfiniteStaminaEnabled` - флаг для бесконечной стамины
- `GodModeEnabled` - флаг для неуязвимости
- Harmony патчи перехватывают методы игры для модификации поведения

## 🔨 Как компилировать

1. **Обновить пути** в DevTools.csproj (см. SETUP.md)
2. **Открыть в Visual Studio** → DevTools.csproj
3. **Build → Rebuild Solution**
4. **Найти DLL**: `bin\Release\DevTools.dll`
5. **Копировать в** `Lethal Company\BepInEx\plugins\`

## 🎮 Использование в игре

- **Home** - открыть/закрыть меню
- **Infinite Stamina** - чекбокс для бесконечной стамины
- **God Mode** - чекбокс для неуязвимости
- **Spawn Item** - кнопка для создания предмета
- **Close** - кнопка для закрытия меню

## 🚀 Добавить новую функцию

### Пример: Добавить функцию "Полет"

**1. В DevToolsFeatures.cs:**
```csharp
public static bool FlightEnabled { get; private set; } = false;

public static void SetFlight(bool enabled)
{
    FlightEnabled = enabled;
}

[HarmonyPatch(typeof(PlayerControllerB), "Update")]
public class FlightPatch
{
    [HarmonyPostfix]
    public static void Postfix(PlayerControllerB __instance)
    {
        if (!DevToolsFeatures.FlightEnabled) return;
        
        // Ваш код для полета
        Vector3 moveDir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) moveDir += __instance.transform.forward;
        if (Input.GetKey(KeyCode.S)) moveDir -= __instance.transform.forward;
        // ... и т.д.
    }
}
```

**2. В DevToolsUI.cs в CreateUI():**
```csharp
Toggle flightToggle = CreateToggle(panelGO, "Flight", false);
flightToggle.onValueChanged.AddListener(DevToolsFeatures.SetFlight);
```

**3. Перекомпилировать и переустановить**

## 📚 Полезные ссылки

- BepInEx документация: https://docs.bepinex.dev/
- Harmony документация: https://harmony.pardeike.net/
- Lethal Company API (примеры): https://lethal-company.thunderstore.io/

## 💡 Советы

- Всегда проверяйте `BepInEx\LogOutput.log` при ошибках
- Используйте `DevToolsPlugin.Logger.LogInfo()` для логирования
- Harmony может патчить методы для добавления функциональности
- Используйте `DontDestroyOnLoad()` чтобы UI сохранялся между сценами

---

**Удачи с разработкой мода! 🚀**
