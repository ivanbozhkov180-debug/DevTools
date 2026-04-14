# Быстрый старт для компиляции мода

## ✅ Подготовка (первый раз)

- [ ] Установить Visual Studio Community (или использовать уже установленный)
- [ ] Установить .NET Framework 4.7.2+ Developer Pack
- [ ] Скачать и распаковать BepInEx в папку Lethal Company
- [ ] Запустить игру один раз (чтобы BepInEx создал разовую конфигурацию)
- [ ] Скачать и распаковать HarmonyLib в `BepInEx\plugins\`

## 📝 Обновить пути в DevTools.csproj

1. Откройте файл `DevTools\DevTools.csproj`
2. Замените пути к DLL файлам (см. SETUP.md)

## 🔨 Компилировать

### Способ 1: Visual Studio (Рекомендуется)
```
1. File → Open → DevTools.csproj
2. Build → Rebuild Solution
3. DLL появится в bin/Release/
```

### Способ 2: Command Line (PowerShell)
```powershell
cd "C:\Users\newpc\Desktop\mod\DevTools"
msbuild DevTools.csproj /p:Configuration=Release
```

## 📦 Установить мод

```
Скопируйте: C:\Users\newpc\Desktop\mod\DevTools\bin\Release\DevTools.dll
В папку:     C:\Program Files (x86)\Steam\steamapps\common\Lethal Company\BepInEx\plugins\
```

## ▶️ Запустить и протестировать

1. Запустите Lethal Company через Steam
2. Нажмите **Home** в игре
3. Проверьте меню Dev Tools

## 📋 Что дальше?

- Изучить документацию в README.md
- Добавить новые функции в DevToolsFeatures.cs
- Обновить UI в DevToolsUI.cs
- Использовать Harmony для создания новых патчей

## 🆘 Помощь

- Ошибки компиляции? → Проверьте пути в .csproj (см. SETUP.md)
- Мод не загружается? → Проверьте BepInEx\LogOutput.log
- Нужна помощь с кодом? → Спросите!
