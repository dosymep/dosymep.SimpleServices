# dosymep.SimpleServices

[![JetBrains Rider](https://img.shields.io/badge/JetBrains-Rider-blue.svg)](https://www.jetbrains.com/rider)
[![License MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE.md)
[![DevExpress](https://img.shields.io/badge/DevExpress-WPF-blue.svg)](https://www.devexpress.com/products/net/controls/wpf)

Данный пакет содержит базовые интерфейсы сервисов и реализации для WPF (WpfUI, DevExpress Xpf).

## Сборка проекта

Для сборки используется **ModularPipelines**. Каждый режим запускается через соответствующий модуль. Зависимые модули выполняются автоматически.

### Полная сборка (CI)

Компилирует библиотеки, генерирует документацию и упаковывает библиотеки в ZIP-архив.

Используется в GitHub Actions.

```bash
dotnet run --project build -- --module BuildDocsModule --module PackageModule
```

После компиляции библиотек генерация документации и упаковка выполняются параллельно.

### Сборка документации

Компилирует библиотеки и генерирует документацию с помощью DocFX.

```bash
dotnet run --project build -- --module BuildDocsModule
```

- **GitHub Actions** — документация генерируется в `docs/_site` без запуска сервера.
- **Локально** — запускается сервер DocFX и автоматически открывается браузер.

При локальном запуске сервер продолжает работать до остановки процесса. Для завершения нажмите `Ctrl+C` в терминале.

### Упаковка библиотек

Компилирует библиотеки и создаёт ZIP-архив.

```bash
dotnet run --project build -- --module PackageModule
```

Архив сохраняется в `artifacts`:

```text
artifacts/
└── dosymep.SimpleServices.zip
```

### Локальная публикация

Компилирует библиотеки и копирует их в локальную платформу BIM4Everyone для разработки и тестирования.

```bash
dotnet run --project build -- --module DeployModule
```

Результаты публикации размещаются в:

```text
%APPDATA%\pyRevit\Extensions\BIM4Everyone.lib\dosymep_libs\libs\
```

### Компиляция библиотек

Компилирует библиотеки без генерации документации, упаковки и публикации.

```bash
dotnet run --project build -- --module BuildModule
```

Результаты сохраняются в:

```text
bin/
```

## Структура проекта

| Каталог | Назначение |
|---|---|
| `src/` | Исходный код библиотек |
| `docs/` | Исходные файлы документации |
| `docs/_site/` | Сгенерированный сайт документации |
| `tests/` | Тестовые проекты |
| `build/` | Конфигурация и модули сборки |
| `bin/` | Скомпилированные библиотеки |
| `artifacts/` | ZIP-архив библиотек |
| `TestResults/` | Результаты тестирования |

По умолчанию используется конфигурация сборки `Debug`. Параметры сборки определяются в `BuildOptions`.

