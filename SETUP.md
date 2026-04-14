# Инструкция по настройке путей к DLL файлам

Перед компиляцией мода необходимо обновить файл `DevTools.csproj` с правильными путями к DLL файлам.

## Где найти DLL файлы

### 1. Летал Компании (Assembly-CSharp и другие Unity DLL)
Обычно находятся здесь:
```
C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed\
```

Нужные файлы:
- `Assembly-CSharp.dll` - основной код игры
- `UnityEngine.CoreModule.dll` - базовый Unity
- `UnityEngine.UI.dll` - UI система Unity
- `Unity.TextMeshPro.dll` - текстовая система

### 2. BepInEx файлы
После распаковки BepInEx в папку игры:
```
Lethal Company\BepInEx\core\BepInEx.dll
```

### 3. HarmonyLib (для патчей)
После установки:
```
Lethal Company\BepInEx\plugins\0Harmony.dll
```

## Как обновить пути в .csproj

1. Откройте файл `DevTools\DevTools.csproj` в текстовом редакторе или Visual Studio
2. Найдите секцию `<ItemGroup>` с `<Reference>`
3. Замените пути примерно так:

```xml
<Reference Include="BepInEx">
  <HintPath>C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\BepInEx\core\BepInEx.dll</HintPath>
  <Private>False</Private>
</Reference>
<Reference Include="Assembly-CSharp">
  <HintPath>C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed\Assembly-CSharp.dll</HintPath>
  <Private>False</Private>
</Reference>
<Reference Include="UnityEngine.CoreModule">
  <HintPath>C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\Lethal Company_Data\Managed\UnityEngine.CoreModule.dll</HintPath>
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

## Компиляция

После обновления путей:

### Способ 1: Visual Studio
1. Откройте `DevTools.csproj` в Visual Studio
2. Build → Rebuild Solution
3. DLL появится в `bin\Release\DevTools.dll`

### Способ 2: Command Line
```powershell
cd C:\Users\newpc\Desktop\mod\DevTools
msbuild DevTools.csproj /p:Configuration=Release
```

## Установка скомпилированного мода

1. Найдите `DevTools.dll` в `bin\Release\`
2. Скопируйте в:
   ```
   Lethal Company\BepInEx\plugins\DevTools.dll
   ```
3. Запустите игру

## Проверка работы

LogOutput.log находится в:
```
Lethal Company\BepInEx\LogOutput.log
```

Там должны быть строки:
```
[Info   : DevTools mod loaded!
[Info   : Harmony patches applied successfully!
[Info   : DevTools UI initialized!
```

## Если возникают ошибки

### "error CS0006: Metadata file not found"
- Проверьте, что пути в .csproj существуют
- Убедитесь, что вы установили BepInEx

### "mscorlib.dll not found"
- Установите .NET Framework 4.7.2+ Developer Pack
- В Visual Studio уже включен правильный Framework

### DLL конфликты
- Удалите старый `DevTools.dll` из `BepInEx\plugins\`
- Перезагрузитесь

## Next Steps

После успешной компиляции:
1. Запустите игру
2. Нажмите F7 для открытия меню
3. Тестируйте функциональность
