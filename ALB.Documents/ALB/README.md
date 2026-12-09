# ALB

Виртуальные списки стран, регионов, улиц, клиентов, контактов, пользователей и ролей возвращают `ListData<T>`. `BaseDataGridVirtual` адаптирует данные к MudDataGrid в одном месте. Клиенты и контакты используют общий буфер AppModel с прежним жизненным циклом. [Контракт, причины и проверка](../ALB.AppModel/Virtual_Grids.md)

- [Admin и привязка учётных записей](Admin.md)
- [Улицы, клиенты и контакты](Address_Clients_and_Contacts.md). Маршруты, права, поддерживаемые операции ALBASE, протокол проверки и зависимости смежных модулей.
- [Projects](Projects.md). Реестр, карточки перенесённых проектов, создание и редактирование черновиков.

## Рендеринг маршрутов и вход

`Program.cs` подключает `InteractiveServer`. Режим выбирается в `App.razor` по `HttpContext.AcceptsInteractiveRouting()` и передаётся одновременно в `Routes` и `HeadOutlet`. Страницы Identity помечены `ExcludeFromInteractiveRouting` в `_Imports.razor`. Они обслуживаются через статический SSR, чтобы форма входа и cookie работали в обычном цикле HTTP-запроса. [Настройка приложения](../../ALB/Program.cs) · [Корневой компонент](../../ALB/Components/App.razor) · [Страницы Identity](../../ALB/Components/Account/Pages/_Imports.razor)

`MainLayout` и главная страница наследуют режим маршрута. Раньше обе объявляли `InteractiveAuto`, который требует регистрации WebAssembly. При переходе в Login Blazor пытался создать отдельную интерактивную границу в `MainLayout`. Передача `Body` из статической страницы через такую границу также требует сериализовать `RenderFragment`. Общий выбор режима оставляет раскладку и содержимое внутри одной границы. [Раскладка](../../ALB/Components/Layout/MainLayout.razor) · [Главная страница](../../ALB/Components/Pages/Home.razor) · [Режимы рендеринга Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/render-modes?view=aspnetcore-10.0)

8 декабря 2026 года проверена новая сборка `ALB` на отдельном локальном экземпляре с временной базой Identity. В браузере пройдены переходы с главной в Login и обратно. Обе страницы ответили HTTP 200. Главная выдала маркер Interactive Server. Пустая форма входа отправилась по HTTP и показала ошибки обязательных полей.

## Подключение к локальному PostgreSQL

Docker публикует PostgreSQL на `127.0.0.1:5432`. ALB использует этот адрес для основной базы, Identity и хранилища пользовательских настроек. При обращении к `localhost` на Windows новое соединение могло дважды ждать отказа на `::1`. Строки подключения считываются при запуске ALB. [Конфигурация](../../ALB/appsettings.json#L2) · [Трассировка и проверка контактов](Directory_Review_Notes.md#12-задержка-при-первом-открытии-контактов)

## Навигация через codebase-memory

Индекс `E-ALB` покрывает рабочие файлы C#, Razor и Markdown в корне `E:\ALB` с учётом исключений Git. В чатах проекта объявления C# ищутся через `search_graph`, разметка Razor и текст Markdown — через `search_code`. Текстовый поиск по `.razor` доступен и в файлах с неполным синтаксическим разбором. Для ограничения поиска по формату используйте маску имени, например `*.razor` в `file_pattern`. [Правила проекта](../../AGENTS.md)

Проверочные запросы находят `SearchClientsAsync` через `search_graph`, а `AcceptsInteractiveRouting` в `App.razor` и этот раздел через `search_code`. Для выгрузок VBA чаты ALB используют `ALBASE-VBA-text`. [Сервис клиентов](../../ALB.AppModel/Services/Clients/ClientDirectoryService.cs) · [Корневой компонент](../../ALB/Components/App.razor) · [Индекс VBA](../ALBASE_Inventory/README.md)
