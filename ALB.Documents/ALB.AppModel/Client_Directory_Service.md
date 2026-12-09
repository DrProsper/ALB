# Методы справочника клиентов и контактов

`ClientDirectoryService` зарегистрирован в DI с временем жизни scope. Части класса сгруппированы в `Services/Clients`. Диалоги, списки и фоновый обработчик работают через тот же сервис. Методы записи проверяют права и прикладной профиль в соответствии с операцией. [Регистрация](../../ALB.AppModel/Config.cs) · [Фоновый обработчик](../../ALB/Services/DirectoryReviewWorker.cs)

## Поиск и справочные значения

| Метод | Действие |
|---|---|
| `GetPrincipalAsync` | Возвращает текущий `ClaimsPrincipal` из состояния аутентификации. |
| `SearchClientsAsync` | Применяет фильтр, упорядочивает по названию и GUID, читает запрошенный диапазон. При переданном `knownTotal` использует готовое число совпадений. |
| `SearchContactsAsync` | Применяет фильтр, читает диапазон и перевод строки. Порядок по умолчанию задаёт русское ФИО и GUID. Поддерживает `knownTotal` и логирует этапы медленного запроса. |
| `GetOrganizationChoiceAsync` | Возвращает подпись организации по GUID на запрошенном языке. |
| `GetMatchingContactIdsAsync` | Возвращает GUID всех контактов, подходящих под фильтр, для массовой отметки. |
| `GetLookupsAsync` | Возвращает GUID и локализованные подписи записей заданного классификатора. |
| `FindOrganizationsAsync` | Ищет варианты выбора организации, исключая переданный GUID. |
| `GetDepartmentsAsync` | Возвращает названия подразделений контактов указанной организации. |
| `GetSalutationsAsync` | Ищет обращения контактов по языку и тексту. |

`RequireActorAsync` проверяет право и получает GUID прикладного пользователя. `ClientQuery` и `ContactQuery` строят фильтры, `ClientRows` и `ContactRows` формируют отображаемые строки. [Запросы](../../ALB.AppModel/Services/Clients/ClientDirectoryService.cs)

## Карточки, архив и связи

| Метод | Действие |
|---|---|
| `LoadClientAsync` | Загружает данные редактора клиента с переводами и подписью головной организации или готовит пустую карточку. |
| `LoadContactAsync` | Загружает данные редактора контакта с переводами и связями или готовит карточку нового контакта. |
| `SaveClientAsync` | Проверяет карточку, переводы, классификаторы и адрес. Сохраняет изменения, аудит и связанные операции в транзакции. |
| `SaveContactAsync` | Сохраняет карточку и переводы вместе с переданными изменениями связей, аудитом и уведомлениями. |
| `SetClientDeletedAsync` | Удаляет или восстанавливает клиента логически. |
| `SetContactDeletedAsync` | Удаляет или восстанавливает контакт логически. |
| `SetParentAsync` | Устанавливает головную организацию после проверки цепочки связей. |

`ApplyContactLinksAsync` применяет изменения оборудования и участия в событиях с проверкой исходного состояния. `ValidateParentAsync` проверяет цепочку головных организаций, `CheckLookupAsync` проверяет вид классификатора, `ApplyAddress` переносит адрес в карточку. `Clean` нормализует строку, `Changed` сравнивает нормализованные строки, `LockDirectoryAsync` сериализует изменения справочника, `Touch` обновляет служебные поля, `AddAudit` добавляет запись аудита. `CardLanguages` определяет языки карточек. [Карточки](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Editing.cs) · [Связи контакта](../../ALB.AppModel/Services/Clients/ClientDirectoryService.ContactLinks.cs)

## Документы

| Метод | Действие |
|---|---|
| `GetDocumentsAsync` | Читает список документов организации. |
| `GetDocumentAsync` | Возвращает вложение по GUID. Для старого вложения извлекает файл из контейнера, а с `original: true` отдаёт исходник. |
| `SaveDocumentAsync` | Сохраняет реквизиты и, при наличии, новое вложение с проверкой лимита. |
| `RemoveDocumentAsync` | Помечает документ удалённым. |
| `GetDocumentStatusAsync` | Определяет наличие документов, незаполненных дат и последнюю дату для проверки карточки. |

`DocumentUploadLimit` читает `ClientDirectory:MaxDocumentBytes`. `LegacyDocumentFile.Unwrap` извлекает распознанный PDF или BMP из старого Access OLE и возвращает исходное вложение для остальных форматов. `ReadPdf` собирает поток из секторов OLE. [Документы](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Workspace.cs) · [Контейнер Access](../../ALB.AppModel/Services/Clients/LegacyDocumentFile.cs)

