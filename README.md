# Tic-Tac-Toe (Крестики-нолики)

WPF-приложение игры «Крестики-нолики» с поддержкой сетевой игры.

## 📋 Описание

Приложение реализует классическую игру «Крестики-нолики» с современным интерфейсом на базе WPF. Использует архитектуру MVVM и внедрение зависимостей через Microsoft.Extensions.DependencyInjection.

## 🔧 Технологии

- **.NET 10.0** (Windows)
- **WPF** (Windows Presentation Foundation)
- **CommunityToolkit.Mvvm** — библиотека для реализации паттерна MVVM
- **MahApps.Metro** — современный UI-фреймворк для WPF
- **MaterialDesignThemes** — Material Design компоненты для WPF
- **Microsoft.Extensions.DependencyInjection** — внедрение зависимостей
- **Microsoft.Extensions.Hosting** — хостинг приложений

## 🏗️ Структура проекта

```
WpfApp1/
├── DTOs/               # Объекты передачи данных
│   └── GameDTO.cs
├── Exceptions/         # Пользовательские исключения
├── Helpers/            # Вспомогательные классы
├── Models/             # Модели данных
│   └── Game.cs
├── Services/           # Сервисы приложения
│   ├── Navigation/     # Сервисы навигации между экранами
│   ├── Notification/   # Сервисы уведомлений
│   ├── GameService.cs  # Логика игры
│   └── NetworkService.cs # Сетевое взаимодействие
├── Stores/             # Хранилища состояния приложения
│   ├── NavigationStore.cs
│   └── GameResultStore.cs
├── ViewModels/         # ViewModel для MVVM
│   ├── MainViewModel.cs
│   ├── MenuViewModel.cs
│   ├── GameViewModel.cs
│   ├── ResultViewModel.cs
│   ├── LoadViewModel.cs
│   └── ViewModelBase.cs
├── Views/              # XAML представления
│   ├── MainWindow.xaml
│   ├── MenuControl.xaml
│   ├── GameControl.xaml
│   ├── ResultControl.xaml
│   └── LoadControl.xaml
├── App.xaml            # Точка входа приложения
└── WpfApp1.csproj      # Файл проекта
```

## 🚀 Требования

- ОС: Windows 7 или выше
- .NET 10.0 SDK или выше
- Visual Studio 2022 (рекомендуется)

## 📦 Установка и запуск

### 1. Клонирование репозитория

```bash
git clone <repository-url>
cd tic-tac-toe
```

### 2. Сборка проекта

```bash
dotnet restore
dotnet build
```

### 3. Запуск приложения

```bash
dotnet run --project WpfApp1/WpfApp1.csproj
```

Или откройте решение `tic-tac-toe.sln` в Visual Studio и нажмите F5.

## 🎮 Как играть

1. При запуске отображается главное меню
2. Выберите режим игры (одиночный или сетевой)
3. Играйте, ставя крестики и нолики на поле 3×3
4. Побеждает тот, кто первым соберёт линию из 3-х одинаковых знаков

## 🏛️ Архитектура

Приложение построено по принципу **MVVM (Model-View-ViewModel)**:

- **Model** — бизнес-логика и данные (класс `Game`)
- **View** — пользовательский интерфейс (XAML файлы)
- **ViewModel** — связующее звено между Model и View

### Внедрение зависимостей

Все сервисы регистрируются в `App.xaml.cs`:

```csharp
services.AddSingleton<Game>();
services.AddSingleton<NetworkService>();
services.AddSingleton<GameService>();
services.AddSingleton<INavigationService<MenuViewModel>>(...);
```

### Навигация

Навигация между экранами реализована через `NavigationService` и `NavigationStore`, что позволяет переключаться между:
- Меню (`MenuViewModel`)
- Игрой (`GameViewModel`)
- Экраном результатов (`ResultViewModel`)
- Экраном загрузки (`LoadViewModel`)

## 🤝 Вклад в проект

1. Fork репозитория
2. Создайте ветку для вашей фичи (`git checkout -b feature/AmazingFeature`)
3. Commit изменений (`git commit -m 'Add some AmazingFeature'`)
4. Push в ветку (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📄 Лицензия

Этот проект распространяется без лицензии.

## 👥 Авторы

Разработано как учебный проект по созданию WPF-приложений.
