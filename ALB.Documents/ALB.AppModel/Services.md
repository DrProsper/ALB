# Сервисы ALB.AppModel

Папки под `ALB.AppModel/Services` совпадают с последней частью пространства имён. `Config.AddAlbServices` регистрирует прикладные сервисы и фабрики контекстов. `CultureService` регистрируется в веб-приложении. Буфер виртуализации создаётся на один список с применённым фильтром. [Регистрация AppModel](../../ALB.AppModel/Config.cs) · [Регистрация ALB](../../ALB/Program.cs)

| Папка | Сервисы и вспомогательные типы |
|---|---|
| `Addresses` | `IAddressAppService`, `AddressAppService` |
| `Application` | `IMainService`, `MainService`, `IAppSettingsService`, `AppSettingsService` |
| `Clients` | `ClientDirectoryService`, `DirectorySpreadsheet`, `LegacyDocumentFile`. [Методы](Client_Directory_Service.md) |
| `Common` | `DirectoryScrollBuffer<TItem>`, `DirectorySearch`, `IUtilsService`, `UtilsService`. [Буфер](Virtual_Grids.md) |
| `Diagnostics` | `IErrorService`, `ErrorService`, `ILoggingService`, `LoggingService` |
| `Localization` | `ICultureService`, `CultureService` |
| `Projects` | `ProjectService`, общая область доступа к проектам |
| `Prices` | `PriceCatalog`, `PriceHistoryReader`, расчёт ручных цен |
| `Storage` | `ILocalStorage`, `LocalStorageService`, `LocalStorageResult<TValue>` |
| `Users` | `IAuthUser`, `AuthUser`, `IUserSettingsService`, `UserSettingsService` |

## Addresses

`AddressAppService` реализует `IAddressAppService`. Методы списков возвращают `ListData<T>` с запрошенными строками и общим числом совпадений. [Интерфейс](../../ALB.AppModel/Services/Addresses/IAddressAppService.cs)

| Метод | Действие |
|---|---|
| `GetCountryListAsync` | Читает страны на текущем языке с поиском, сортировкой и настройкой показа удалённых. Активная страна с кодом из `AddressCatalog:DefaultCountryCode` получает приоритет до отсечения диапазона. |
| `GetDefaultCountryAsync` | Читает активную страну по настроенному коду для начального выбора в адресном справочнике. |
| `GetRegionsListAsync` | Читает регионы на текущем языке. При переданном ID ограничивает список страной. |
| `GetStreetsAsync` | Читает улицы указанного города с поиском, сортировкой и настройкой показа удалённых. |
| `LoadStreetAsync` | Загружает черновик существующей улицы или готовит модель новой улицы выбранного города. |
| `GetStreetTypesAsync` | Возвращает действующие типы улиц с локализованными подписями. |
| `SaveStreetAsync` | Проверяет права, город, основной перевод, тип и дубли. Сохраняет улицу с переводами и возвращает её GUID. |
| `SetStreetDeletedAsync` | Удаляет или восстанавливает запись логически с проверкой права редактирования. |
| `FindAddressChoicesAsync` | Ищет варианты выбора адреса заданного типа с учётом уже выбранных объектов и индекса. |
| `GetAddressChoiceAsync` | Загружает один вариант по типу и GUID. |
| `BuildAddressTextsAsync` | Проверяет адрес и формирует локализованные строки адреса. |
| `ValidateAddressAsync` | Внутренний метод проверки принадлежности объектов одной адресной цепочке. Поддерживает город без региона. |

`CountryRows` задаёт общую проекцию для списка и начального выбора страны. `AddressChoices` строит проекции селектора, `Match` применяет точный ID или текстовый поиск, `JoinAddress` объединяет заполненные части адреса. `RequireStreetEditorAsync` проверяет право записи, `LockStreetCityAsync` сериализует изменения улиц города, `StreetTypes` и `FindStreetTypeAsync` читают или находят тип. `CheckStreetDuplicateAsync` исключает повтор в городе, `NormalizeNames` и `ApplyNames` подготавливают и обновляют переводы, `DisplayName` выбирает строку для показа. [Страны и регионы](../../ALB.AppModel/Services/Addresses/AddressAppService.cs) · [Улицы](../../ALB.AppModel/Services/Addresses/AddressAppService.Streets.cs) · [Подбор адреса](../../ALB.AppModel/Services/Addresses/AddressAppService.Picker.cs)

## Application

`MainService` реализует `IMainService` и возвращает зависимости, полученные из DI.