## События, участники и оборудование

| Метод | Действие |
|---|---|
| `GetEventsAsync` | Читает события с необязательным отбором по группе и ответственному. |
| `GetStaffAsync` | Читает варианты выбора сотрудников. |
| `SaveEventAsync` | Создаёт или обновляет событие. |
| `RemoveEventAsync` | Помечает событие удалённым. |
| `GetContactEventsAsync` | Читает участия контакта в событиях. |
| `AddEventContactsAsync` | Добавляет указанные контакты в событие. |
| `RemoveEventContactsAsync` | Убирает указанные контакты из состава участников. |
| `SetEventContactStateAsync` | Меняет переданные признаки выполнения и печати участника. |
| `SetParticipantLanguageAsync` | Меняет язык печати для участника события. |
| `GetParticipantsAsync` | Возвращает строки участников с данными, нужными для списка и печати. |
| `MarkLabelsPrintedAsync` | Отмечает печать этикеток выбранных участников. |
| `GetContactEquipmentAsync` | Читает оборудование, связанное с контактом. |
| `GetCompetitorCellsAsync` | Читает ячейки матрицы конкурентов организации. |
| `SaveCompetitorCellsAsync` | Применяет изменения матрицы с проверкой исходных значений на параллельную правку. |

[События и оборудование](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Workspace.cs)

## Подписки и санкционные проверки

| Метод | Действие |
|---|---|
| `GetSubscriptionsAsync` | Читает подписки по клиенту. |
| `SaveSubscriptionAsync` | Создаёт или обновляет подписку на операцию для выбранного получателя. |
| `RemoveSubscriptionAsync` | Удаляет подписку. |
| `GetNotificationsAsync` | Возвращает уведомления текущего пользователя с локализованными подписями. |
| `CloseNotificationAsync` | Закрывает уведомление текущего пользователя. |
| `GetReviewsAsync` | Читает открытые санкционные проверки и число незакрытых назначений. |
| `RequestReviewAsync` | Ставит действующую организацию в очередь проверки. |
| `ReviewSelectionAsync` | При выборе в вызывающий модуль ставит в очередь действующую организацию без отметки о проверке. |
| `CompleteReviewAsync` | Сохраняет результат, изменяет отметку клиента и закрывает назначения. Для отметки о проверке требуется документ. |
| `ReconcileOpenReviewsAsync` | Сверяет назначения по открытым проверкам с текущими получателями. Вызывается фоновым обработчиком. |

`NotifySubscribersAsync` создаёт или обновляет открытые уведомления. `EnsureReviewAsync` создаёт проверку при отсутствии открытой. `GetReviewRecipientsAsync` ищет получателей, `ReconcileReviewAsync` обновляет назначения по одной проверке. [Подписки и проверки](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Workspace.cs)

## Выгрузка и смежные операции

| Метод | Действие |
|---|---|
| `ExportClientsAsync` | Формирует XLSX организаций по применённому фильтру. |
| `ExportContactsAsync` | Формирует XLSX контактов, в том числе в режиме рассылки. |
| `ExportParticipantsAsync` | Формирует XLSX выбранных участников события с поддержкой формата Shark. |
| `MarkSharkExportedAsync` | Сохраняет отметку о выгрузке участников в Shark. |
| `GetReferencesAsync` | Ищет ссылки указанного вида по организации или контакту. Для проектов требует просмотр и историю, учитывает семейство клиента и область видимости по владельцу. |
| `GetProjectDraftsAsync` | Читает неудалённые черновики по выбранному клиенту и, при наличии, контакту с теми же правами и областью по владельцу. |
| `StartProjectAsync` | Сохраняет черновик, аудит и уведомления подписчиков вместе. Под блокировкой повторно проверяет действующую организацию и принадлежность контакта. Используется из `ProjectService.CreateDraftAsync`, возвращает GUID. |
| `GetMatrixCaptionsAsync` | Читает подписи матрицы конкурентов. |
| `SaveMatrixCaptionsAsync` | Сохраняет подписи матрицы. |

`DirectorySpreadsheet.Create` собирает книгу XLSX из заголовков и строк. `WritePart` пишет XML-часть книги в ZIP, `WriteRow` формирует XML ячеек строки. [Выгрузки](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Export.cs) · [Запись XLSX](../../ALB.AppModel/Services/Clients/DirectorySpreadsheet.cs) · [Смежные операции](../../ALB.AppModel/Services/Clients/ClientDirectoryService.Related.cs)
