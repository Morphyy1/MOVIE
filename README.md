# MOVIE — ваша коллекция кино

Android-приложение на **.NET 9 MAUI** для ведения личной коллекции фильмов: списки «Хочу посмотреть» и «Просмотрено», поиск, деталка с рейтингом и переходом к просмотру.

![Platform](https://img.shields.io/badge/platform-Android-green)
![.NET](https://img.shields.io/badge/.NET-9.0-blue)
![MAUI](https://img.shields.io/badge/UI-.NET%20MAUI-purple)

---

## Паспорт проекта

| Параметр | Значение |
|---|---|
| **Название** | MOVIE — ваша коллекция кино |
| **Тип** | Учебный / pet-проект, MVP |
| **Платформа** | Android (min API 21, target API 35) |
| **Стек** | .NET 9, MAUI, C#, XAML, MVVM, Shell |
| **IDE** | JetBrains Rider |
| **Данные** | Mock in-memory (3 фильма + демо-пользователь) |
| **Статус** | MVP: 7 экранов, навигация, авторизация, списки, поиск, профиль |

---

## Проблема и аудитория

**Проблема:** зрители теряют фильмы, которые хотят посмотреть, и не имеют единого места для учёта «хочу / посмотрено».

**Аудитория:** люди 16–35 лет, которые регулярно смотрят кино и пользуются стримингами.

**Решение:** простое приложение с личным списком, поиском, статусами и быстрым переходом к просмотру.

---

## Функции

- **Авторизация и регистрация** — демо-пользователь, валидация, сессия в `Preferences`
- **Главная** — приветствие, поиск, жанровые чипы, «В тренде»
- **Деталка фильма** — постер, метаданные, жанры, рейтинг звёздами, описание
- **Смотреть / Трейлер** — открытие ссылки в браузере (`Launcher.OpenAsync`)
- **Статусы** — «Хочу посмотреть», «Просмотрено», «Убрать»
- **Мой список** — сегмент «Хочу / Просмотрено», сетка 2×2
- **Поиск** — живые результаты, секции «Для вас», «Пересматриваем любимое», «Сериалы на основе интересов»
- **Профиль** — имя, логин, счётчики, достижение, настройки, выход
- **Навигация** — нижний таб-бар: Главная, Поиск, Мой список, Профиль

---

## Экраны и навигация

```
AppShell
├── //login                 → LoginPage
├── //register              → RegisterPage
└── //main                  → TabBar
    ├── home                → HomePage
    ├── search              → SearchPage
    ├── mylist              → MyListPage
    └── profile             → ProfilePage

Деталка (push поверх табов):
    moviedetails?id={id}    → MovieDetailsPage
```

- Старт — всегда с `LoginPage` (если нет сессии).
- После входа — `//main/home`.
- Выход — `//login`.

---

## Архитектура

```
MOVIE/
├── Models/          Movie, User, UserMovie, WatchStatus
├── Data/            MockData, InMemoryUserRepository, InMemoryMovieRepository
├── Services/        AuthService, SessionService, MovieService
├── ViewModels/      Login, Register, Home, MovieDetails, MyList, Search, Profile
├── Views/           MovieCardView, FilterChipView, SegmentedToggleView, StarRatingView, FormEntryView, SettingRowView, SearchBarView
├── Pages/           7 ContentPage
├── Converters/      BoolToBgConverter
└── Resources/       Styles (Colors, Dimensions, Styles), Images, Fonts
```

- **DI** — `MauiProgram.cs` (`AddSingleton` / `AddTransient`)
- **MVVM** — `BaseViewModel` + `INotifyPropertyChanged`
- **Навигация** — Shell + `Routing.RegisterRoute`
- **Стили** — тёмная тема, `ResourceDictionary` (цвета, размеры, стили)

---

## Технологии и данные

| Слой | Технология |
|---|---|
| Платформа | .NET 9 MAUI, Android |
| Язык | C# 13, XAML |
| Паттерн | MVVM |
| Навигация | Shell + TabBar |
| Данные | Mock in-memory |
| Сессия | `Preferences` |
| Ссылки | `Launcher.OpenAsync` |
| Стили | ResourceDictionary, тёмная тема |

**Демо-доступ:** логин `demo`, пароль `demo123`.

**Сид-данные:** «Дюна: Часть вторая», «Анатомия падения», «Прошлые жизни».

---