| Метод | Возвращаемая зависимость |
|---|---|
| `AddressService()` | Сервис адресных данных из DataModel. |
| `AddressAppService()` | Прикладной сервис списков и выбора адреса. |
| `AuthUser()` | Сервис текущего прикладного пользователя. |
| `AlbDbContextFactory()` | Фабрика контекста рабочей БД ALB. |
| `LocalStorage()` | Хранилище значений пользователя. |
| `UsersService()` | Сервис пользователей из DataModel. |
| `SettingsService()` | Прикладной сервис настроек пользователя. |

`AppSettingsService` реализует внутренний `IAppSettingsService`. `Get(type, name)` читает значение из `AppSettings` и возвращает пустую строку при отсутствии записи. `Set(type, name, value)` обновляет существующую запись и возвращает `false` при её отсутствии. Регистрация этого сервиса в текущем `Config` закомментирована. [MainService](../../ALB.AppModel/Services/Application/MainService.cs) · [AppSettingsService](../../ALB.AppModel/Services/Application/AppSettingsService.cs) · [Регистрация](../../ALB.AppModel/Config.cs)

## Common

`DirectorySearch.ContainsPattern(value)` обрезает пробелы, экранирует специальные символы шаблона и формирует условие поиска подстроки для `ILIKE`. Внутренний `Wrap` выполняет экранирование и обрамление. `Digits(value)` оставляет только цифры ASCII. Методы используют адреса и справочник клиентов. [DirectorySearch](../../ALB.AppModel/Services/Common/DirectorySearch.cs)

`UtilsService` реализует `IUtilsService`. Метод `UnderConstruction()` оставлен как заглушка с пустой реализацией. Сервис отсутствует в текущей регистрации DI. [UtilsService](../../ALB.AppModel/Services/Common/UtilsService.cs)

## Diagnostics

| Сервис и метод | Действие |
|---|---|
| `IErrorService.Show(string)` | Передаёт строку как разметку в общий обработчик показа. |
| `IErrorService.Show(MarkupString)` | Публикует сообщение с указанным или локализованным заголовком и опциями. |
| `IErrorService.Show(AppError)` | Показывает сообщение прикладной ошибки. |
| `IErrorService.Show(AppErrorNumber)` | Формирует прикладную ошибку по номеру и показывает сообщение. |
| `ErrorService.RaiseMessage` | Применяет настройки и публикует событие `MessageReceived`. |
| `ILoggingService.AddAsync(LogRecord)` | Заполняет реквизиты записи, ограничивает длину описания и открывает собственный контекст. |
| `ILoggingService.AddAsync(TableId, LogOperationType, Guid, string?)` | Собирает `LogRecord` и передаёт первой перегрузке. |
| `ILoggingService.AddAsync(AlbDbContext, LogRecord)` | Подготавливает запись для операции с переданным контекстом. |
| `LoggingService.AddUseridAndDate` | Заполняет отсутствующего автора и дату операции с точностью до секунды. |

`ErrorService` зарегистрирован как singleton. У `LoggingService` запись в БД закомментирована, а `ILoggingService` отсутствует в активной регистрации. Аудит клиентов выполняется в `ClientDirectoryService` через собственный `AddAudit`. [ErrorService](../../ALB.AppModel/Services/Diagnostics/ErrorService.cs) · [LoggingService](../../ALB.AppModel/Services/Diagnostics/LoggingService.cs)

## Localization

`CultureService` реализует `ICultureService`. Свойство `Culture` начинается с `AppOptions.DefaultCulture`. `SetCulture(HttpContext)` при пустом значении пробует получить культуру прикладного профиля по Identity ID; при наличии культуры записывает её в cookie и устанавливает текущие формат и язык интерфейса. [CultureService](../../ALB.AppModel/Services/Localization/CultureService.cs)

## Prices

