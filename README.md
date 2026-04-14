# DevTools - Lethal Company Mod

Мод для Lethal Company с инструментами разработки (dev tools).

## Функциональность

- **Бесконечная витальность** - Владелец мода получает неограниченную стамину
- **God Mode** - Неуязвимость к урону
- **Спавнить вещи** - Создавать предметы перед собой

## Требования

- Lethal Company (установленная игра)
- BepInEx 5.x или выше
- .NET 4.7.2+ для компиляции

## Установка

### Шаг 1: Установить BepInEx

1. Скачайте [BepInEx](https://github.com/BepInEx/BepInEx/releases) (v5.4.x для Windows)
2. Распакуйте архив в папку игры:
   ```
   C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\
   ```
3. Запустите игру один раз через Steam

### Шаг 2: Установить HarmonyLib

1. Скачайте [HarmonyLib BepInEx](https://github.com/BepInEx/HarmonyX/releases)
2. Распакуйте DLL файлы в `BepInEx\plugins\`

### Шаг 3: Компилировать и установить мод

1. Откройте `DevTools.csproj` в Visual Studio
2. Обновите пути к DLL файлам в `.csproj`:
   - Путь к `Assembly-CSharp.dll`
   - Путь к `BepInEx.dll`
   - Путь к другим Unity DLL файлам
3. Скомпилируйте проект (Release)
4. Скопируйте `DevTools.dll` из `bin\Release\` в папку `BepInEx\plugins\`

## Использование

После установки:
1. Запустите игру
2. Нажмите **Home** для открытия меню Dev Tools
3. Переключайте функции через чекбоксы:
   - Infinite Stamina
   - God Mode
4. Нажмите "Spawn Item" для создания предмета
5. Нажмите Home или "Close" для закрытия меню

## Требования к компиляции

### Обновить .csproj файл с правильными путями:

```xml
<Reference Include="Assembly-CSharp">
  <HintPath>PATH_TO_GAME\Lethal Company_Data\Managed\Assembly-CSharp.dll</HintPath>
</Reference>
```

Найти пути:
- **Lethal Company DLL**: `C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed\`
- **BepInEx DLL**: `BepInEx\core\BepInEx.dll`

## Структура кода

```
DevTools/
├── DevToolsPlugin.cs      # Основной класс плагина (BepInEx)
├── DevToolsUI.cs          # Пользовательский интерфейс
├── DevToolsFeatures.cs    # Функциональность и Harmony патчи
├── DevTools.csproj        # Файл проекта
└── Properties/
    └── AssemblyInfo.cs    # Информация о сборке
```

## Развитие мода

### Добавить новую функцию:

1. Добавьте зависимость в `DevToolsFeatures.cs`:
```csharp
public static void MyNewFeature()
{
    // Ваш код здесь
}
```

2. Добавьте кнопку/чекбокс в `DevToolsUI.cs`:
```csharp
Button myButton = CreateButton(panelGO, "My Feature");
myButton.onClick.AddListener(DevToolsFeatures.MyNewFeature);
```

3. Используйте Harmony для патчей игры:
```csharp
[HarmonyPatch(typeof(ClassName), "MethodName")]
public class MyPatch
{
    [HarmonyPrefix]
    public static bool Prefix() { ... }
}
```

## Отладка

Логи находятся в:
```
BepInEx\LogOutput.log
```

## Примечание

Этот мод предназначен только для тестирования и разработки. Используйте ответственно!

## Автор

DevTools Mod для Lethal Company
