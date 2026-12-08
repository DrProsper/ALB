# ALBASE — системные настройки (albase_params)

Этап 5 плана. Форма `albase_params` редактирует существующие записи связанной таблицы `public.albase_params`. Класс `iParam` читает значения с учётом компании и языка. Его запись обновляет существующую строку. В экспортированных объектах отдельного сценария создания параметра не найдено. Анализ основан на выгрузке Access и сверке локальной PostgreSQL. [План](../ALBASE_Project_Development_Plan.md#L201) · [Инвентаризация](Database_Inventory.md#L56) · [ODBC-таблица](Database_Inventory.md#L1004)

## 1. Создание и изменение параметра

| Действие | Как работает |
|---|---|
| Открыть редактор | В **Main menu** изображение `bDocsModel` («Docs model») привязано к `bDocsModel_Click`. Обработчик открывает форму `albase_params`. В экспорте у формы задано модальное открытие. [Кнопка](Forms/0138.txt#L10217) · [Обработчик](VBA/0138.form.cls#L37) · [Форма](Forms/0009.txt#L4) |
| Выбрать группу | Непривязанный `param_groupF` получает уникальные существующие группы в алфавитном порядке. При изменении значения вызывается `Me.Requery`. Источник формы выбирает `paramid, param_name, param_value` только по выбранной группе и сортирует по имени. Значения компании и языка не участвуют ни в фильтре формы, ни в отображении. Если в одной группе есть варианты одного имени, видны отдельные строки без подписей их областей. Сохранённое выражение Filter для `Offer DDP ALSI ukr` имеет `FilterOnLoad=0`. У комбобокса нет default, условие источника зависит от фактического выбора группы. [Группы](Queries/0010.sql) · [Источник](Queries/0390.sql) · [Сохранённый фильтр](Forms/0009.txt#L23) · [Перечитывание](VBA/0009.form.cls#L11) |
| Изменить имя или значение | `param_name` и `param_value` — редактируемые привязанные поля, `paramid` скрыт и заблокирован. Группа, компания и язык у строки в форме не редактируются. Отдельной кнопки Save, процедур BeforeUpdate/AfterUpdate записи и вызова `iParam.Value` setter нет. Форма полагается на штатное сохранение привязанной записи в Access через ODBC. Кнопка закрытия вызывает `DoCmd.Close`. Правка имени меняет строковый ключ, который ищут потребители, а её ID сохраняется. [Контролы](Forms/0009.txt#L550) · [Поле ID](Forms/0009.txt#L185) · [Закрытие](VBA/0009.form.cls#L7) |
| Создать или удалить | Свойства `AllowAdditions` и `AllowDeletions` отключены. Setter при отсутствии строки показывает предупреждение и завершает работу. Отдельного INSERT для `albase_params` в исследованных формах, VBA и сохранённых запросах нет. На уровне PostgreSQL для новой строки предусмотрен ID из `albase_params_paramid_seq` и значения по умолчанию. Это возможность хранения, происхождение исторических строк по экспорту установить нельзя. [Свойства](Forms/0009.txt#L4) · [Setter](VBA/0031.cls#L47) · [DDL](../albase_schema.backup#L3134) · [Последовательность](../albase_schema.backup#L17022) |
| Изменить программно | `iParam.Value(...)=...` находит кандидатов и меняет `param_value` текущей записи через `ADODB.Recordset.Update` на `iCn.cn`. В выгрузке найдено два вызова setter: `Stock / resid` и `Stock / LastImportRemains`, оба для `0/0` в общей процедуре импорта остатков. Они обновляют уже существующие служебные значения. Модуль склада остаётся за границей плана. [Setter](VBA/0031.cls#L47) · [Вызовы](VBA/0046.bas#L839) · [Исключения плана](../ALBASE_Project_Development_Plan.md#L159) |

**Поля и идентичность.** `paramid` — первичный ключ. `param_group` и `param_name` — строки до 30 символов, `param_value` — строка до 2000 символов, все три допускают SQL NULL. `companyid` и `langid` — обязательные целые со значением по умолчанию 0. В схеме нет уникальности по `(param_group,param_name,companyid,langid)`, внешних ключей на компанию и язык и проверки типа значения по ключу. Числа, даты, идентификаторы, шаблоны и текст интерпретируются вызывающим кодом. В журнале операций у формы и setter нет записи об изменении параметра. На таблице пользовательских триггеров не обнаружено. [DDL](../albase_schema.backup#L3134) · [PK](../albase_schema.backup#L18146) · [Код формы](VBA/0009.form.cls) · [Код класса](VBA/0031.cls#L47)

## 2. Как iParam выбирает значение

### Чтение одного ключа

`Value(группа, имя, [компания=0], [язык=0], [silent=False])` ищет группу и имя с условиями `(companyid=0 OR companyid=компания)` и `(langid=0 OR langid=язык)`. Берёт первую запись после `ORDER BY companyid ASC, langid DESC`. Ноль в аргументе означает поиск только на уровне 0 по этому измерению. Пропущенная компания не даёт доступа к вариантам любой компании. Сам класс не выводит компанию и язык из текущего пользователя или документа. [Getter](VBA/0031.cls#L22) · [Обёртка iParamValue](VBA/0046.bas#L352)

| При запросе положительных C и L | Очередь просмотра кандидатов |
|---|---|
| 1 | `(0,L)` — общая компания, запрошенный язык |
| 2 | `(0,0)` — общая компания и язык |
| 3 | `(C,L)` — запрошенные компания и язык |
| 4 | `(C,0)` — запрошенная компания, общий язык |

При смешении общих и локальных строк общий уровень компании выигрывает даже у полностью точного совпадения. В пределах одной компании точный положительный язык выигрывает у языка 0. При одинаковой области порядок не уточняется ID. При совпавшей строке с NULL возвращается пустая строка без поиска следующего кандидата. Если строк совсем нет, возвращается `""`. Предупреждение показывается при `ShowWarnings=True` и `silent=False`. В текущем экспорте `ShowWarnings` задан константой `True`, это не ключ `albase_params`. Ключ есть, но его значение NULL и ключ отсутствует — это разные ситуации для предупреждения. [Порядок и результат](VBA/0031.cls#L26) · [Константа](VBA/0016.bas#L9)

### Запись одного ключа и чтение группы

- **Setter `Value`.** Тот же отбор кандидатов, но SQL без `ORDER BY`. Обновляется только первая текущая строка набора, поэтому при нескольких кандидатах setter может изменить другой вариант, чем читает getter. Вставки нет. При отсутствии строки учитывается `ShowWarnings`, аргумент `silent` в этой ветке не используется. [Setter](VBA/0031.cls#L47)
- **`listGroup(группа, компания, язык)`.** Возвращает все строки группы в том же порядке, что getter. Аргументы обязательны. Возвращается внутренний Recordset экземпляра, который следующий вызов чтения может закрыть. Обработчики DDP обходят строки по порядку и присваивают `param_value` полю или контролу с именем `param_name`. Если несколько вариантов попадут в тот же контрол, победит последний обработанный вариант. Например, при наличии общего 0/0 и точного C/L getter выберет 0/0, а такой цикл в договоре закончит присваиванием C/L. Для одной компании при наличии L и 0 цикл, наоборот, закончит языком 0. Отсутствие строк даёт пустой набор и ни одного присваивания. [listGroup](VBA/0031.cls#L77) · [Цикл формы договора](VBA/0072.form.cls#L1679) · [Создание из КП](VBA/0161.form.cls#L183)
- **Область в строковом имени.** Часть групп хранит варианты с `companyid=langid=0`, а выбор выполняет сам модуль, меняя имя группы или ключа. Например, Offer CIP строит `Offer CIP ALSI/BALI/без суффикса компании` и добавляет `rus/eng/ukr`, а Invoice выбирает имя ключа с `_rus` или `_ukr` и при необходимости передаёт компанию отдельно. Такие записи в базе общие по физическим колонкам, но обслуживают конкретный язык или компанию. [Группы CIP](VBA/0146.form.cls#L1444) · [Ключи Invoice](VBA/0124.form.cls#L909)

## 3. Потребители и влияние параметров

Область `0/0` ниже означает поиск только среди общих строк по обоим измерениям. При отсутствии параметра следующее действие определяется потребителем: текст может остаться пустым, числовое преобразование может не пройти, а Excel/Word могут получить пустой путь. Общего резервного значения для конкретных ключей класс не подставляет. [Getter](VBA/0031.cls#L22) · [Пример числового преобразования](VBA/0146.form.cls#L466) · [Пример открытия файла](VBA/0232.form.cls#L115)

| Модули | Группы, область и результат |
|---|---|
| **Коммерческие предложения CIP/DDP1–3** | Динамические группы `Offer CIP…` и `Offer DDP…` в `0/0` заполняют примечания, сроки, оплату, поставку, подписи и для DDP — VAT и Tax Procedure. Бланки Excel читаются отдельными фиксированными ключами DDP/DDP2. DDP3 использует шаблонные ключи DDP2. `Offer CIP / Min sale K` и `Offer DDP / Min sale K` используют подформы расчёта. При создании DDP из CIP общие `Offer DDP / inspector_work, margin_ddp_proc, pf_proc, broker_proc, send_usd, send_inv_usd` и `GTD / import_tax_percent` заполняют расчётные поля. В DDP1 есть резервная ветка формирования имени `Offer DDP rus/ukr` для компаний вне 1 и 3. В снимке таких групп нет, поэтому при попадании туда по обычным текстовым ключам результата не будет. [CIP defaults](VBA/0146.form.cls#L1444) · [DDP1 defaults](VBA/0152.form.cls#L1201) · [DDP2 defaults](VBA/0161.form.cls#L1372) · [DDP3 и Excel](VBA/0168.form.cls#L368) · [Перенос CIP → DDP](VBA/0146.form.cls#L466) · [Разбор КП](Offer_Analysis.md) |
| **Договоры и создание из предложений** | Общий `Contract CIP / FromCompany` ограничивает допустимую компанию CIP в Project editor QList, Contracts List и прямом создании из КП. Общие `caption_left_*`/`caption_right_*` выбираются по языку договора через имя ключа. `Contract DDP / Dogovor_DDP` берётся по компании и языку, `FileToExport` — по компании и языку 3. Группы `Contract DDP fields` и `Contract DDP fields serv` заполняют поля договора при создании из списка и DDP2, а также при смене языка с подтверждением. DDP3 запрашивает обычную группу. `Contract DDP fields / comp_accid` хранится с языком 0 у компаний 1 и 3. [Отметка КП](VBA/0209.form.cls#L69) · [Шаблон договора](VBA/0072.form.cls#L33) · [Экспорт](VBA/0072.form.cls#L107) · [Заполнение при создании](VBA/0076.form.cls#L235) · [DDP3](VBA/0168.form.cls#L187) · [Разбор договора](Contract_Analysis.md) |
| **Request, Delivery и PO** | `Order / ShipToDDP, ShipToContactDDP` задают получателя и контакт. Связанный сценарий из договора использует его компанию, внутренние сценарии Request и Delivery — компанию 1. `Orders / Agilent order, Order` задают шаблон OR в PO в зависимости от `Price List / AgilentID`. `Orders / Alarm_date_diff, Alarm_date_attestation` (`0/0`) сдвигают даты напоминаний договора, условий, готовности и аттестации. Отдельный DataPicker прибавляет срок, основные ветки вычитают его. [Договор → Request](VBA/0072.form.cls#L937) · [Request](VBA/0219.form.cls#L430) · [Delivery](VBA/0084.form.cls#L221) · [Шаблоны OR](VBA/0172.form.cls#L327) · [Будильники](Alarm_List_Analysis.md#L113) |
| **PO List и Spec** | `Specifications` (`0/0`) задаёт реквизиты договора, двуязычные заголовки, дни и текст поставки и оплаты при сборке Spec. `Spec` использует `Specifications / FileToExport` для Excel, а при выпуске Invoice применяет группы `Invoice` и `Price List / AgilentID`. При сборке позиций из PO List запасная единица берётся из `Invoice / default_unit`. [Реквизиты Spec](VBA/0179.form.cls#L302) · [Единица](VBA/0179.form.cls#L462) · [Spec → Invoice](VBA/0248.form.cls#L83) · [Excel](VBA/0248.form.cls#L558) · [Разбор Spec](GTD_Analysis.md) |
| **Bill, Invoice и выбор клиента** | `Invoice / default_unit` (`0/0`) задаёт единицу шапки или заменяет нулевую единицу позиции в Bill, Bill add to invoice, Bo, Request add to invoice и цепочке Spec. Та же группа хранит условия оплаты/поставки, названия оборудования, реквизиты годового договора, подписи и получателей. Подписи и часть получателей/счетов читаются с компанией документа или с явной компанией 2 либо 4. При выборе получателя в CRM сравниваются `ShipToDDP` компаний 2 и 4. Word использует `ContractTemplate/ContractTemplateYear`, Excel — `FileToExport_rus/ukr`; в пяти отчётах Invoice читаются `Account_USD/Account_EUR` для компании документа. [Bill](VBA/0024.form.cls#L130) · [Выбор клиента](VBA/0061.form.cls#L605) · [Подписи Invoice](VBA/0124.form.cls#L751) · [Отчёт](Reports/002.cls#L417) · [Разбор Invoice](Invoice_Analysis.md#L72) |
| **ГТД** | `GTD / import_tax_percent` (`0/0`) записывается в новую шапку ГТД при добавлении из Invoice. При работе с существующей шапкой используется сохранённый процент. `GTD / FileToExport_ved` (`0/0`) — шаблон выгрузки анализа в GTD paym и GTD paym2. [Создание](VBA/0104.form.cls#L71) · [Выгрузка](VBA/0107.form.cls#L56) · [Вариант paym2](VBA/0111.form.cls#L48) · [Разбор ГТД](GTD_Module_Analysis.md) |
| **Прайс, бандлы и поставщики** | `Price List / AgilentID` (`0/0`) задаёт поставщика для бэкапа прайса, признаков интерфейса NET, дополнительной скидки в бандле, экспортных отборов и нескольких веток закупки/оплаты. `AgilentSP1` исключает группу из закрытия старых позиций, `AgilentUnknownPL` задаёт резервную группу импорта, `BundlePrefix` — начало нового кода бандла. При пустом префиксе генератор выходит. `Orders / DefaultSupplier` читается через `iSupplier.DefaultSupplier` и `GetDefaulSupplier()` для значения по умолчанию в формах. Код ищет поставщика по имени и при отсутствии совпадения возвращает 0. [Бэкап и импорт](VBA/0193.form.cls#L14) · [Закрытие](VBA/0193.form.cls#L40) · [Бандл](VBA/0032.cls#L422) · [Поставщик для Spec](VBA/0270.form.cls#L21) · [Поиск поставщика](VBA/0034.cls#L104) · [Обёртка](VBA/0046.bas#L469) · [Разбор прайса](Price_List_Analysis.md) |
| **Клиенты и бухгалтерский выбор клиента** | `Customers / AlarmToControl` (`0/0`) адресует проверку организации из Client Editor и Clients List subform. Фоновая ALBASE_service этот ключ не читает и использует свой фиксированный ID. `Bookkeeper / AccountLang` задаёт язык имени клиента, когда поиск возвращает выбор банковским формам. У `Customers / FileToExportXL` вызов закомментирован, выгрузка создаёт новую книгу. [Ручная проверка](VBA/0060.form.cls#L988) · [Список клиентов](VBA/0063.form.cls#L251) · [Банковские формы](VBA/0061.form.cls#L455) · [Excel](VBA/0061.form.cls#L283) · [Служба](ALBASE_Service_Analysis.md#L5) |
| **Projects Menu, воронка и прогноз** | `Funnel / FileStatusChange` (`0/0`) — шаблон истории статусов из Projects Menu и Ag report edit. `FileToExport, FileToExportToShark` — собственные выгрузки Funnel subform, `FileToExportPL` — две выгрузки прогноза Ag. `Funnel quarters / FileToExport` — отдельный квартальный шаблон. [История](VBA/0218.form.cls#L401) · [Отчёт Ag](VBA/0001.form.cls#L341) · [Shark](VBA/0096.form.cls#L207) · [Кварталы](VBA/0094.form.cls#L39) |
| **Сервис и командировки** | `Service / CSO, Installation report` используют фактическую компанию, язык 0. `Service / Eval report, Service work report` — общие шаблоны для двух выгрузок из Serv Calls Find. `Trip / FileToExport` вызывается с компанией командировки, а в таблице существует общий вариант `0/0`, который подходит любой положительной компании. [CSO](VBA/0078.form.cls#L268) · [Serv Editor](VBA/0234.form.cls#L141) · [Serv Calls Find](VBA/0232.form.cls#L115) · [Командировка](VBA/0274.form.cls#L140) |

**Косвенные обращения из свойств.** `GetDefaulSupplier()` используется как DefaultValue в Bill, Delivery List, GTD List, Invoice List, PO, Po list subform, po requests и Suppliers paym editor. Значение читается и при загрузке свойства формы, без прямого вызова `iParam` в VBA формы. [Bill](Forms/0024.txt#L520) · [Delivery](Forms/0088.txt#L934) · [ГТД](Forms/0103.txt#L405) · [Invoice](Forms/0128.txt#L940) · [PO](Forms/0172.txt#L2431) · [PO List](Forms/0181.txt#L1080) · [PO Requests](Forms/0183.txt#L1626) · [Платежи](Forms/0264.txt#L6001)

Наличие записи в таблице само по себе не подтверждает использование. Например, `Price List / BundlesGroup, Check_alarm_to_user, Check_alarm_to_user2` есть в снимке, а действующих обращений к этим ключам в выгрузке не найдено. Редактор прайса получает адресата из `price_list_brokers`. Для `Orders / Agilent OLS` и `Customers / FileToExportXL` найдены только комментарии. Полный каталог записей и ссылки на обращения ниже позволяют проверить такие случаи по отдельности. [Записи ключей](Rights_And_Settings_PostgreSQL.md#L372) · [Маршрут к брокеру](VBA/0191.form.cls#L705) · [Agilent OLS](VBA/0172.form.cls#L184)

## 4. Права доступа

| Точка | Что проверяется |
|---|---|
| Вход в редактор и сохранение | Штатный обработчик `bDocsModel_Click` открывает форму без `iUser.Rights`. В макете кнопка имеет привязку события и для неё в экспорте не задано отключение или скрытие. Код формы не содержит проверки на открытии и при записи. Право `Administration / Admin`, ID 4, используется отдельной кнопкой пользователей и не ограничивает настройки. `Administration / Logbook`, ID 30, относится к отдельной кнопке журнала. [Открытие](VBA/0138.form.cls#L37) · [Кнопка](Forms/0138.txt#L10217) · [Код формы](VBA/0009.form.cls) · [Вход в Log book](VBA/0138.form.cls#L50) · [Администрирование пользователей](VBA/0138.form.cls#L137) |
| Доступ к ключу из кода | Getter, setter и `listGroup` используют соединение текущего проекта `iCn.cn` и не вызывают `iUser.Rights`. Ни один из них не читает `modules`, `modules_rights` или `users_rights`. Право бизнес-операции может проверяться её формой, а фильтр компании/языка в `iParam` определяет область значения. [Соединение](VBA/0021.cls#L8) · [Getter](VBA/0031.cls#L22) · [Setter](VBA/0031.cls#L47) · [Список группы](VBA/0031.cls#L77) |
| Каталог прикладных прав | В PostgreSQL у `Administration` есть `Admin` (7 назначений) и `Logbook` (2 назначения). Отдельного определения по именам Param, Settings или «настройки» в справочниках не найдено. Для редактора нет вызова по иному имени права. [Каталог прав](Rights_And_Settings_PostgreSQL.md#L32) · [Реестр зависимостей](Rights_And_Settings_Analysis.md#L14) |
| Права PostgreSQL | В локальном снимке владелец таблицы — `postgres`, `relacl IS NULL` (стандартные права таблицы), RLS выключен. Проверка каталога проведена под `postgres`. Она не устанавливает фактические права отдельного подключения Access в рабочей среде. На уровне экспорта ограничений по пользователю, группе или области параметра у формы нет. [Связь ODBC](Database_Inventory.md#L1004) · [DDL владельца](../albase_schema.backup#L3144) |

## 5. Сверка с PostgreSQL

Снимок на 6 декабря 2026 года, локальная `albase` на `127.0.0.1:5432`, транзакция `REPEATABLE READ READ ONLY`. Проверены метаданные, строки по ключам и признаку NULL, без вывода содержимого параметров. В таблице 336 строк, 38 групп и 288 пар «группа — ключ». Точных дублей по четырём полям ключа и совпадений после приведения регистра и обрезки пробелов в одной области нет. 32 значения — SQL NULL, строк с `param_value=''` нет. У одного ключа в текущих данных нигде не сочетаются общий и конкретный уровни компании, равно как общий и конкретный уровни языка. Поэтому порядок при смешении областей выведен из SQL и примера выше. За пределами таблицы серверных функций и представлений с прямым текстовым обращением к `albase_params` в локальном каталоге не найдено. [DDL](../albase_schema.backup#L3134) · [Каталог записей](Rights_And_Settings_PostgreSQL.md#L80)

| Компания | Язык 0 | Язык 1 | Язык 3 |
|---:|---:|---:|---:|
| 0 | 244 | 0 | 0 |
| 1 | 10 | 8 | 13 |
| 2 | 19 | 0 | 0 |
| 3 | 6 | 10 | 11 |
| 4 | 15 | 0 | 0 |

Числовых областей с `langid=2` в снимке нет. Английские тексты при этом встречаются в именованных группах и ключах, например `Offer CIP ALSI eng` и `Contract CIP / caption_left_eng`. Поведение проверено SQL-отбором с условиями getter, без запуска Access. [Английские группы](VBA/0146.form.cls#L1458) · [Английский ключ договора](VBA/0072.form.cls#L1700)

| Запрос | Выбранная область и эффект |
|---|---|
| `Contract DDP / Dogovor_DDP`, 1/1 или 3/3 | Найден точный вариант с непустым значением. Для 1/2 или 0/1 строки нет. |
| `Contract DDP fields / comp_accid`, 1/3 или 3/1 | Возвращается строка своей компании с языком 0. |
| `Invoice / Account_EUR`, 4/0 | Строка есть в 4/0, значение NULL. Getter возвращает пустую строку без предупреждения о пропуске ключа. В 2/0 значение непустое; при запросе 0/0 строки нет. |
| `Service / CSO`, 3/3 | Подходит строка 3/0. Штатный CSO передаёт компанию, язык оставляет по умолчанию. |

## 6. Когда используются значения

Часть параметров используется для заполнения документа при создании, часть, например путь к шаблону, повторно читается при каждой выгрузке. Точки чтения и записи перечислены в указателе ниже.

## 7. Указатель обращений к iParam в выгрузке

Проверены VBA форм, классов, стандартных модулей и отчётов, свойства форм, сохранённый SQL и исходники ALBASE_service. Таблица содержит 299 ссылок на выражения, в том числе 16 закомментированных, и охватывает 51 файл с незакомментированными обращениями. Обёртка связывает `iParamValue` с `iParam.Value`. В колонке области приведены аргументы в порядке «компания, язык», 0 подставлен для пропущенных аргументов. `GR` — переменная с именем группы, которую собирает `LoadDefaults`. Пометка «граница» оставляет ссылку на зависимость из отчёта, исключённого складского/бухгалтерского сценария или обработчика `bOrder`. Пометка «старый обработчик» у Invoice означает, что экспорт содержит VBA без одноимённой кнопки в макете. Ссылки фиксируют наличие выражения в источнике. Достижимость в Access определяется используемой формой и условиями процедуры. [Обёртка](VBA/0046.bas#L352) · [Старый экспорт](VBA/0124.form.cls#L515) · [Инвентаризация отчётов](Reports/Reports_Inventory.md) · [Исключения](Contract_Analysis.md#L3)

| Модуль / обработчик | Группа | Компания, язык | Вызов | Ключи и строки источника |
|---|---|---|---|---|
| Invoice Agilent | `Invoice` | `Me.companyid, 0` | Value · граница | `Account_USD` [417](Reports/002.cls#L417), `Account_EUR` [419](Reports/002.cls#L419) |
| Invoice BALI eng | `Invoice` | `Me.companyid, 0` | Value · граница | `Account_USD` [417](Reports/008.cls#L417), `Account_EUR` [419](Reports/008.cls#L419) |
| Invoice BALI rus | `Invoice` | `Me.companyid, 0` | Value · граница | `Account_USD` [394](Reports/009.cls#L394), `Account_EUR` [396](Reports/009.cls#L396) |
| Invoice BALI ukr | `Invoice` | `Me.companyid, 0` | Value · граница | `Account_USD` [424](Reports/010.cls#L424), `Account_EUR` [426](Reports/010.cls#L426) |
| Invoice NewLab ukr | `Invoice` | `Me.companyid, 0` | Value · граница | `Account_USD` [352](Reports/015.cls#L352), `Account_EUR` [354](Reports/015.cls#L354) |
| Ag report edit / `bCalc_Click` | `Price List` | `0, 0` | Value | `AgilentID` [41](VBA/0001.form.cls#L41) |
| Ag report edit / `bExcel_Click` | `Funnel` | `0, 0` | Value | `FileToExportPL` [341](VBA/0001.form.cls#L341) |
| Ag report edit / `bForecast_new_Click` | `Funnel` | `0, 0` | Value | `FileToExportPL` [431](VBA/0001.form.cls#L431) |
| Ag report edit / `bStatusChange_Click` | `Funnel` | `0, 0` | Value | `FileStatusChange` [691](VBA/0001.form.cls#L691) |
| Bill / `bBALI_Click` | `Invoice` | `Rs!companyid, 0` | Value · комментарий | `Waters` [109](VBA/0024.form.cls#L109), `AJ` [121](VBA/0024.form.cls#L121) |
| Bill / `bBALI_Click` | `Invoice` | `4, 0` | Value · комментарий | `ShipToDDP` [112](VBA/0024.form.cls#L112) [122](VBA/0024.form.cls#L122), `sign_right_1` [124](VBA/0024.form.cls#L124), `position_right_1` [125](VBA/0024.form.cls#L125), `sign_right_2_ukr` [126](VBA/0024.form.cls#L126), `position_right_2_ukr` [127](VBA/0024.form.cls#L127) |
| Bill / `bBALI_Click` | `Invoice` | `Rs!companyid, 0` | Value | `VWR` [114](VBA/0024.form.cls#L114) |
| Bill / `bBALI_Click` | `Invoice` | `4, 0` | Value | `ShipToDDP` [115](VBA/0024.form.cls#L115) [130](VBA/0024.form.cls#L130), `sign_right_1` [117](VBA/0024.form.cls#L117) [132](VBA/0024.form.cls#L132), `position_right_1` [118](VBA/0024.form.cls#L118) [133](VBA/0024.form.cls#L133), `sign_right_2_ukr` [119](VBA/0024.form.cls#L119) [134](VBA/0024.form.cls#L134), `position_right_2_ukr` [120](VBA/0024.form.cls#L120) [135](VBA/0024.form.cls#L135) |
| Bill / `bBALI_Click` | `Invoice` | `2, 0` | Value | `ShipToDDP` [137](VBA/0024.form.cls#L137) |
| Bill / `bBALI_Click` | `Invoice` | `0, 0` | Value | `Payment_terms_ukr` [153](VBA/0024.form.cls#L153), `Delivery_terms_ukr` [154](VBA/0024.form.cls#L154), `instrument_name` [161](VBA/0024.form.cls#L161), `instrument_name_trans` [163](VBA/0024.form.cls#L163), `default_unit` [166](VBA/0024.form.cls#L166) [267](VBA/0024.form.cls#L267) [399](VBA/0024.form.cls#L399), `AgilentContract_no` [176](VBA/0024.form.cls#L176), `AgilentContract_date` [177](VBA/0024.form.cls#L177), `YearContract_no_USD` [179](VBA/0024.form.cls#L179), `YearContract_date_USD` [180](VBA/0024.form.cls#L180), `YearContract_no_EUR` [182](VBA/0024.form.cls#L182), `YearContract_date_EUR` [183](VBA/0024.form.cls#L183), `sign_count` [203](VBA/0024.form.cls#L203) |
| Bill / `bBALI_Click` | `Price List` | `0, 0` | Value | `AgilentID` [175](VBA/0024.form.cls#L175) |
| Bill / `bBALI_Click` | `Invoice` | `compid, 0` | Value | `sign_left_1` [192](VBA/0024.form.cls#L192), `position_left_1` [193](VBA/0024.form.cls#L193), `sign_left_2_ukr` [194](VBA/0024.form.cls#L194), `position_left_2_ukr` [195](VBA/0024.form.cls#L195), `sign_right_1` [197](VBA/0024.form.cls#L197), `position_right_1` [198](VBA/0024.form.cls#L198), `sign_right_2_ukr` [199](VBA/0024.form.cls#L199), `position_right_2_ukr` [200](VBA/0024.form.cls#L200) |
| Bill / `bStock_Click` | `Invoice` | `0, 0` | Value | `default_unit` [754](VBA/0024.form.cls#L754) |
| Bill add to invoice / `bBALI_Click` | `Invoice` | `0, 0` | Value | `default_unit` [113](VBA/0025.form.cls#L113) |
| Bo / `bBALI_Click` | `Invoice` | `0, 0` | Value | `default_unit` [82](VBA/0029.form.cls#L82) |
| iProduct / `GenProductid` | `Price List` | `0, 0` | Value | `BundlePrefix` [422](VBA/0032.cls#L422) |
| iProduct / `price_net_calc` | `Price List` | `0, 0` | Value | `AgilentID` [672](VBA/0032.cls#L672) |
| iSupplier / `DefaultSupplier` | `Orders` | `0, 0` | Value | `DefaultSupplier` [107](VBA/0034.cls#L107) |
| Bookkeeper Projects subform / `bExport_Click` | `Order` | `0, 0` | Value · комментарий | `FileToExport_ukr` [77](VBA/0041.form.cls#L77) |
| Stock_remains / `Stock_in_close` | `Stock` | `0, 0` | Value · граница | `Start accounting date` [129](VBA/0042.bas#L129) |
| Stock_remains / `Stock_out_close` | `Stock` | `0, 0` | Value · граница | `Start accounting date` [264](VBA/0042.bas#L264) |
| Stock_user_funcs / `RefreshProduct` | `Invoice` | `0, 0` | Value | `default_unit` [22](VBA/0044.bas#L22) |
| UserLib / `iParamValue` | `ParamGroup` | `0, 0` | обёртка | `ParamName` [353](VBA/0046.bas#L353) |
| UserLib / `ImportXLStockRemains1C` | `Stock` | `0, 0` | запись · граница | `resid` [839](VBA/0046.bas#L839), `LastImportRemains` [841](VBA/0046.bas#L841) |
| Client Editor / `SetAlarm` | `Customers` | `0, 0` | Value | `AlarmToControl` [988](VBA/0060.form.cls#L988) |
| Clients and Contacts Find / `bToXL_Click` | `Customers` | `0, 0` | Value · комментарий | `FileToExportXL` [283](VBA/0061.form.cls#L283) |
| Clients and Contacts Find / `SelectCustomer` | `Bookkeeper` | `0, 0` | Value · граница | `AccountLang` [441](VBA/0061.form.cls#L441) |
| Clients and Contacts Find / `SelectCustomer` | `Bookkeeper` | `0, 0` | Value | `AccountLang` [457](VBA/0061.form.cls#L457) [463](VBA/0061.form.cls#L463) |
| Clients and Contacts Find / `SelectCustomer` | `Invoice` | `2, 0` | Value | `ShipToDDP` [605](VBA/0061.form.cls#L605), `sign_right_1` [606](VBA/0061.form.cls#L606), `position_right_1` [607](VBA/0061.form.cls#L607), `sign_right_2_ukr` [608](VBA/0061.form.cls#L608), `position_right_2_ukr` [609](VBA/0061.form.cls#L609) |
| Clients and Contacts Find / `SelectCustomer` | `Invoice` | `4, 0` | Value | `ShipToDDP` [610](VBA/0061.form.cls#L610), `sign_right_1` [611](VBA/0061.form.cls#L611), `position_right_1` [612](VBA/0061.form.cls#L612), `sign_right_2_ukr` [613](VBA/0061.form.cls#L613), `position_right_2_ukr` [614](VBA/0061.form.cls#L614) |
| Clients List subform / `SetAlarm` | `Customers` | `0, 0` | Value | `AlarmToControl` [251](VBA/0063.form.cls#L251) |
| Contract / `bDogovor_Click` | `Contract DDP` | `Me.companyid, Me.langid` | Value | `Dogovor_DDP` [33](VBA/0072.form.cls#L33) |
| Contract / `bNakl_Click` | `Contract DDP` | `Me.companyid, 3` | Value | `FileToExport` [107](VBA/0072.form.cls#L107) |
| Contract / `bOrder_Click` | `Order` | `0, 0` | Value · граница | `FileToExport_ukr` [264](VBA/0072.form.cls#L264), `FileToExport` [266](VBA/0072.form.cls#L266) |
| Contract / `bRequestOrder_Click` | `Order` | `Me.companyid, 0` | Value | `ShipToDDP` [937](VBA/0072.form.cls#L937), `ShipToContactDDP` [938](VBA/0072.form.cls#L938) |
| Contract / `langid_AfterUpdate` | `Contract DDP fields serv` | `Me!companyid, Me!langid` | listGroup | `вся группа` [1684](VBA/0072.form.cls#L1684) |
| Contract / `langid_AfterUpdate` | `Contract DDP fields` | `Me!companyid, Me!langid` | listGroup | `вся группа` [1686](VBA/0072.form.cls#L1686) |
| Contract / `langid_AfterUpdate` | `Contract CIP` | `0, 0` | Value | `caption_left_rus` [1698](VBA/0072.form.cls#L1698), `caption_right_rus` [1699](VBA/0072.form.cls#L1699), `caption_left_eng` [1701](VBA/0072.form.cls#L1701), `caption_right_eng` [1702](VBA/0072.form.cls#L1702), `caption_left_ukr` [1704](VBA/0072.form.cls#L1704), `caption_right_ukr` [1705](VBA/0072.form.cls#L1705) |
| Contracts List / `bAdd_Click` | `Contract CIP` | `0, 0` | Value | `FromCompany` [124](VBA/0076.form.cls#L124), `caption_left_rus` [253](VBA/0076.form.cls#L253), `caption_right_rus` [254](VBA/0076.form.cls#L254), `caption_left_eng` [256](VBA/0076.form.cls#L256), `caption_right_eng` [257](VBA/0076.form.cls#L257), `caption_left_ukr` [259](VBA/0076.form.cls#L259), `caption_right_ukr` [260](VBA/0076.form.cls#L260) |
| Contracts List / `bAdd_Click` | `Contract DDP fields serv` | `Cnt!companyid, Cnt!langid` | listGroup | `вся группа` [235](VBA/0076.form.cls#L235) |
| Contracts List / `bAdd_Click` | `Contract DDP fields` | `Cnt!companyid, Cnt!langid` | listGroup | `вся группа` [237](VBA/0076.form.cls#L237) |
| CSO Editor / `bToExcel_Click` | `Service` | `Me.companyid, 0` | Value | `CSO` [268](VBA/0078.form.cls#L268) |
| Delivery / `bStock_Click` | `Order` | `1, 0` | Value | `ShipToDDP` [221](VBA/0084.form.cls#L221), `ShipToContactDDP` [222](VBA/0084.form.cls#L222) |
| Funnel quarters / `bExcel_Click` | `Funnel quarters` | `0, 0` | Value | `FileToExport` [39](VBA/0094.form.cls#L39) |
| Funnel subform / `bExport_Click` | `Funnel` | `0, 0` | Value | `FileToExport` [76](VBA/0096.form.cls#L76) |
| Funnel subform / `bExportToShark_Click` | `Price List` | `0, 0` | Value | `AgilentID` [192](VBA/0096.form.cls#L192) |
| Funnel subform / `bExportToShark_Click` | `Funnel` | `0, 0` | Value | `FileToExportToShark` [207](VBA/0096.form.cls#L207) |
| GTD new / `bGTD_Click` | `GTD` | `0, 0` | Value | `import_tax_percent` [71](VBA/0104.form.cls#L71) |
| GTD paym / `bAnaliz_Click` | `GTD` | `0, 0` | Value | `FileToExport_ved` [56](VBA/0107.form.cls#L56) |
| GTD paym2 / `bAnaliz_Click` | `GTD` | `0, 0` | Value | `FileToExport_ved` [48](VBA/0111.form.cls#L48) |
| Invoice / `bContract_Click` | `Invoice` | `0, 0` | Value | `ContractTemplate` [148](VBA/0124.form.cls#L148), `ContractTemplateYear` [151](VBA/0124.form.cls#L151) |
| Invoice / `bXL_Old_Click` | `Invoice` | `0, 0` | Value · старый обработчик | `FileToExport_ukr` [538](VBA/0124.form.cls#L538), `FileToExport_rus` [540](VBA/0124.form.cls#L540) |
| Invoice / `bXL_Click` | `Invoice` | `0, 0` | Value | `FileToExport_ukr` [658](VBA/0124.form.cls#L658), `FileToExport_rus` [660](VBA/0124.form.cls#L660) |
| Invoice / `companyid_AfterUpdate` | `Invoice` | `Me.companyid, 0` | Value | `sign_left_1` [755](VBA/0124.form.cls#L755), `position_left_1` [756](VBA/0124.form.cls#L756), `sign_left_2_ukr` [757](VBA/0124.form.cls#L757), `position_left_2_ukr` [758](VBA/0124.form.cls#L758), `sign_right_1` [760](VBA/0124.form.cls#L760), `position_right_1` [761](VBA/0124.form.cls#L761), `sign_right_2_ukr` [762](VBA/0124.form.cls#L762), `position_right_2_ukr` [763](VBA/0124.form.cls#L763) |
| Invoice / `langid_AfterUpdate` | `Invoice` | `0, 0` | Value | `Payment_terms_rus` [910](VBA/0124.form.cls#L910), `Delivery_terms_rus` [911](VBA/0124.form.cls#L911), `Payment_terms_ukr` [913](VBA/0124.form.cls#L913), `Delivery_terms_ukr` [914](VBA/0124.form.cls#L914) |
| Offer_CIP / `bContract_Click` | `Contract CIP` | `0, 0` | Value | `FromCompany` [131](VBA/0146.form.cls#L131), `caption_left_rus` [193](VBA/0146.form.cls#L193), `caption_right_rus` [194](VBA/0146.form.cls#L194), `caption_left_eng` [196](VBA/0146.form.cls#L196), `caption_right_eng` [197](VBA/0146.form.cls#L197), `caption_left_ukr` [199](VBA/0146.form.cls#L199), `caption_right_ukr` [200](VBA/0146.form.cls#L200) |
| Offer_CIP / `bContract_Click` | `Contract CIP` | `0, 0` | Value · комментарий | `header_text` [183](VBA/0146.form.cls#L183) |
| Offer_CIP / `bDDP_Click` | `Offer DDP` | `0, 0` | iParamValue | `inspector_work` [466](VBA/0146.form.cls#L466), `margin_ddp_proc` [469](VBA/0146.form.cls#L469), `pf_proc` [470](VBA/0146.form.cls#L470), `broker_proc` [471](VBA/0146.form.cls#L471), `send_usd` [472](VBA/0146.form.cls#L472), `send_inv_usd` [473](VBA/0146.form.cls#L473) |
| Offer_CIP / `bDDP_Click` | `GTD` | `0, 0` | Value | `import_tax_percent` [467](VBA/0146.form.cls#L467) |
| Offer_CIP / `bEcport_Click` | `Offer DDP ALSI rus` | `0, 0` | Value | `FileToExport` [502](VBA/0146.form.cls#L502) |
| Offer_CIP / `bEcport_Click` | `Offer DDP ALSI ukr` | `0, 0` | Value | `FileToExport` [504](VBA/0146.form.cls#L504) |
| Offer_CIP / `LoadDefaults` | `GR` | `0, 0` | Value | `Info 1` [1467](VBA/0146.form.cls#L1467), `Info 1 english` [1468](VBA/0146.form.cls#L1468), `Info 2` [1469](VBA/0146.form.cls#L1469), `Info 2 english` [1470](VBA/0146.form.cls#L1470), `Validity conditions` [1471](VBA/0146.form.cls#L1471), `Validity conditions english` [1472](VBA/0146.form.cls#L1472), `Delivery conditions` [1473](VBA/0146.form.cls#L1473), `Delivery conditions english` [1474](VBA/0146.form.cls#L1474), `Payment conditions` [1475](VBA/0146.form.cls#L1475), `Payment conditions english` [1476](VBA/0146.form.cls#L1476), `Quotation signature` [1487](VBA/0146.form.cls#L1487), `Signed by` [1488](VBA/0146.form.cls#L1488) |
| Offer_CIP / `LoadDefaults` | `Gr` | `0, 0` | Value · комментарий | `Quotation signature` [1478](VBA/0146.form.cls#L1478) |
| Offer_CIP_subform / `Form_Open` | `Offer CIP` | `0, 0` | Value | `Min sale K` [381](VBA/0151.form.cls#L381) |
| Offer_DDP / `bEcport_Click` | `Offer DDP ALSI rus` | `0, 0` | Value | `FileToExport` [107](VBA/0152.form.cls#L107) |
| Offer_DDP / `bEcport_Click` | `Offer DDP ALSI ukr` | `0, 0` | Value | `FileToExport` [109](VBA/0152.form.cls#L109) |
| Offer_DDP / `LoadDefaults` | `GR` | `0, 0` | Value | `Info 1` [1224](VBA/0152.form.cls#L1224), `Info 2` [1225](VBA/0152.form.cls#L1225), `Info 3` [1226](VBA/0152.form.cls#L1226), `Validity conditions` [1227](VBA/0152.form.cls#L1227), `Delivery conditions` [1228](VBA/0152.form.cls#L1228), `Payment conditions` [1229](VBA/0152.form.cls#L1229), `Quotation signature` [1237](VBA/0152.form.cls#L1237), `Signed by` [1238](VBA/0152.form.cls#L1238), `VAT` [1242](VBA/0152.form.cls#L1242) [1245](VBA/0152.form.cls#L1245), `Tax Procedure` [1243](VBA/0152.form.cls#L1243) [1246](VBA/0152.form.cls#L1246) |
| Offer_DDP / `LoadDefaults` | `Gr` | `0, 0` | Value · комментарий | `Quotation signature` [1232](VBA/0152.form.cls#L1232) |
| Offer_DDP_subform / `Form_Open` | `Offer DDP` | `0, 0` | Value | `Min sale K` [399](VBA/0159.form.cls#L399) |
| Offer_DDP2 / `bDDP_contract_Click` | `Contract DDP fields serv` | `Cnt!companyid, Cnt!langid` | listGroup | `вся группа` [188](VBA/0161.form.cls#L188) |
| Offer_DDP2 / `bDDP_contract_Click` | `Contract DDP fields` | `Cnt!companyid, Cnt!langid` | listGroup | `вся группа` [190](VBA/0161.form.cls#L190) |
| Offer_DDP2 / `bEcport_Click` | `Offer DDP2 ALSI rus` | `0, 0` | Value | `FileToExport` [380](VBA/0161.form.cls#L380) |
| Offer_DDP2 / `bEcport_Click` | `Offer DDP2 ALSI ukr` | `0, 0` | Value | `FileToExport` [382](VBA/0161.form.cls#L382) |
| Offer_DDP2 / `LoadDefaults` | `GR` | `0, 0` | Value | `Info 1` [1393](VBA/0161.form.cls#L1393), `Info 2` [1394](VBA/0161.form.cls#L1394), `Info 3` [1395](VBA/0161.form.cls#L1395), `Validity conditions` [1396](VBA/0161.form.cls#L1396), `Delivery conditions` [1397](VBA/0161.form.cls#L1397), `Payment conditions` [1398](VBA/0161.form.cls#L1398), `Quotation signature` [1405](VBA/0161.form.cls#L1405), `Signed by` [1406](VBA/0161.form.cls#L1406), `VAT` [1410](VBA/0161.form.cls#L1410) [1413](VBA/0161.form.cls#L1413), `Tax Procedure` [1411](VBA/0161.form.cls#L1411) [1414](VBA/0161.form.cls#L1414) |
| Offer_DDP3 / `bDDP_contract_Click` | `Contract DDP fields` | `Cnt!companyid, Cnt!langid` | listGroup | `вся группа` [187](VBA/0168.form.cls#L187) |
| Offer_DDP3 / `bEcport_Click` | `Offer DDP2 ALSI rus` | `0, 0` | Value | `FileToExport` [368](VBA/0168.form.cls#L368) |
| Offer_DDP3 / `bEcport_Click` | `Offer DDP2 ALSI ukr` | `0, 0` | Value | `FileToExport` [370](VBA/0168.form.cls#L370) |
| Offer_DDP3 / `LoadDefaults` | `GR` | `0, 0` | Value | `Info 1` [1361](VBA/0168.form.cls#L1361), `Info 2` [1362](VBA/0168.form.cls#L1362), `Info 3` [1363](VBA/0168.form.cls#L1363), `Validity conditions` [1364](VBA/0168.form.cls#L1364), `Delivery conditions` [1365](VBA/0168.form.cls#L1365), `Payment conditions` [1366](VBA/0168.form.cls#L1366), `Quotation signature` [1373](VBA/0168.form.cls#L1373), `Signed by` [1374](VBA/0168.form.cls#L1374), `VAT` [1378](VBA/0168.form.cls#L1378) [1381](VBA/0168.form.cls#L1381), `Tax Procedure` [1379](VBA/0168.form.cls#L1379) [1382](VBA/0168.form.cls#L1382) |
| Po / `bOLS_Click` | `Orders` | `0, 0` | Value · комментарий | `Agilent OLS` [184](VBA/0172.form.cls#L184) |
| Po / `bOR_Click` | `Price List` | `0, 0` | Value | `AgilentID` [327](VBA/0172.form.cls#L327) |
| Po / `bOR_Click` | `Orders` | `0, 0` | Value | `Agilent order` [328](VBA/0172.form.cls#L328), `Order` [330](VBA/0172.form.cls#L330) |
| Po / `bPrintOLS_Click` | `Orders` | `0, 0` | Value · комментарий | `Agilent OLS` [576](VBA/0172.form.cls#L576) |
| PO contracts conditions / `AddAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [58](VBA/0174.form.cls#L58) |
| PO contracts conditions / `EditAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [87](VBA/0174.form.cls#L87) |
| PO contracts DataPicker / `bOk_Click` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [19](VBA/0175.form.cls#L19) |
| PO contracts docs / `EditAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [86](VBA/0176.form.cls#L86) |
| Po contracts orders / `AddAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [106](VBA/0177.form.cls#L106), `Alarm_date_attestation` [118](VBA/0177.form.cls#L118) |
| Po contracts orders / `EditAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [149](VBA/0177.form.cls#L149), `Alarm_date_attestation` [152](VBA/0177.form.cls#L152) |
| Po contracts subform / `AddAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [99](VBA/0178.form.cls#L99) |
| Po contracts subform / `EditAlarm` | `Orders` | `0, 0` | Value | `Alarm_date_diff` [129](VBA/0178.form.cls#L129) |
| Po list / `bPayment_Click` | `Specifications` | `0, 0` | Value | `contract_no` [302](VBA/0179.form.cls#L302), `contract_date` [303](VBA/0179.form.cls#L303), `header1_text` [304](VBA/0179.form.cls#L304), `header1_textu` [305](VBA/0179.form.cls#L305), `header2_text` [306](VBA/0179.form.cls#L306), `header2_textu` [307](VBA/0179.form.cls#L307), `deliv_days1` [309](VBA/0179.form.cls#L309), `deliv_terms1` [310](VBA/0179.form.cls#L310), `deliv_terms1u` [311](VBA/0179.form.cls#L311), `paym_days1` [312](VBA/0179.form.cls#L312), `paym_terms1` [313](VBA/0179.form.cls#L313), `paym_terms1u` [314](VBA/0179.form.cls#L314), `deliv_days2` [316](VBA/0179.form.cls#L316), `deliv_terms2` [317](VBA/0179.form.cls#L317), `deliv_terms2u` [318](VBA/0179.form.cls#L318), `paym_days2` [319](VBA/0179.form.cls#L319), `paym_terms2` [320](VBA/0179.form.cls#L320), `paym_terms2u` [321](VBA/0179.form.cls#L321), `paym_days3` [322](VBA/0179.form.cls#L322), `paym_terms3` [323](VBA/0179.form.cls#L323), `paym_terms3u` [324](VBA/0179.form.cls#L324) |
| Po list / `Make_Specs` | `Invoice` | `0, 0` | Value | `default_unit` [462](VBA/0179.form.cls#L462) [571](VBA/0179.form.cls#L571) |
| price editor NET / `Form_Open` | `Price List` | `0, 0` | Value | `AgilentID` [393](VBA/0191.form.cls#L393) |
| Price import / `BackupAT` | `Price List` | `0, 0` | Value | `AgilentID` [14](VBA/0193.form.cls#L14) |
| Price import / `bCloseOldAT_Click` | `Price List` | `0, 0` | Value | `AgilentSP1` [40](VBA/0193.form.cls#L40) |
| Price import / `Form_Open` | `Price List` | `0, 0` | Value · комментарий | `AgilentID` [484](VBA/0193.form.cls#L484) |
| Price import / `ImportAT` | `Price List` | `0, 0` | Value | `AgilentUnknownPL` [616](VBA/0193.form.cls#L616) |
| Project editor QList / `sel_offerid_Click` | `Contract CIP` | `0, 0` | Value | `FromCompany` [69](VBA/0209.form.cls#L69) |
| Projects Menu / `bStatusChanges_Click` | `Funnel` | `0, 0` | Value | `FileStatusChange` [401](VBA/0218.form.cls#L401) |
| Request / `Form_Open` | `Order` | `1, 0` | Value | `ShipToDDP` [430](VBA/0219.form.cls#L430), `ShipToContactDDP` [431](VBA/0219.form.cls#L431) |
| Request / `CreateAddRequest` | `Order` | `1, 0` | Value | `ShipToDDP` [536](VBA/0219.form.cls#L536), `ShipToContactDDP` [537](VBA/0219.form.cls#L537) |
| Request add to invoice / `bBALI_Click` | `Invoice` | `0, 0` | Value | `default_unit` [99](VBA/0220.form.cls#L99) |
| Serv Calls Find / `bReport_Click` | `Service` | `0, 0` | Value | `Eval report` [115](VBA/0232.form.cls#L115) |
| Serv Calls Find / `bWorkReport_Click` | `Service` | `0, 0` | Value | `Service work report` [345](VBA/0232.form.cls#L345) |
| Serv Editor / `bTo_IR_Click` | `Service` | `Me.companyid, 0` | Value | `Installation report` [141](VBA/0234.form.cls#L141) |
| Spec / `bInvoice_Click` | `Invoice` | `RsBill!sold_toid, 0` | Value | `VWR` [83](VBA/0248.form.cls#L83) |
| Spec / `bInvoice_Click` | `Invoice` | `4, 0` | Value | `ShipToDDP` [85](VBA/0248.form.cls#L85), `sign_right_1` [86](VBA/0248.form.cls#L86), `position_right_1` [87](VBA/0248.form.cls#L87), `sign_right_2_ukr` [88](VBA/0248.form.cls#L88), `position_right_2_ukr` [89](VBA/0248.form.cls#L89) |
| Spec / `bInvoice_Click` | `Invoice` | `2, 0` | Value | `ShipToDDP` [91](VBA/0248.form.cls#L91) |
| Spec / `bInvoice_Click` | `Invoice` | `Rs!companyid, 0` | Value | `sign_right_1` [92](VBA/0248.form.cls#L92), `position_right_1` [93](VBA/0248.form.cls#L93), `sign_right_2_ukr` [94](VBA/0248.form.cls#L94), `position_right_2_ukr` [95](VBA/0248.form.cls#L95), `sign_left_1` [149](VBA/0248.form.cls#L149), `position_left_1` [150](VBA/0248.form.cls#L150), `sign_left_2_ukr` [151](VBA/0248.form.cls#L151), `position_left_2_ukr` [152](VBA/0248.form.cls#L152) |
| Spec / `bInvoice_Click` | `Invoice` | `0, 0` | Value | `Payment_terms_ukr` [111](VBA/0248.form.cls#L111), `Delivery_terms_ukr` [112](VBA/0248.form.cls#L112), `instrument_name` [118](VBA/0248.form.cls#L118), `instrument_name_trans` [120](VBA/0248.form.cls#L120), `default_unit` [123](VBA/0248.form.cls#L123), `AgilentContract_no` [133](VBA/0248.form.cls#L133), `AgilentContract_date` [134](VBA/0248.form.cls#L134), `YearContract_no_USD` [136](VBA/0248.form.cls#L136), `YearContract_date_USD` [137](VBA/0248.form.cls#L137), `YearContract_no_EUR` [139](VBA/0248.form.cls#L139), `YearContract_date_EUR` [140](VBA/0248.form.cls#L140), `sign_count` [155](VBA/0248.form.cls#L155) |
| Spec / `bInvoice_Click` | `Price List` | `0, 0` | Value | `AgilentID` [132](VBA/0248.form.cls#L132) |
| Spec / `bXL_Click` | `Specifications` | `0, 0` | Value | `FileToExport` [558](VBA/0248.form.cls#L558) |
| Suppliers paym sel spec / `bOk_Click` | `Price List` | `0, 0` | Value | `AgilentID` [21](VBA/0270.form.cls#L21) |
| Trip Editor / `bXL_Click` | `Trip` | `Me.companyid, 0` | Value | `FileToExport` [140](VBA/0274.form.cls#L140) |

Исходный MDB, код и данные PostgreSQL при анализе не менялись.