`ReadSuppliersAsync` возвращает список поставщиков, валюты и выбранную карточку с переводами. `SaveSupplierAsync` проверяет `PriceList.Suppliers`, активный профиль, краткое имя, допустимые размеры и версию поставщика. Карточка, переводы и запись журнала сохраняются одной транзакцией. Версия поставщика меняется и при правке одного перевода. При смене валюты обновляется и исходный ключ, используемый при сверке каталога. [Сервис поставщиков](../../ALB.AppModel/Services/Prices/PriceCatalog.Suppliers.cs) · [Сценарии и проверка](../ALB/Price_List.md#группы-и-справочник-поставщиков)

`PriceCatalog` читает группы, выдаёт товары страницами, открывает карточки по числовому ключу и сопоставляет каталожный номер и артикул. Для ручной записи сервис проверяет активного сотрудника, права на поля и версию строки. Группа, цены, состав, задания брокеру и журнал сохраняются в рамках соответствующей транзакции. `PriceHistoryReader` открывает SQLite только для чтения. Параметры запросов включают поставщика и код товара. В браузере проверены успешная запись и конфликт двух форм. [Пользовательские сценарии и проверка](../ALB/Price_List.md)

## Projects

`ProjectService` зарегистрирован как scoped. На запрос он создаёт собственный `AlbDbContext`. `ProjectAccess` задаёт права просмотра и истории, а `ProjectAccessScope` согласует отбор по владельцу между реестром, карточками, клиентской историей и записью. [Сервис](../../ALB.AppModel/Services/Projects/ProjectService.cs) · [Область доступа](../../ALB.AppModel/Services/Projects/ProjectAccessScope.cs) · [Маршруты и проверка](../ALB/Projects.md)

| Метод | Действие |
| --- | --- |
| `GetPermissionsAsync` | Возвращает признаки просмотра, добавления и просмотра чужих проектов для показа команд и выбора владельца. Серверные операции проверяют полномочия и активный профиль повторно. |
| `SearchAsync`, `SearchFilteredAsync` | Первый метод выполняет быстрый поиск, второй принимает режим и фильтры. Оба используют область просмотра по владельцу, считают совпадения в PostgreSQL и читают страницу после устойчивой сортировки по дате и ключам. Текст сравнивается через `ILIKE` с экранированием `DirectorySearch`. |
| `GetSearchOptionsAsync` | Возвращает владельцев при праве просмотра чужих проектов и уникальные пути оборудования из проектов, видимых сотруднику. Названия и уровни сохранены вместе с конфигурацией предложения. |
| `GetHistoryAsync` | Читает проекты из той же таблицы. Импортированные проекты ищутся по семейству организации, черновики по выбранной организации. При наличии контакта оба набора фильтруются по нему. Требуются просмотр и право истории. |
| `GetSelectionAsync` | Проверяет действующую организацию и принадлежность действующего контакта, возвращает отображаемые названия на языке интерфейса с резервным выбором перевода. |
| `CreateDraftAsync` | Переиспользует `ClientDirectoryService.StartProjectAsync`. Проверка привязок, запись черновика, аудит и уведомление подписчиков выполняются в одной транзакции. |
| `GetDraftAsync`, `GetLegacyAsync` | Возвращают только поля карточки. Недоступная по владельцу или отсутствующая запись не раскрывается. |
| `UpdateDraftAsync` | Принимает название, примечание и исходный `xmin`. Разрешает запись владельцу с правом, `Guru` и `Root`. Аудит сохраняется вместе с изменением. |

При поиске организации и города отдельные условия проверяют все переводы названия организации и города её фактического адреса. Условия по конфигурациям применяются через `Any` по JSON-массиву. Один проект возвращается одной строкой, даже когда совпали несколько предложений. [Поисковые запросы](../../ALB.AppModel/Services/Projects/ProjectService.Search.cs) · [Правила режимов](../ALB/Projects.md#поиск-и-фильтры)

## Storage

`LocalStorageService` реализует `ILocalStorage`. Значения сериализуются в JSON. Ключ кэша состоит из прикладного GUID пользователя и имени настройки. Сеанс без профиля хранит свои значения в памяти. [LocalStorageService](../../ALB.AppModel/Services/Storage/LocalStorage.cs)

| Метод | Действие |
|---|---|
| `GetAsync<TValue>()` | Читает значение по имени типа. |
| `GetAsync<TValue>(key, useCache)` | Читает значение по ключу, возвращает `LocalStorageResult<TValue>` с признаком найденного значения `Success` и данными `Value`. |
| `SetAsync<TValue>(value)` | Сохраняет значение под ключом, равным имени типа. |
| `SetAsync<TValue>(key, value)` | Записывает значение по ключу и обновляет кэш. |
| `DeleteAsync(key)` | Удаляет значение из хранилища текущего пользователя и из его кэша. |

## Users

| Сервис и метод | Действие |
|---|---|
| `IAuthUser.GetUserAsync` | Получает прикладной профиль по Identity ID, при необходимости пробует восстановить историческую связь. |
| `IAuthUser.SetCultureAsync` | Записывает культуру в прикладной профиль, если профиль найден. |
| `IUserSettingsService.InitializeAsync` | Загружает текущие настройки в свойство `Settings`. |
| `IUserSettingsService.LoadUserSettings` | Читает настройки через `ILocalStorage`. |
| `IUserSettingsService.SaveUserSettings` | Сохраняет переданные настройки через `ILocalStorage`. |
| `IUserSettingsService.UpdateShowDeletedRecords` | Меняет признак показа удалённых, сохраняет его и публикует `OnChange`. |
| `UserSettingsService.NotifyStateChanged` | Уведомляет подписчиков `OnChange`. |

[AuthUser](../../ALB.AppModel/Services/Users/AuthUser.cs) · [UserSettingsService](../../ALB.AppModel/Services/Users/UserSettingsService.cs)
