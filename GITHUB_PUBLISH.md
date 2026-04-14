# Инструкция по публикации мода на GitHub

## ✅ Что уже готово:

- ✅ Git репозиторий инициализирован
- ✅ Первый коммит создан
- ✅ README.md обновлен с эмодзи и бейджами
- ✅ LICENSE добавлен (MIT)
- ✅ Ветка переименована в `main`

## 🚀 Следующие шаги:

### 1. Создать репозиторий на GitHub

1. Перейдите на [github.com](https://github.com)
2. Нажмите **"New repository"** (зеленая кнопка)
3. Введите:
   - **Repository name**: `DevTools` (или любое другое имя)
   - **Description**: `DevTools mod for Lethal Company with infinite stamina, god mode, and item spawning`
   - **Visibility**: Public (или Private если хотите)
4. **НЕ** ставьте галочку "Add a README file" (у нас уже есть)
5. Нажмите **"Create repository"**

### 2. Получить URL вашего репозитория

После создания репозитория скопируйте URL. Он будет выглядеть так:
```
https://github.com/YOUR_USERNAME/DevTools.git
```

### 3. Обновить remote URL

Замените `YOUR_USERNAME` в команде ниже на ваше реальное имя пользователя GitHub:

```bash
git remote set-url origin https://github.com/YOUR_USERNAME/DevTools.git
```

### 4. Загрузить код на GitHub

```bash
git push -u origin main
```

### 5. Проверить результат

Перейдите на страницу вашего репозитория на GitHub - весь код должен быть там!

## 🎨 Настройка репозитория на GitHub

### Добавить темы и описание:

1. Перейдите в **Settings** → **General**
2. В разделе **"About"**:
   - **Description**: `🛠️ DevTools mod for Lethal Company - Infinite stamina, God mode, Item spawning`
   - **Website**: (можно оставить пустым)
   - **Topics**: `lethal-company`, `mod`, `bepinex`, `unity`, `csharp`, `gaming`

### Добавить бейдж в README:

В README.md замените `yourusername` на ваше реальное имя пользователя GitHub:

```markdown
[![GitHub license](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/YOUR_USERNAME/DevTools/blob/master/LICENSE)
[![GitHub issues](https://img.shields.io/github/issues/YOUR_USERNAME/DevTools.svg)](https://github.com/YOUR_USERNAME/DevTools/issues)
[![GitHub stars](https://img.shields.io/github/stars/YOUR_USERNAME/DevTools.svg)](https://github.com/YOUR_USERNAME/DevTools/stargazers)
```

## 📦 Создание релиза

Когда будете готовы поделиться модом:

1. Перейдите во вкладку **"Releases"**
2. Нажмите **"Create a new release"**
3. Введите:
   - **Tag version**: `v1.0.0`
   - **Release title**: `DevTools v1.0.0`
   - **Description**: Опишите что нового в этой версии
4. **Attach binaries**: Загрузите скомпилированный `DevTools.dll`
5. Нажмите **"Publish release"**

## 🔄 Обновления мода

Когда добавите новые функции:

```bash
git add .
git commit -m "Add new feature: flying mode"
git push
```

Затем создайте новый релиз на GitHub.

## 💡 Советы:

- **Документация**: Держите README актуальным
- **Issues**: Используйте для багрепортов и фичреквестов
- **Releases**: Загружайте только скомпилированные DLL файлы
- **Лицензия**: MIT позволяет другим использовать ваш код

## 🆘 Если что-то пошло не так:

1. Проверьте статус git: `git status`
2. Проверьте remote: `git remote -v`
3. Если нужно перезаписать: `git push -f origin main` (осторожно!)

---

**Удачи с публикацией мода! 🚀**