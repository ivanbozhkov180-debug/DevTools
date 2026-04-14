# DevTools - Lethal Company Mod

[![GitHub license](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/yourusername/DevTools/blob/master/LICENSE)
[![GitHub issues](https://img.shields.io/github/issues/yourusername/DevTools.svg)](https://github.com/yourusername/DevTools/issues)
[![GitHub stars](https://img.shields.io/github/stars/yourusername/DevTools.svg)](https://github.com/yourusername/DevTools/stargazers)

Мод для Lethal Company с инструментами разработки (dev tools). Добавляет в-игровое меню с полезными функциями для тестирования и разработки.

## ✨ Функциональность

- **♾️ Бесконечная витальность** - Владелец мода получает неограниченную стамину
- **🛡️ God Mode** - Неуязвимость к урону
- **🎁 Спавнить вещи** - Создавать предметы перед собой
- **🎮 Удобный интерфейс** - Меню открывается клавишей Home

## 📋 Требования

- Lethal Company (установленная игра)
- BepInEx 5.x или выше
- .NET Framework 4.7.2+ для компиляции

## 🚀 Установка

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

## 🎮 Использование

После установки:
1. Запустите игру
2. Нажмите **Home** для открытия меню Dev Tools
3. Переключайте функции через чекбоксы:
   - Infinite Stamina
   - God Mode
4. Нажмите "Spawn Item" для создания предмета
5. Нажмите Home или "Close" для закрытия меню

## 🔧 Требования к компиляции

### Обновить .csproj файл с правильными путями:

```xml
<Reference Include="BepInEx">
  <HintPath>C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\BepInEx\core\BepInEx.dll</HintPath>
  <Private>False</Private>
</Reference>
<Reference Include="Assembly-CSharp">
  <HintPath>C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed\Assembly-CSharp.dll</HintPath>
  <Private>False</Private>
</Reference>
```

### Как скопировать правильный путь:

1. Откройте File Explorer
2. Перейдите в папку `Lethal Company_Data\Managed\`
3. Найдите нужный DLL файл
4. В адресной строке сверху выделите весь путь (Ctrl+L)
5. Скопируйте путь (Ctrl+C)
6. Вставьте в `.csproj` файл

## 🔨 Компиляция

После обновления путей:

### Способ 1: Visual Studio
1. File → Open → DevTools.csproj
2. Build → Rebuild Solution
3. DLL появится в `bin\Release\`

### Способ 2: Command Line
```powershell
cd C:\Users\newpc\Desktop\mod\DevTools
msbuild DevTools.csproj /p:Configuration=Release
```

## 📦 Установка скомпилированного мода

1. Найдите `DevTools.dll` в `bin\Release\`
2. Скопируйте в:
   ```
   Lethal Company\BepInEx\plugins\DevTools.dll
   ```
3. Запустите игру

## 📋 Отладка

Логи находятся в:
```
BepInEx\LogOutput.log
```

Там должны быть строки:
```
[Info   : DevTools mod loaded!
[Info   : Harmony patches applied successfully!
[Info   : DevTools UI initialized!
```

## 🚀 Развитие мода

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

## 📂 Структура кода

```
DevTools/
├── DevToolsPlugin.cs      # 🎮 Основной класс плагина (BepInEx)
├── DevToolsUI.cs          # 🎨 Пользовательский интерфейс
├── DevToolsFeatures.cs    # ⚡ Функциональность и Harmony патчи
├── DevTools.csproj        # 🔧 Файл проекта
└── Properties/
    └── AssemblyInfo.cs    # ℹ️ Информация о сборке
```

## ⚠️ Примечание

Этот мод предназначен только для тестирования и разработки. Используйте ответственно!

## 📄 Лицензия

Этот проект распространяется под лицензией MIT. См. файл `LICENSE` для подробностей.

## 🤝 Вклад в проект

1. Fork проект
2. Создайте feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit изменения (`git commit -m 'Add some AmazingFeature'`)
4. Push в branch (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📞 Поддержка

Если у вас возникли проблемы:
1. Проверьте `BepInEx\LogOutput.log`
2. Убедитесь, что пути в `.csproj` корректны
3. Создайте Issue на GitHub

---

**Удачи с Lethal Company! 🎮**
