# ALBASE — журнал операций (Log book)

Этап 5 плана. Журнал содержит события, которые прикладной код явно передаёт в `UserLog`. В выгруженных модулях Access найдено **157 незакомментированных вызовов в 67 модулях**, с 40 различными значениями `table_id`. В локальной PostgreSQL — **1 050 923 записи**. Событие может относиться к объекту, который форма создаёт или меняет попутно. Поэтому для интерпретации строки важны одновременно код операции, тип объекта, ID и место вызова. [Процедура записи](VBA/0046.bas#L36) · [Каталог форм](Database_Inventory.md#L182) · [Таблица PostgreSQL](../albase_schema.backup#L10086)

## 1. Как появляется запись

`UserLog(operation, table_id, row_id, description)` выполняет один INSERT в связанную `public.operation_log` через `iCn.cn` — соединение текущего проекта Access. Пользователь и время определяются внутри процедуры, остальные значения передаёт вызывающий код. Снимки бизнес-записи до и после изменения не сохраняются. [INSERT](VBA/0046.bas#L36) · [Соединение Access](VBA/0021.cls#L8) · [ODBC-привязка](Database_Inventory.md#L1093)

| Поле | Источник и значение |
|---|---|
| `logid` | Первичный ключ, выдаётся PostgreSQL из `operation_log_logid_seq`. Базовый запрос списка сортирует по нему. [Последовательность](../albase_schema.backup#L17366) · [PK](../albase_schema.backup#L18962) |
| `userid` | `Nz(iUser.id,0)`. Это ID прикладной учётной записи сеанса. Контрол списка показывает текущее `users.user_name` по этому ID. Если строка пользователя отсутствует, исходная запись журнала остаётся в выборке. [Идентификатор сеанса](VBA/0035.cls#L250) · [Справочник пользователей списка](Queries/0213.sql) |
| `operation_date` | `Now()` на рабочем месте, преобразованное Access через `CVDATE`. В PostgreSQL — `timestamp without time zone`. Порядок по ID и порядок по часам клиента могут различаться. [Запись даты](VBA/0046.bas#L39) |
| `table_id` | Числовой тип, заданный в вызове. Название в интерфейсе берётся из `tables.table_descr`. `tables.table_name` — историческое имя из каталога; оно не всегда совпадает с физической таблицей или с происхождением аргумента. [Справочник](../albase_schema.backup#L14735) · [SQL контрола](Queries/0212.sql) |
| `row_id` | Число, которое передал модуль. Обычно это ключ шапки, иногда ID другой сущности или 0. Пара `(table_id,row_id)` не обеспечена внешним ключом. Удаление объекта не отзывает сделанную запись. [Определение полей](../albase_schema.backup#L10086) |
| `operation` | Первые **четыре** символа аргумента с сохранением регистра. Колонка БД вмещает пять. Например, `ExpXL → ExpX`, `ImpXL → ImpX`, `+ENTR → +ENT`, `-ENTR → -ENT`. `Add` и `ADD` встречаются как разные исходные строки. [Усечение](VBA/0046.bas#L39) |
| `description` | Первые 200 символов переданного описания. Это может быть имя, номер, код товара, диапазон дат, старое/новое значение или пустая строка. Отображается сохранённый текст, поэтому переименование объекта не переписывает историю. [Ограничение длины](VBA/0046.bas#L39) |

**Граница достоверности.** Процедура не принимает соединение или транзакцию вызывающей формы. Если документ пишется на отдельном `CnDirect`, запись журнала не участвует в его транзакции. Например, CSO Editor и Subscribe Editor вызывают `UserLog` до своего `CommitTrans`. Сама процедура строит SQL конкатенацией, без общего экранирования апострофов. Client Editor явно использует `SQLQuote` для имени клиента; другие формы передают описание без этой обработки. При ошибке INSERT процедура показывает «Error writing to logbook» и выходит без повторного возбуждения ошибки. Поэтому запись в журнале не доказывает фиксацию документа, а успешное изменение документа не гарантирует появления записи. [Обработка ошибки](VBA/0046.bas#L36) · [Клиент](VBA/0060.form.cls#L465) · [CSO](VBA/0078.form.cls#L637) · [Подписка](VBA/0258.form.cls#L101)

## 2. Какие действия и модули попадают в журнал

- **Клиенты, проекты и КП.** Карточки организаций и контактов пишут свои ID. Экспорт списка контактов передаёт тип 1, `row_id=0` и текст фильтра. Project Editor пишет тип 3. Все четыре редактора КП — CIP и DDP1–3 — передают тип 10 и номер КП, хотя CIP и DDP используют разные таблицы. Создание договора из КП журналируется под типом 19. [Клиенты](VBA/0060.form.cls#L465) · [Экспорт](VBA/0063.form.cls#L144) · [Проект](VBA/0208.form.cls#L700) · [КП CIP](VBA/0146.form.cls#L1032) · [КП DDP](VBA/0152.form.cls#L760)
- **Договор и цепочка закупки.** Contract пишет создание и изменение договора, экспорт, действия брокера и создание Request. Request, PO, Bill, Spec, Invoice, ГТД и дополнительные расходы имеют свои коды типов. При выпуске Invoice журнал может заполнять Bill или Spec; при возврате инвойса из состава ГТД записывается операция `DELI` по ID ГТД. Это другой смысл, чем физическое удаление Invoice с `DEL` по ID Invoice. [Договор → Request](VBA/0072.form.cls#L1093) · [Bill → Invoice](VBA/0024.form.cls#L473) · [Spec → Invoice](VBA/0248.form.cls#L259) · [Возврат из ГТД](VBA/0099.form.cls#L29) · [Удаление Invoice](VBA/0126.form.cls#L31)
- **Прайс и справочники.** Bundle, DDP и NET пишут тип 11 с числовым `prodid` и строковым `productid`. NET дополнительно пишет `Blck`, `WGHT`, `Pric`, `Tax`, `Desc` и `Chek`. Для групп прайса используется тип 21. Адресные справочники, поставщики, единицы и классификаторы оборудования имеют собственные вызовы. [Редактор NET](VBA/0191.form.cls#L163) · [Группы](VBA/0171.form.cls#L219) · [Классификатор](VBA/0123.form.cls#L160)
- **Сервис, установки и уведомления.** CSO (39), Serv Editor (40), Serv Call Editor (41), Install Base Editor (8) и Subscribe Editor (47) различаются типами. В одной форме может быть несколько типов действий: CSO пишет импорт и экспорт отдельно от Save. Журналирование персонального будильника и некоторых будильников PO выполняют их редакторы. Автоматическая рассылка через `CheckSubscriptions` и сохранение матрицы Competitors equipment не вызывают `UserLog`. [CSO](VBA/0078.form.cls#L167) · [Установка](VBA/0234.form.cls#L445) · [Будильник](VBA/0007.form.cls#L123) · [Рассылка](VBA/0019.cls#L51) · [Матрица](VBA/0065.form.cls#L28)
- **Прочие источники.** В перечень входят платежи, банковские формы, Ag report, ISO, командировки, учётные записи, смена пароля и другие источники из реестра ниже. При смене пароля передаётся имя пользователя, сам пароль в аргументах `UserLog` отсутствует. Для складского модуля приведены только места вызова на границе журнала в соответствии с исключениями плана. В модулях кода экспортированных отчётов Access прямых вызовов не найдено. [Смена пароля](VBA/0288.form.cls#L52) · [ISO](VBA/0133.form.cls#L343) · [План](../ALBASE_Project_Development_Plan.md)

### Где буквальное чтение ID вводит в заблуждение

| Пример | Что фактически сохранено |
|---|---|
| Bookkeeper Project card | Операция `CntP` с типом 17 (в `tables` — `po`), но аргумент ключа — `Me.contractid`, описание — номер договора. Прямое соединение с PO по `row_id` может вернуть постороннюю запись. [Вызов](VBA/0032.form.cls#L547) |
| Bank Conpany Editor и Bank Operation types editor | Оба пишут тип 31. Первый передаёт ID и имя компании, второй — ID и имя банковского типа. Подпись каталога `Bank operation type` не разграничивает источники. [Компания](VBA/0010.form.cls#L75) · [Тип операции](VBA/0017.form.cls#L92) |
| Каталог типов и документы | Тип 10 назван `offer` и охватывает также `offer2`. Тип 16 назван `request`, а рабочая таблица формы — `req`. Тип 27 каталог называет дополнительными расходами ГТД, формы передают в `row_id` значение `gtdid`. [Выбор КП](VBA/0218.form.cls#L142) · [Request](VBA/0219.form.cls#L311) · [Расходы ГТД](VBA/0111.form.cls#L296) |
| Subscribe Editor | При новом правиле журнал получает ID контрола до получения серверного ID. Все 86 строк ADD по типу 47 в ранее проверенном снимке имеют `row_id=0`; две EDIT имеют ненулевой ключ. [Вызов](VBA/0258.form.cls#L103) · [Проверка подписок](Subscriptions_Analysis.md) |
| Пользователи и будильники | `operation_log.userid` — пользователь, совершивший действие. Например, Users Editor в `row_id` передаёт ID **редактируемой** учётной записи, а форма Alarm — ID будильника. Получатель будильника не является автоматически автором записи журнала. [Учётная запись](VBA/0286.form.cls#L119) · [Будильник](VBA/0007.form.cls#L123) |

## 3. Просмотр Log book

Кнопка главного меню проверяет `iUser.Rights("Administration","Logbook")` и только при успехе открывает `Log book`. Родительская форма содержит подформу `Log Book Subform` и кнопку выхода. При загрузке вызывает `Requery`. Стрелки вверх/вниз вызывают переход к предыдущей/следующей записи Access, Esc закрывает окно. [Меню](VBA/0138.form.cls#L50) · [Макет](Forms/0135.txt#L731) · [Клавиши](VBA/0135.form.cls#L18) · [Общая процедура](VBA/0046.bas#L228)

- **Выборка.** SQL возвращает `operation_log.*` и повторно `logid` с `ORDER BY logid DESC`. В SQL нет условия по пользователю, периоду или типу. Подформа также содержит сохранённую сортировку `operation_date DESC` и выражение фильтра «дата равна сегодня». В макете есть `FilterOn` и `OrderByOn`, но `FilterOnLoad=0`. VBA не навязывает сегодняшний день; обработчик `Form_ApplyFilter` содержит только комментарий. Исходный запрос и сохранённое состояние интерфейса различаются. Фактический начальный набор строк в запущенном Access не проверялся. [SQL](Queries/0214.sql) · [Фильтр](Forms/0136.txt#L28) · [Сортировка](Forms/0136.txt#L631) · [При открытии](Forms/0136.txt#L827)
- **Колонки.** Привязаны `userid`, `row_id`, `operation_date`, `operation`, `description` и `table_id`. У контрола `logid` задано `Visible = NotDefault`. Для пользователя и типа объекта отдельные списки отображают логин и описание из справочников, исходные числовые ключи остаются в строке. Предварительного INNER JOIN, отбрасывающего строки с неизвестным типом или пользователем, в запросе нет. [Контролы](Forms/0136.txt#L1215) · [Типы](Queries/0212.sql) · [Пользователи](Queries/0213.sql) · [Источник подформы](Queries/0447.sql)
- **Переход к объекту.** Общего диспетчера `table_id → форма объекта` здесь нет. В родительском VBA осталась `bEdit_Click`, которая ожидает `projectid` и открывает Project Editor. Поля `projectid` в источнике журнала нет, кнопка Edit в экспортированном макете не найдена. Отдельного штатного действия удаления или исправления строки журналом не обнаружено. У родительской формы отключены добавление и удаление; это свойство родителя само по себе не доказывает запрет записи через связанную подформу или БД. [Оставшийся обработчик](VBA/0135.form.cls#L8) · [Свойства родителя](Forms/0135.txt#L9) · [Источник подформы](Queries/0447.sql)

## 4. Кто ещё читает журнал

| Потребитель | Отбор и результат |
|---|---|
| Продолжение работы над проектом | Два обработчика Continue ищут `MAX(logid)` текущего пользователя среди типов 3 и 10. Для проекта используют `row_id` напрямую. Для КП ищут проект сначала через `offer`, затем через `offer2`. Это открывает проект последней подходящей журналируемой операции; простое открытие карточки не обязательно оставляет след. [Первый обработчик](VBA/0031.form.cls#L125) · [Второй](VBA/0218.form.cls#L142) |
| Поиск контактов | При заполненном `Created_after` поиск добавляет соединение контакта с `Log.row_id` и условия `table_id=2`, `operation='Add'`, `operation_date` строго позже выбранной даты. Отсутствующая запись Add влияет на результат поиска. [Условия](VBA/0061.form.cls#L80) · [Соединение](VBA/0061.form.cls#L105) |
| История прайса | В выгрузке есть запросы истории для типа 11 по текстовому `productid` в `description` и типа 21 по `g_name`. Они соединяют журнал с `users` и сортируют по дате. При изменении кода/имени или исчезновении пользователя результат такого запроса может отличаться от истории числового объекта. [Группы](VBA/0171.form.cls#L123) · [Bundle](VBA/0188.form.cls#L29) · [DDP](VBA/0190.form.cls#L178) · [NET](VBA/0191.form.cls#L253) · [Сохранённый запрос](Queries/0284.sql) |
| `q Operation log для Саши` | Запрос считает `Count(row_id)` для `operation="ADD"` и даты после 31.12.2022 с группировкой по году, типу и пользователю. Это число строк с непустым `row_id`, включая нулевые и повторные ключи, а не число уникальных объектов. [SQL](Queries/0570.sql) |

## 5. Права и настройки

| Участок | Проверка и влияние |
|---|---|
| Вход из главного меню | `Administration / Logbook` — модуль 14, право 30. `iUser.Rights` ищет ID через `modules_rights` и `modules`, затем назначение в `users_rights`. Важная особенность: административный обход в реализации допускается только при `sModule <> "Administration" And sRight <> "Admin"`. Для вызова **Administration / Logbook** первая часть ложна. Одного права `Administration / Admin` недостаточно: требуется явное назначение 30. В локальной БД таких назначений два. Семь назначений Admin не расширяют эту выборку. [Вход](VBA/0138.form.cls#L50) · [Условие функции](VBA/0035.cls#L174) · [Каталог](Rights_And_Settings_PostgreSQL.md#L63) |
| Собственная форма и запись | Активной повторной проверки права в `Form_Open` родителя или подформы нет. Проверки `offer / add, edit, delete, comm` в `Form_Load` закомментированы. `UserLog` читает ID текущего пользователя и не требует права 30. Поэтому пользователь может быть автором операций без доступа к этому пункту меню. Ни процедура, ни SQL списка напрямую не обращаются к `modules`, `modules_rights`, `users_rights` или `albase_params`. [Родитель](VBA/0135.form.cls#L23) · [Подформа](VBA/0136.form.cls#L7) · [Запись](VBA/0046.bas#L36) |
| Состояние окна | При выгрузке вызывается `SaveSettings("Form",Me.name)`. В пользовательском реестре VBA под именем приложения ALBASE и формы сохраняются `Left`, `Top`, `WindowWidth`, `WindowHeight`, `OrderBy`, `OrderByOn`, `Filter`, `FilterOn` родительского окна. Вызов `RestoreSettings` при загрузке закомментирован. `iParam` в этом маршруте не задействован. Поиск ключей по имени Logbook/Log book в `albase_params` совпадений не дал. [Выгрузка](VBA/0135.form.cls#L39) · [Запись настроек](VBA/0014.bas#L201) · [Имя приложения](VBA/0016.bas#L4) |

## 6. Сверка с PostgreSQL

Локальная `albase`, 6 декабря 2026 года, транзакции `REPEATABLE READ READ ONLY`. Проверялись агрегаты и метаданные, без вывода индивидуальных описаний журнала.

| Показатель | Результат |
|---|---|
| Объём и даты | 1 050 923 строки. Диапазон `operation_date` от 19.12.2007 до 02.12.2026. |
| Пользователи | 50 различных значений `userid`, включая 0. У 1 049 строк `userid=0`. Всего без совпадения с `users` также 1 049 строк. |
| Объекты | 41 значение `table_id` в данных. 40 кодов соответствуют типам из найденных вызовов. Одна дополнительная строка `Edit` имеет `table_id=0` без записи в справочнике. В 2 086 строках `row_id=0`. |
| Основные источники по типу | КП (10) — 454 010 строк, прайс (11) — 122 781, проекты (3) — 115 041, договоры (19) — 77 824, контакты (2) — 59 095. Это объёмы журнала по типу, не количество документов или действий одного экрана. |
| Операции | `Edit` — 670 767, `EDIT` — 81 122, `Add` — 190 335, `ADD` — 36 491. Для типа 10 есть 15 исторических `EdFx`, которым не найден соответствующий вызов в текущей VBA-выгрузке. Происхождение этих строк по снимку не установлено. |
| Серверная сторона | В каталоге ограничений есть PK по `logid` и обязательность полей. Внешних ключей к пользователю или бизнес-объекту нет. Единственный индекс — PK. На `operation_log` нет пользовательских триггеров; в текстах серверных процедур вне системных схем не найдено упоминаний `operation_log`. В проверенных исходниках ALBASE_service прямой записи в эту таблицу также не найдено. |

Воспроизводимая сверка без потери строк с отсутствующей расшифровкой:

```sql
SELECT o.table_id, t.table_name, o.operation,
       count(*) AS journal_entries,
       count(*) FILTER (WHERE o.row_id = 0) AS zero_object_ids,
       count(*) FILTER (WHERE u.userid IS NULL) AS unknown_users
FROM public.operation_log AS o
LEFT JOIN public.tables AS t ON t.tableid = o.table_id
LEFT JOIN public.users AS u ON u.userid = o.userid
GROUP BY o.table_id, t.table_name, o.operation
ORDER BY o.table_id, journal_entries DESC;
```

## 7. Реестр вызовов UserLog

Ссылки в колонке операций ведут к каждому из 157 незакомментированных мест вызова. В первой колонке приведено фактическое имя из `public.tables` для переданного числа. Последняя колонка воспроизводит два последних аргумента VBA в их исходном порядке — `row_id`, затем `description`. В одной строке объединены вызовы с одинаковыми обработчиком, типом и выражениями аргументов. Повтор ссылки с тем же кодом обозначает отдельную ветку. Закомментированный вызов из Funnel quarters не входит в подсчёт. [Пример отключённой записи](VBA/0094.form.cls#L150)

| Тип и имя каталога | Модуль и обработчик | Операции и места вызова | Аргументы объекта и описания |
|---|---|---|---|
| 1 · `clients` | Client Editor · `bSave_Click` | [Add](VBA/0060.form.cls#L465), [Edit](VBA/0060.form.cls#L469) | `Me.clientid, SQLQuote(Me.client_name)` |
| 1 · `clients` | Clients List subform · `bToXL_Click` | [ExpXL](VBA/0063.form.cls#L144) | `0, Left(Me.FilterString, 200)` |
| 2 · `contacts` | Client Contacts · `bSave_Click` | [Add](VBA/0050.form.cls#L410), [Edit](VBA/0050.form.cls#L413) | `Me.contactid, Me.last_name + " " + Me.first_name + " " + Me.middle_name` |
| 2 · `contacts` | Client Contacts new · `bSave_Click` | [Add](VBA/0054.form.cls#L375), [Edit](VBA/0054.form.cls#L378) | `Me.contactid, Me.last_name + " " + Me.first_name + " " + Me.middle_name` |
| 3 · `projects` | Project Editor · `bSave_Click` | [Add](VBA/0208.form.cls#L700) | `Nz(Me.projectid), Me.project_no` |
| 3 · `projects` | Project Editor · `bSave_Click` | [Edit](VBA/0208.form.cls#L703) | `Me.projectid, Me.project_no` |
| 4 · `alarms` | Alarm · `bSave_Click` | [Add](VBA/0007.form.cls#L123), [Edit](VBA/0007.form.cls#L126) | `Nz(Me.alarmid), Me.description` |
| 4 · `alarms` | PO contracts conditions · `AddAlarm` | [ADD](VBA/0174.form.cls#L74) | `Me.alarmid, alarm![description]` |
| 4 · `alarms` | PO contracts conditions · `EditAlarm` | [EDIT](VBA/0174.form.cls#L99) | `Me.alarmid, alarm![description] & " изменена дата с " & OldDate & " на " & alarm![alarm_date]` |
| 4 · `alarms` | PO contracts conditions · `DelAlarm` | [DEL](VBA/0174.form.cls#L112) | `Me.alarmid, "Договор № " & Me.Parent.List.Form.contractid` |
| 4 · `alarms` | PO contracts docs · `AddAlarm` | [ADD](VBA/0176.form.cls#L73) | `Me.alarmid, alarm![description]` |
| 4 · `alarms` | PO contracts docs · `EditAlarm` | [EDIT](VBA/0176.form.cls#L98) | `Me.alarmid, alarm![description] & " изменена дата с " & OldDate & " на " & alarm![alarm_date]` |
| 4 · `alarms` | PO contracts docs · `DelAlarm` | [DEL](VBA/0176.form.cls#L111) | `Me.alarmid, "Договор № " & Me.Parent.List.Form.contractid` |
| 4 · `alarms` | Po contracts orders · `AddAlarm` | [ADD](VBA/0177.form.cls#L116), [ADD](VBA/0177.form.cls#L128) | `Me.alarmid, alarm![description]` |
| 4 · `alarms` | Po contracts orders · `EditAlarm` | [EDIT](VBA/0177.form.cls#L156) | `Me.alarmid, alarm!description & " изменена c " & OldDate & " на " & alarm![alarm_date]` |
| 4 · `alarms` | Po contracts orders · `DelAlarm` | [DEL](VBA/0177.form.cls#L173) | `Me.alarmid, "Готовность по заказу № " & Me.po_no` |
| 4 · `alarms` | Po contracts orders · `DelAlarm` | [DEL](VBA/0177.form.cls#L182) | `Me.alarmid, "Аттестация по заказу № " & Me.po_no` |
| 4 · `alarms` | Po contracts subform · `AddAlarm` | [ADD](VBA/0178.form.cls#L117) | `Me.alarmid, "Договор № " & Me.contract_no` |
| 4 · `alarms` | Po contracts subform · `EditAlarm` | [EDIT](VBA/0178.form.cls#L141) | `Me.alarmid, alarm![description] & " Изменена дата с " & OldDate & " на " & alarm![alarm_date]` |
| 4 · `alarms` | Po contracts subform · `DelAlarm` | [DEL](VBA/0178.form.cls#L154) | `Me.alarmid, "Договор № " & Me.contract_no` |
| 5 · `suppliers` | Suppliers Editor · `bSave_Click` | [Add](VBA/0262.form.cls#L124), [Edit](VBA/0262.form.cls#L127) | `Nz(Me.supplierid), Me.supplier` |
| 7 · `insteq_types` | Competitors · `bSave_Click` | [Add](VBA/0064.form.cls#L99), [Add](VBA/0064.form.cls#L109), [Edit](VBA/0064.form.cls#L115) | `Nz(Me("EqType" & Me.Level)), Me.EditEqType` |
| 7 · `insteq_types` | Installrd List EditEqTypes · `bSave_Click` | [Add](VBA/0123.form.cls#L160), [Add](VBA/0123.form.cls#L171), [Edit](VBA/0123.form.cls#L178) | `Nz(Me("EqType" & Me.Level)), Me.EditEqType` |
| 7 · `insteq_types` | Installrd List EditEqTypes · `DelType` | [Del](VBA/0123.form.cls#L325) | `id, Nz(DLookup("eq_description", "insteq_types", "insteq_typeid=" & id))` |
| 7 · `insteq_types` | Serv List EditEqTypes · `bSave_Click` | [Add](VBA/0240.form.cls#L160), [Add](VBA/0240.form.cls#L171), [Edit](VBA/0240.form.cls#L178) | `Nz(Me("EqType" & Me.Level)), Me.EditEqType` |
| 7 · `insteq_types` | Serv List EditEqTypes · `DelType` | [Del](VBA/0240.form.cls#L325) | `id, Nz(DLookup("eq_description", "insteq_types", "insteq_typeid=" & id))` |
| 8 · `contacts_installed` | Install base Editor · `bSave_Click` | [Add](VBA/0117.form.cls#L246), [Edit](VBA/0117.form.cls#L249) | `Nz(Me.cont_installid, 0), Me.system_model` |
| 9 · `users` | Users Editor · `bSave_Click` | [Add](VBA/0286.form.cls#L119), [Edit](VBA/0286.form.cls#L122) | `Me.userid, Me.user_name` |
| 9 · `users` | Users password · `bSave_Click` | [PASW](VBA/0288.form.cls#L52) | `iUser.id, iUser.FullName` |
| 10 · `offer` | Offer_CIP · `bSave_Click` | [Add](VBA/0146.form.cls#L1032), [Edit](VBA/0146.form.cls#L1037) | `Nz(Me.offerid), Me.prefix & "-" & Format(Me.docno, FormatProjectNo) & "-" & CStr(Me.suffix)` |
| 10 · `offer` | Offer_DDP · `bSave_Click` | [Add](VBA/0152.form.cls#L760), [Edit](VBA/0152.form.cls#L765) | `Nz(Me.offerid), Me.prefix & "-" & Format(Me.docno, FormatProjectNo) & "-" & CStr(Me.suffix)` |
| 10 · `offer` | Offer_DDP2 · `bSave_Click` | [Add](VBA/0161.form.cls#L999), [Edit](VBA/0161.form.cls#L1004) | `Nz(Me.offerid), Me.prefix & "-" & Format(Me.docno, FormatProjectNo) & "-" & CStr(Me.suffix)` |
| 10 · `offer` | Offer_DDP3 · `bSave_Click` | [Add](VBA/0168.form.cls#L969), [Edit](VBA/0168.form.cls#L974) | `Nz(Me.offerid), Me.prefix & "-" & Format(Me.docno, FormatProjectNo) & "-" & CStr(Me.suffix)` |
| 11 · `price_list` | price editor Bundle · `Save_Data` | [Add](VBA/0188.form.cls#L267), [Edit](VBA/0188.form.cls#L270) | `Nz(Me.prodid), Me.productid` |
| 11 · `price_list` | price editor DDP · `Save_Data` | [Add](VBA/0190.form.cls#L142), [Edit](VBA/0190.form.cls#L145) | `Nz(Me.prodid), Me.productid` |
| 11 · `price_list` | price editor NET · `bBlock_Click` | [Blck](VBA/0191.form.cls#L15) | `Nz(Me.prodid), Me.productid` |
| 11 · `price_list` | price editor NET · `Save_Data` | [WGHT](VBA/0191.form.cls#L163), [Add](VBA/0191.form.cls#L169), [Edit](VBA/0191.form.cls#L174), [Pric](VBA/0191.form.cls#L177), [Tax](VBA/0191.form.cls#L181), [Desc](VBA/0191.form.cls#L185) | `Nz(Me.prodid), Me.productid` |
| 11 · `price_list` | price editor NET · `bCheck_Click` | [Chek](VBA/0191.form.cls#L211) | `Nz(Me.prodid), Me.productid` |
| 12 · `country` | Client Add Country · `bOk_Click` | [Add](VBA/0046.form.cls#L72), [Edit](VBA/0046.form.cls#L74) | `Nz(Me.countryid), Me.country1` |
| 13 · `region` | Client Add Region · `bOk_Click` | [Add](VBA/0047.form.cls#L78), [Edit](VBA/0047.form.cls#L80) | `Nz(Me.regionid), Me.region1` |
| 14 · `street` | Client Add Street · `bOk_Click` | [Add](VBA/0048.form.cls#L80), [Edit](VBA/0048.form.cls#L82) | `Nz(Me.streetid), Me.street1` |
| 15 · `city` | Client Add City · `bOk_Click` | [Add](VBA/0045.form.cls#L92), [Edit](VBA/0045.form.cls#L94) | `Nz(Me.cityid), Me.city1` |
| 16 · `request` | Contract · `bRequestOrder_Click` | [Add](VBA/0072.form.cls#L1093) | `reqid, Left(Me.contract_no, 1) & "R" & Mid(Me.contract_no, 3)` |
| 16 · `request` | Request · `bSave_Click` | [ADD](VBA/0219.form.cls#L311), [EDIT](VBA/0219.form.cls#L314) | `Nz(Me.reqid), Me.req_no` |
| 16 · `request` | Request list · `bDelete_Click` | [DEL](VBA/0224.form.cls#L22) | `Me!List.Form!reqid, Me!List.Form!req_no` |
| 16 · `request` | Request list subform · `bDelete_Click` | [DEL](VBA/0225.form.cls#L45) | `Me.reqid, Me.req_no` |
| 17 · `po` | Bookkeeper Project card · `bSave_Click` | [CntP](VBA/0032.form.cls#L547) | `Nz(Me.contractid), Me.contract_no` |
| 17 · `po` | Po · `bSave_Click` | [ADD](VBA/0172.form.cls#L882), [EDIT](VBA/0172.form.cls#L885) | `Nz(Me.poid), Nz(Me.po_no, "")` |
| 17 · `po` | Po list · `bDelete_Click` | [DEL](VBA/0179.form.cls#L100) | `F!poid, F!po_no` |
| 17 · `po` | Po list subform · `New_date_LostFocus` | [SPDT](VBA/0181.form.cls#L317) | `Me.poid, Me.po_no & " с " & Me.site_prep_date & " на " & Me.New_date` |
| 17 · `po` | Po list subform · `New_date_LostFocus` | [SPDT](VBA/0181.form.cls#L322) | `Me.poid, Me.po_no & " с " & Me.site_prep_date & " на пусто"` |
| 18 · `bill` | Bill · `bSave_Click` | [ADD](VBA/0024.form.cls#L616), [EDIT](VBA/0024.form.cls#L619) | `Nz(Me.billid), Nz(Me.proforma_no, "")` |
| 19 · `contract` | Contract · `bNakl_Click` | [NAKL](VBA/0072.form.cls#L211) | `Nz(Me.contractid), Me.contract_no` |
| 19 · `contract` | Contract · `broker_check_AfterUpdate` | [BRO](VBA/0072.form.cls#L1124), [BRO](VBA/0072.form.cls#L1129) | `Nz(Me.contractid), Me.contract_no & " SET"` |
| 19 · `contract` | Contract · `broker_check_AfterUpdate` | [BRO](VBA/0072.form.cls#L1132) | `Nz(Me.contractid), Me.contract_no & " UNSET"` |
| 19 · `contract` | Contract · `bSave_Click` | [Add](VBA/0072.form.cls#L1312), [Edit](VBA/0072.form.cls#L1315) | `Nz(Me.contractid), Me.contract_no` |
| 19 · `contract` | Contract · `bXML_Click` | [XML](VBA/0072.form.cls#L1492) | `Nz(Me.contractid), Me.contract_no` |
| 19 · `contract` | Contracts List · `bAdd_Click` | [ADD](VBA/0076.form.cls#L429) | `Contrid, Cnt_no` |
| 19 · `contract` | Contracts List · `bDelete_Click` | [DEL](VBA/0076.form.cls#L482) | `Me.contractid, Me.contract_no` |
| 19 · `contract` | Offer_CIP · `bContract_Click` | [ADD](VBA/0146.form.cls#L323) | `Contrid, Cnt_no` |
| 19 · `contract` | Offer_DDP2 · `bDDP_contract_Click` | [ADD](VBA/0161.form.cls#L335) | `Contrid, Cnt_no` |
| 19 · `contract` | Offer_DDP3 · `bDDP_contract_Click` | [ADD](VBA/0168.form.cls#L323) | `Contrid, Cnt_no` |
| 20 · `facts` | Contacts Event Editor · `bSave_Click` | [Add](VBA/0067.form.cls#L88), [Edit](VBA/0067.form.cls#L91) | `Nz(Me.factid), Left(Me.fact_group & "@" & Me.fact_name, 25)` |
| 21 · `pl_groups` | pl_groups · `bSave_Click` | [Edit](VBA/0171.form.cls#L219), [Add](VBA/0171.form.cls#L237) | `Nz(Me.pl_id), Me.g_name` |
| 23 · `acc_oper_type` | Bo · `bSave_Click` | [EDIT](VBA/0029.form.cls#L190) | `0, ""` |
| 24 · `units` | Units editor · `bSave_Click` | [Add](VBA/0285.form.cls#L99), [Edit](VBA/0285.form.cls#L102) | `Nz(Me.unitid), Me.unit_rus` |
| 25 · `invoice` | Bill · `bBALI_Click` | [ADD](VBA/0024.form.cls#L473) | `id, Nz(Me.po_no, "")` |
| 25 · `invoice` | Delivery · `bSave_Click` | [DLVR](VBA/0084.form.cls#L61) | `Nz(Me.invoiceid), Nz(Me.docno, "")` |
| 25 · `invoice` | Invoice · `bApprove_Click` | [APPR](VBA/0124.form.cls#L39) | `Nz(Me.invoiceid), Nz(Me.docno, "")` |
| 25 · `invoice` | Invoice · `bSave_Click` | [ADD](VBA/0124.form.cls#L434), [EDIT](VBA/0124.form.cls#L437) | `Nz(Me.invoiceid), Nz(Me.docno, "")` |
| 25 · `invoice` | Invoice list · `bDelete_Click` | [DEL](VBA/0126.form.cls#L31) | `F!invoiceid, F!docno` |
| 25 · `invoice` | Spec · `bInvoice_Click` | [ADD](VBA/0248.form.cls#L259) | `id, Nz(RsBill!po_no, "")` |
| 26 · `gtd` | GTD · `bSave_Click` | [ADD](VBA/0097.form.cls#L281), [EDIT](VBA/0097.form.cls#L284) | `Nz(Me.gtdid), Nz(Me.gtdno, "")` |
| 26 · `gtd` | GTD invoices · `bBackToInvoice_Click` | [DELI](VBA/0099.form.cls#L29) | `Me.Parent.gtdid, "Вернули инвойс " & Nz(Me.docno, "") & " на доработку"` |
| 26 · `gtd` | GTD new · `bGTD_Click` | [ADD](VBA/0104.form.cls#L150) | `id, "Вброс инвойса " & F.docno & " в ГТД"` |
| 27 · `gtd_paym` | GTD paym · `bSave_Click` | [EDIT](VBA/0107.form.cls#L424) | `Nz(Me.gtdid, 0), Nz(Me.gtdno, "")` |
| 27 · `gtd_paym` | GTD paym2 · `bSave_Click` | [ADD](VBA/0111.form.cls#L296), [EDIT](VBA/0111.form.cls#L299) | `Nz(Me.gtdid), Nz(Me.gtdno, "")` |
| 28 · `ag_rep` | Ag report edit · `bCalc_Click` | [CLC](VBA/0001.form.cls#L290) | `Nz(Me.repid), Me.date_from & " - " & Me.date_to` |
| 28 · `ag_rep` | Ag report edit · `bSave_Click` | [ADD](VBA/0001.form.cls#L639), [EDIT](VBA/0001.form.cls#L642) | `Nz(Me.repid), Me.date_from & " - " & Me.date_to` |
| 28 · `ag_rep` | Ag reports subform · `bDelete_Click` | [DEL](VBA/0006.form.cls#L45) | `Nz(Me.repid), Nz(Me.date_from, "") & " - " & Nz(Me.date_to, "")` |
| 29 · `company_acc` | Bank Editor · `bSave_Click` | [Add](VBA/0011.form.cls#L102), [Edit](VBA/0011.form.cls#L105) | `Me.comp_accid, Me.bank` |
| 30 · `bank_st` | Bank Statement · `bSave_Click` | [ADD](VBA/0021.form.cls#L128), [EDIT](VBA/0021.form.cls#L131) | `Nz(Me.stid), Me.bank & " " & Nz(Me.st_date, "")` |
| 31 · `bank_oper_types` | Bank Conpany Editor · `bSave_Click` | [Add](VBA/0010.form.cls#L75), [Edit](VBA/0010.form.cls#L78) | `Me.companyid, Me.company_name` |
| 31 · `bank_oper_types` | Bank Operation types editor · `bSave_Click` | [Add](VBA/0017.form.cls#L92), [Edit](VBA/0017.form.cls#L95) | `Me.oper_typeid, Me.type_name` |
| 32 · `bank_details` | Bank Statement editor · `bSave_Click` | [Add](VBA/0022.form.cls#L73), [Edit](VBA/0022.form.cls#L76) | `Me.bank_detid, Me.description` |
| 36 · `spec` | Spec · `bSave_Click` | [ADD](VBA/0248.form.cls#L433), [EDIT](VBA/0248.form.cls#L436) | `Nz(Me.specid), Nz(Me.spec_no, "")` |
| 37 · `stock` | Bill · `bStock_Click` | [ADD](VBA/0024.form.cls#L771) | `id, Nz(Me.po_no, "")` |
| 37 · `stock` | Stock_remains · `Stock_in_close` | [+ENTR](VBA/0042.bas#L185), [-ENTR](VBA/0042.bas#L203) | `Nz(St!stid), Doc_types!doc_type & " " & Nz(St!docno, "")` |
| 37 · `stock` | Stock_remains · `Stock_out_close` | [+ENTR](VBA/0042.bas#L320), [-ENTR](VBA/0042.bas#L344) | `Nz(St!stid), Doc_types!doc_type & " " & Nz(St!docno, "")` |
| 38 · `supplier_paym` | Suppliers paym editor · `bSave_Click` | [ADD](VBA/0264.form.cls#L205), [EDIT](VBA/0264.form.cls#L207) | `Nz(Me.sup_paymid, 0), Nz(Me.paym_date, "")` |
| 39 · `cso` | CSO Editor · `bFromXL_Click` | [ImpXL](VBA/0078.form.cls#L167) | `Nz(Me.csoid, 0), Nz(Me.cso_no, 0)` |
| 39 · `cso` | CSO Editor · `bToExcel_Click` | [ExpXL](VBA/0078.form.cls#L367) | `Nz(Me.csoid, 0), Me.cso_no` |
| 39 · `cso` | CSO Editor · `bSave_Click` | [Add](VBA/0078.form.cls#L640), [Edit](VBA/0078.form.cls#L643) | `Nz(Me.csoid, 0), Me.cso_no` |
| 40 · `serv` | Serv Editor · `bTo_IR_Click` | [ExpXL](VBA/0234.form.cls#L190) | `Nz(Me.servid, 0), Me.system_model + " " + Me.system_ser` |
| 40 · `serv` | Serv Editor · `bSave_Click` | [Add](VBA/0234.form.cls#L445), [Edit](VBA/0234.form.cls#L448) | `Nz(Me.servid, 0), Me.system_model` |
| 41 · `serv_hist` | Serv Call Editor · `bSave_Click` | [Add](VBA/0228.form.cls#L367), [Edit](VBA/0228.form.cls#L370) | `Nz(Me.serv_histid, 0), Me.hist_date` |
| 42 · `trip` | Trip Editor · `bSave_Click` | [Add](VBA/0274.form.cls#L515), [Edit](VBA/0274.form.cls#L518) | `Nz(Me.tripid, 0), Me.employeeid` |
| 44 · `dogovor` | Dogovor · `bSave_Click` | [Add](VBA/0090.form.cls#L84), [Edit](VBA/0090.form.cls#L87) | `Nz(Me.dogovorid), Me.dogovor_no` |
| 46 · `iso_docs` | ISO Editor · `bSave_Click` | [Add](VBA/0133.form.cls#L343), [Edit](VBA/0133.form.cls#L346) | `Nz(Me.isoid, 0), Me.doc_no` |
| 47 · `subscriptions` | Subscribe editor · `bSave_Click` | [ADD](VBA/0258.form.cls#L103), [EDIT](VBA/0258.form.cls#L106) | `Nz(Me.subscribeid), Nz(Me.subscribe_type_id, "")` |

## 8. Сценарии старого журнала

| Сценарий | Условие старой системы | Результат |
| --- | --- | --- |
| Записать действие | Явный вызов из прикладного обработчика | Автор, время, исторический код операции, тип, ID и описание |
| Показать автора и объект | ID разрешаются через справочники | Текущая подпись пользователя и типа вместе с историческим описанием |
| Открыть журнал | Явное право `Administration / Logbook` | Общий список операций |
| Читать историю в другом модуле | Фильтр по типу, ID или описанию | Продолжение работы, фильтр контактов, история прайса, сводный запрос |

Интерактивное открытие Access, изменение настроек окна и создание пробной записи не выполнялись. [Права и настройки](Rights_And_Settings_Analysis.md)
