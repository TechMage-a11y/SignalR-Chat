# Отчет по лабораторной работе

## 1. Структура проекта

В работе реализован сервер и три клиента на базе ASP.NET Core SignalR с управлением пакетами через CPM и сборкой через Cake:

- SignalR-Chat.slnx - файл решения.
- Directory.Packages.props - централизованное управление версиями пакетов (CPM).
- build.cake - скрипт автоматической сборки проекта и web-клиента.
- src/Chat.Server - сервер ASP.NET Core (.NET 8) с хабом ChatHub (/chat).
- src/Chat.Client.Console - консольный клиент (.NET 8).
- src/Chat.Client.Avalonia - десктопный клиент на AvaloniaUI.
- src/Chat.Client.Web - веб-клиент на TypeScript и Vite.

## 2. Отличия от методических указаний

При выполнении работы в код и конфигурацию были внесены следующие изменения:

1. Формат файла решения (.slnx вместо .sln).
Visual Studio по умолчанию создает решение в новом формате .slnx. В скрипте build.cake в переменной solution указан файл SignalR-Chat.slnx, так как актуальный .NET SDK и Cake.Tool поддерживают его без переконвертации.

2. Настройка CORS на сервере (Chat.Server).
Веб-клиент запускается на порту 5173, а сервер - на порту 5000. Из-за политики безопасности браузера (Same-Origin Policy) запросы с другого порта блокируются. В Program.cs сервера добавлены AddCors и UseCors с разрешением источника http://localhost:5173 и AllowCredentials().

3. Запуск сборки веб-клиента через cmd.exe в build.cake.
В Windows пакетный менеджер Node.js представлен файлом npm.cmd, а в новых версиях Node.js прямой запуск .cmd-файлов без оболочки блокируется системой безопасности. В build.cake добавлена проверка IsRunningOnWindows(): на Windows сборка запускается через cmd.exe с аргументом /c npm run build и указанием WorkingDirectory = "src/Chat.Client.Web".

4. Правки в клиенте AvaloniaUI (Chat.Client.Avalonia).
В MainWindow.axaml ширина поля ввода заменена с Width="*" на фиксированную ширину, так как StackPanel не поддерживает пропорциональные размеры, а также добавлен текстовый блок StatusText для отображения статуса подключения. Из Program.cs убран вызов WithDeveloperTools(), чтобы проект соответствовал списку пакетов в Directory.Packages.props.

## 3. Проверка единой сборки (Cake)

Запуск команды dotnet cake в корне репозитория последовательно выполняет задачи Clean, Restore, Build и Web-Clients без ошибок.

![Сборка через Cake](screenshots/cake-build.png)

## 4. Определение транспорта SignalR (пункт 7.4)

Для проверки выбранного транспорта для веб-клиента выполнен анализ трафика через Chrome DevTools (вкладка Network -> Socket).

Результаты проверки:
- Используется транспорт WebSockets. В DevTools видно, что после первичного POST-запроса /chat/negotiate браузер открывает соединение ws://localhost:5000/chat со статусом 101 Switching Protocols, а во вкладке Messages передаются JSON-сообщения SignalR.

![Проверка WebSockets в DevTools](screenshots/devtools-websocket.png)
