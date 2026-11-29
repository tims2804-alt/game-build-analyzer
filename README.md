# Game Build Analyzer

Консольное приложение для анализа игровой сборки персонажа. Практическая работа №1.

## Проекты

- `BuildAnalyzer.App` — ввод характеристик и вывод результатов.
- `BuildAnalyzer.Core` — модель персонажа, расчёт атаки, критического и среднего урона, рейтинг.

## Запуск

Откройте `BuildAnalyzer.sln` в Visual Studio и запустите `BuildAnalyzer.App` либо выполните:

```powershell
dotnet run --project BuildAnalyzer.App
```

После сборки файл библиотеки находится в `BuildAnalyzer.Core/bin/Debug/net10.0/BuildAnalyzer.Core.dll` (для Release — в `bin/Release/net10.0`). Требуется .NET 10 SDK.
