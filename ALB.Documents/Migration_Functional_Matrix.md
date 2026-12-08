# Проектная функциональная матрица ALB

Сценарии ALB, решения Р01–Р26 и объём поставки. [Источники по старой ALBASE](../ALBASE_Inventory/Functional_Matrix.md) · [Общие правила](Migration_Scope.md) · [Решения Р01–Р26](Migration_Decisions.md)

**Первая поставка** включает проектные выгрузки и обмен с Shark по Р07, печатные формы КП, договора и счёта для всех нужных компаний и языков по Р19, командировки со справочниками и самостоятельный график инженеров по Р25. «Срок открыт» в таблицах означает, что функция входит в проектный объём, а номер её поставки в решениях не закреплён. Для смешанных сценариев указан объём подтверждённой части. [Итоги Р01–Р26](#решения-по-модулям) · [Открытые вопросы](#открытые-вопросы-и-проверки) · [Архив цен](#архив-цен-по-товару)

Для всех сценариев выпуска и повторной печати действует общее правило неизменности выпущенной версии. [Выпуск и повторная печать документов](Migration_Scope.md#выпуск-и-повторная-печать-документов)

## Матрица по модулям

### 1. Вход, пользователи, настройки и журнал

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Login Form](../ALBASE_Inventory/Login_Menu_Rights_Analysis.md#L5) | Войти и восстановить сеанс | Вход и профиль ALB.IdentityModel | [Р01](Migration_Decisions.md#р01) | Срок открыт |
| [Main menu](../ALBASE_Inventory/Login_Menu_Rights_Analysis.md#L20) | Открыть раздел | Навигация с проверками команд | [Р01](Migration_Decisions.md#р01) | Срок открыт |
| [Users List, Users Editor](../ALBASE_Inventory/Users_Editor_Analysis.md#L5) | Создать или изменить пользователя | Пользователи и профиль | [Р01](Migration_Decisions.md#р01) | Срок открыт |
| [Users Editor, Users password](../ALBASE_Inventory/Users_Editor_Analysis.md#L22) | Задать, сменить или сбросить пароль | Приглашение администратора, самостоятельное восстановление через подтверждённую почту, помощь администратора при потере доступа | [Р01](Migration_Decisions.md#р01) | Срок открыт |
| [Users Rights, Users Rights Add](../ALBASE_Inventory/Users_Editor_Analysis.md#L34) | Выдать, скопировать или отозвать права | Назначение ролей и прав. Администратор копирует рабочие роли и выбранные индивидуальные права | Согласовано (состав копирования) / [Р01](Migration_Decisions.md#р01) / [Р02](Migration_Decisions.md#р02) | Срок открыт |
| [albase_params](../ALBASE_Inventory/Albase_Params_Analysis.md#L5) | Просмотреть и изменить параметр | Редактор параметров с областями | [Р01](Migration_Decisions.md#р01) / [Р03](Migration_Decisions.md#р03) | Срок редактора открыт. Пересмотр политики отложен |
| [iParam](../ALBASE_Inventory/Albase_Params_Analysis.md#L17) | Разрешить ключ и группу, обновить значение из кода | Сервис настроек | [Р03](Migration_Decisions.md#р03) | Срок открыт |
| [UserLog, Log book](../ALBASE_Inventory/Log_Book_Analysis.md#L5) | Записать, открыть и прочитать аудит | Новый журнал изменений БД и действий пользователя. История остаётся в ALBASE | [Р02](Migration_Decisions.md#р02) | Срок открыт |
| [Continue в Projects Menu и Bookkeeper menu](../ALBASE_Inventory/Log_Book_Analysis.md#L47) | Продолжить работу с последним проектом | Continue work по последнему рабочему действию с проектом или его КП | [Р02](Migration_Decisions.md#р02) | Срок открыт |

### 2. Адреса, организации, контакты и подписки

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Client Address](../ALBASE_Inventory/Address_Functional_Matrix.md#L12) | Выбрать и найти адрес | Диалог адреса, части модели и поиска есть | [Р04](Migration_Decisions.md#р04) | Срок открыт |
| [Client Add Country, Region, City, Street](../ALBASE_Inventory/Address_Analysis.md#L30) | Создать или изменить адресный справочник | Справочники адресов и редакторы. Детали реализованного в адресной матрице | [Р04](Migration_Decisions.md#р04) | Срок открыт |
| [Client Editor, iAddress](Address_Data_Mapping.md#L28) | Собрать обычный и выбрать юридический адрес | Основной адрес с привязками для аналитики. Отдельный юридический адрес хранится текстом | [Р04](Migration_Decisions.md#р04) | Срок открыт |
| [Clients and Contacts Find, Clients List, Contacts List](../ALBASE_Inventory/Clients_And_Contacts_Analysis.md#L17) | Найти организацию или контакт и вернуть выбор | Единый поиск и выбор контрагента | Проектируется | Срок открыт |
| [Client Editor, Client documents](../ALBASE_Inventory/Clients_And_Contacts_Analysis.md#L25) | Создать или изменить организацию и документы | Организация и её документы | Проектируется | Срок открыт |
| [Client Editor, Clients List subform](../ALBASE_Inventory/Clients_And_Contacts_Analysis.md#L25) | Назначить и обработать проверку организации | Единая очередь проверок организаций с назначением всем действующим ответственным и сверкой при их смене | [Согласовано](Migration_Scope.md#проверка-организаций) | Срок открыт |
| [Client Contacts, Client Contacts new, Facts / Competitors / Complements](../ALBASE_Inventory/Clients_And_Contacts_Analysis.md#L36) | Вести контакт и связанные сведения | Контакт, сведения и связи | Проектируется | Срок открыт |
| [Contacts Events, Contacts Event Editor, Contacts Events List](../ALBASE_Inventory/Clients_And_Contacts_Analysis.md#L43) | Вести события, участников и выполнить массовый вывод | События и список участников | Проектируется | Срок открыт |
| [Competitors equipment, вариант 3](../ALBASE_Inventory/Competitors_Equipment_Analysis.md#L26) | Записать оборудование конкурента для клиента | Оборудование конкурентов клиента | [Р05](Migration_Decisions.md#р05) | Срок открыт |
| [Subscriptions, Subscribe Editor](../ALBASE_Inventory/Subscriptions_Analysis.md#L20) | Создать, изменить или отозвать подписку | Подписки и управление адресатами | [Р05](Migration_Decisions.md#р05) | Срок открыт |
| [CheckSubscriptions, связанные формы](../ALBASE_Inventory/Subscriptions_Analysis.md#L29) | Разослать событие клиентской подписки | Уведомления подписчиков | [Р05](Migration_Decisions.md#р05) | Срок открыт |

### 3. Проекты, воронка и коммерческие предложения

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Projects Menu, Project List](../ALBASE_Inventory/Projects_Menu_Analysis.md#L5) | Открыть общий/свой список и найти проект | Реестр проектов | [Р06](Migration_Decisions.md#р06) | Срок открыт |
| [Project Editor](../ALBASE_Inventory/Project_Editor_Analysis.md#L7) | Создать, скопировать или сохранить проект | Карточка проекта | Проектируется | Срок открыт |
| [Project Editor, Project check / check2, Project SAF/SR](../ALBASE_Inventory/Projects_Menu_Project_Level_Analysis.md#L56) | Просмотреть историю клиента и проектные затраты | Отдельное право на историю, сводка SAF/AE | [Р06](Migration_Decisions.md#р06) | Срок открыт |
| [Project Editor](../ALBASE_Inventory/Project_Editor_Analysis.md#L41) | Сменить владельца или статус | Карточка проекта, явная команда передачи | [Р06](Migration_Decisions.md#р06) | Срок открыт |
| [Project competitors, Projects market codes, типы клиентов, уровни и источники](../ALBASE_Inventory/Project_Reference_Data_Analysis.md#L5) | Вести классификацию проекта | Справочники проекта | [Р06](Migration_Decisions.md#р06) | Срок открыт |
| [Installed Select Eq Type, Installrd List EditEqTypes](../ALBASE_Inventory/Projects_Menu_Project_Level_Analysis.md#L50) | Выбрать или изменить тип оборудования проекта | Классификатор оборудования | [Р06](Migration_Decisions.md#р06) | Срок открыт |
| [Funnel, Funnel subform, Project Shark IDs](../ALBASE_Inventory/Projects_Menu_Project_Level_Analysis.md#L19) | Просмотреть и выгрузить воронку, обслужить Shark ID | Воронка, обмен и внешние ID | [Р07](Migration_Decisions.md#р07) | Первая |
| [Ag reports, Ag report edit, Funnel quarters](../ALBASE_Inventory/Projects_Menu_Project_Level_Analysis.md#L33) | Рассчитать прогноз Agilent и сохранить квартальный снимок | Прогноз и квартальные снимки | [Р07](Migration_Decisions.md#р07) | Первая |
| [Project editor QList, Offer_CIP/DDP1–3](../ALBASE_Inventory/Offer_Analysis.md#L5) | Создать DDP1–3 или открыть старое CIP | Редактор DDP и отдельный просмотр истории CIP | [Р08](Migration_Decisions.md#р08) | Срок открыт |
| [Offer_CIP/DDP и подформы](../ALBASE_Inventory/Offer_Analysis.md#L30) | Выполнить расчёт при подготовке DDP | Рабочие выборки DDP отдельно от истории CIP | [Р08](Migration_Decisions.md#р08) | Срок открыт |
| [Offer Import All, Pattern, Offer Import](../ALBASE_Inventory/Offer_Import_Patterns_Analysis.md#L5) | Заменить состав или добавить выбранные строки | Выбор шаблона и перенос состава КП | [Р08](Migration_Decisions.md#р08) | Срок открыт |
| [Offer_DDP2 complaints в DDP1–3](../ALBASE_Inventory/Offer_Complaints_Analysis.md#L5) | Записать замечание или претензию | Вкладка замечаний КП | [Р09](Migration_Decisions.md#р09) | Отложено |
| [Offer_CIP/DDP и отчёты](../ALBASE_Inventory/Offer_Analysis.md#L46) | Подтвердить, распечатать и выбрать КП в договор | Подтверждение и выпуск КП | [Р08](Migration_Decisions.md#р08) / [Р10](Migration_Decisions.md#р10) | Первая — печатная форма КП |
| [Project editor QList](../ALBASE_Inventory/Project_Editor_Analysis.md#L66) | Удалить черновик КП | Удаление черновика с подтверждением и историей | Согласовано / [Р01](Migration_Decisions.md#р01) | Срок открыт |

### 4. Договоры, заявки и закупки

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Contracts List, Offer_CIP/DDP, Contract](../ALBASE_Inventory/Contract_Analysis.md#L5) | Создать договор из КП или открыть существующий | Создание договора из DDP | [Р10](Migration_Decisions.md#р10) | Срок открыт |
| [Contract, Contract_details, Contract_grpups, Contract schet](../ALBASE_Inventory/Contract_Analysis.md#L26) | Вести договор, позиции, счета и связанные документы | Договор фиксируется при создании Request. После перехода доступна выписка счетов | [Р10](Migration_Decisions.md#р10) / [Р19](Migration_Decisions.md#р19) | Первая — формы договора и счёта |
| [Contract](../ALBASE_Inventory/Contract_Analysis.md#L48) | Выполнить брокерскую проверку и экспорт | Проверка по полномочиям и вывод договорных документов | [Р19](Migration_Decisions.md#р19) | Срок открыт |
| [Dogovor List, Dogovor](../ALBASE_Inventory/Dogovor_Analysis.md#L5) | Вести отдельный реестр и выбрать рамочный договор | Отдельный реестр Dogovor исключён из ALB | [Р10](Migration_Decisions.md#р10) | Исключено |
| [Contract → Request](../ALBASE_Inventory/Request_Analysis.md#L7) | Создать или открыть заявку по договору | Заявки по договору | [Р11](Migration_Decisions.md#р11) | Срок открыт |
| [Request list, Request, Request eq](../ALBASE_Inventory/Request_Analysis.md#L17) | Найти, открыть или создать заявку на склад | Реестр заявок и внутренние закупки | Согласовано / [Р01](Migration_Decisions.md#р01) | Срок открыт |
| [Request, Request subform](../ALBASE_Inventory/Request_Analysis.md#L24) | Сохранить или удалить заявку, править позиции | Карточка заявки и операции состава | [Р01](Migration_Decisions.md#р01) / [Р11](Migration_Decisions.md#р11) | Срок открыт |
| [Request и отчёты Request](../ALBASE_Inventory/Request_Analysis.md#L36) | Подтвердить, отменить подтверждение, выпустить заявку | Confirm или ConfirmLite с проверкой суммы CIP в валюте порога на дату подтверждения | [Р11](Migration_Decisions.md#р11) / [Р19](Migration_Decisions.md#р19) | Срок открыт |
| [Request add to invoice](../ALBASE_Inventory/Request_Analysis.md#L53) | Подобрать позицию заявки напрямую в Invoice | Подбор строк заявки для Invoice | Проектируется | Срок открыт |
| [PO Menu, po requests, Po](../ALBASE_Inventory/PO_Analysis.md#L5) | Разделить Request на PO и зарезервированную отгрузку | Очередь закупок и разбиение заявки | Согласовано | Срок открыт |
| [Po, PO subform, Po list](../ALBASE_Inventory/PO_Analysis.md#L16) | Отредактировать и оформить закупку у поставщика | PO и выпуск заказа поставщику | [Р19](Migration_Decisions.md#р19) | Срок открыт |
| [PO contracts и подформы](../ALBASE_Inventory/PO_Analysis.md#L29) | Контролировать сроки, готовность, условия, документы и аттестацию | Контроль выполнения заказа | [Р12](Migration_Decisions.md#р12) | Срок открыт |
| [Po, прямой маршрут со склада](../ALBASE_Inventory/PO_Analysis.md#L23) | Отгрузить зарезервированную часть | Переход на границе складского модуля | Согласовано | До границы Stock. Срок открыт |
| [PO, Request, Contract, Offer, серверные триггеры](../ALBASE_Inventory/PO_Analysis.md#L42) | Распространить уровень исходных документов | Правила статусов закупочной цепочки | Согласовано | Срок открыт |

### 5. Сверка поставки, спецификации, Invoice, ГТД и Delivery

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Po list → Bill, Bill subform](../ALBASE_Inventory/Bill_Analysis.md#L5) | Открыть Checkup Table и сверить поставщика | Сверка поставки | [Р13](Migration_Decisions.md#р13) | Срок открыт |
| [Bill subform, Bo](../ALBASE_Inventory/Bill_Analysis.md#L12) | Заменить артикул и вести непоставленные позиции | Сверка строк и Back orders | [Р13](Migration_Decisions.md#р13) | Срок открыт |
| [Bill](../ALBASE_Inventory/Bill_Analysis.md#L25) | Выпустить новый Invoice напрямую | Выпуск Invoice из Bill | [Р13](Migration_Decisions.md#р13) | Срок открыт |
| [Bill add to invoice, Bo](../ALBASE_Inventory/Bill_Analysis.md#L34) | Добавить к сохранённому Invoice | Добавление строк с единой фиксацией | [Р13](Migration_Decisions.md#р13) | Срок открыт |
| [Po list → Spec, Spec list](../ALBASE_Inventory/GTD_Analysis.md#L32) | Сформировать опциональную Spec из выбранных PO | Создание Spec из заказов | Согласовано | Срок открыт |
| [Spec, Spec groups, Spec bundles, Spec subform magic](../ALBASE_Inventory/GTD_Analysis.md#L42) | Вести группы, раскладку, печатность и цены | Карточка Spec и разбивка позиций | [Р14](Migration_Decisions.md#р14) | Срок открыт |
| [Spec, Spec invoices](../ALBASE_Inventory/GTD_Analysis.md#L63) | Выпустить один или несколько Invoice из Spec | Выпуск Invoice из выбранных строк Spec | [Р14](Migration_Decisions.md#р14) | Срок открыт |
| [Spec List](../ALBASE_Inventory/GTD_Analysis.md#L57) | Удалить Spec и обслужить связи | Логическое удаление Spec с правилами связанных документов | [Р14](Migration_Decisions.md#р14) | Срок открыт |
| [Invoice list, Invoice, Invoice subform](../ALBASE_Inventory/Invoice_Analysis.md#L13) | Найти, править, сохранить и удалить Invoice | Реестр и карточка Invoice | [Р01](Migration_Decisions.md#р01) / [Р15](Migration_Decisions.md#р15) | Срок открыт |
| [Invoice](../ALBASE_Inventory/Invoice_Analysis.md#L26) | Одобрить, сформировать документы и экспортировать | Выпуск и экспорт Invoice | [Р15](Migration_Decisions.md#р15) / [Р19](Migration_Decisions.md#р19) | Срок открыт |
| [GTD new, GTD list](../ALBASE_Inventory/GTD_Module_Analysis.md#L20) | Оформить новую ГТД или добавить Invoice | Очередь Invoice и оформление ГТД | [Р01](Migration_Decisions.md#р01) / [Р15](Migration_Decisions.md#р15) | Срок открыт |
| [GTD, GTD subform, GTD complects](../ALBASE_Inventory/GTD_Module_Analysis.md#L30) | Сохранить шапку, позиции, коды и таможенные суммы | Карточка ГТД | [Р16](Migration_Decisions.md#р16) | Срок открыт |
| [GTD invoices](../ALBASE_Inventory/GTD_Module_Analysis.md#L47) | Вернуть Invoice на доработку | Возврат Invoice на 6 с очисткой даты печати | [Р15](Migration_Decisions.md#р15) | Срок открыт |
| [GTD paym, GTD paym2, GTD paym details](../ALBASE_Inventory/GTD_Module_Analysis.md#L53) | Учесть расходы, распределить и записать себестоимость | Расходы ГТД и расчёт себестоимости | [Р16](Migration_Decisions.md#р16) | Срок открыт |
| [GTD, Delivery list](../ALBASE_Inventory/Delivery_Analysis.md#L7) | Передать ГТД в офис и поставить в очередь Delivery | Передача ГТД в приёмку | [Р17](Migration_Decisions.md#р17) | Срок открыт |
| [Delivery, Delivery list и детали](../ALBASE_Inventory/Delivery_Analysis.md#L23) | Ввести и сохранить фактические количества | Список и карточка приёмки | [Р01](Migration_Decisions.md#р01) / [Р17](Migration_Decisions.md#р17) | Срок открыт |
| [Delivery → Stock in](../ALBASE_Inventory/Delivery_Analysis.md#L33) | Провести приход или открыть имеющийся | Проведение приёмки | [Р17](Migration_Decisions.md#р17) | До границы Stock. Срок открыт |
| [Delivery / недопоставка](../ALBASE_Inventory/Delivery_Analysis.md#L46) | Создать внутреннюю заявку по расхождению | Дозаказ по результату приёмки | [Р17](Migration_Decisions.md#р17) | Срок открыт |
| [Delivery / излишек](../ALBASE_Inventory/Delivery_Analysis.md#L46) | Оприходовать количество сверх Invoice | Учёт расхождений приёмки | [Р17](Migration_Decisions.md#р17) | Срок открыт |
| [GTD → Invoice → Bill → PO → Request → Contract → Offer](../ALBASE_Inventory/Delivery_Analysis.md#L69) | Распространить проведение и обратные уровни | Серверный каскад и проверки переходов | Согласовано / [Р17](Migration_Decisions.md#р17) | Срок открыт |

### 6. Прайс-лист, поставщики, таможенные коды, единицы и курсы

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Price import / Agilent Price-Surfer](../ALBASE_Inventory/Price_List_Analysis.md#L7) | Загрузить основной прайс CPL и ICB | Импорт каталога | [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Price import / остальные загрузки](../ALBASE_Inventory/Price_List_Analysis.md#L16) | Импортировать из Excel и специальных источников | Профили импорта | [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Price import / контроль прайса](../ALBASE_Inventory/Price_List_Analysis.md#L31) | Сделать снимок, сравнить, закрыть старые позиции | Архив SQLite на отдельном NVMe, резервирование каждого снимка, поиск цен по товару, сравнение и массовое закрытие | [Р20](Migration_Decisions.md#р20) · [Замеры](Price_History_SQLite_PostgreSQL_Benchmark.md) | Срок открыт |
| [pl_groups / NET / DDP / Bundle](../ALBASE_Inventory/Price_List_Analysis.md#L43) | Вести группы, товары, описания и комплект | Каталог товаров и конструктор комплектов | [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [NET / Price list control](../ALBASE_Inventory/Price_List_Analysis.md#L62) | Назначить и подтвердить проверку брокера | Очередь проверки товаров | [Р12](Migration_Decisions.md#р12) / [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Каталог в связанных модулях](../ALBASE_Inventory/Price_List_Analysis.md#L86) | Получить цену или справочные сведения о товаре | Общий каталог и снимки данных документов | [Р08](Migration_Decisions.md#р08) / [Р19](Migration_Decisions.md#р19) / [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Suppliers](../ALBASE_Inventory/Suppliers_Analysis.md#L5) | Создать и изменить поставщика и условия | Справочник поставщиков | [Р01](Migration_Decisions.md#р01) / [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Tax codes](../ALBASE_Inventory/Tax_Codes_Analysis.md#L5) | Вести код ТН ВЭД и ставку | Справочник таможенных кодов | [Р01](Migration_Decisions.md#р01) / [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Units / Units editor](../ALBASE_Inventory/Units_Analysis.md#L5) | Вести единицы и перевод названий | Справочник единиц | [Р01](Migration_Decisions.md#р01) / [Р20](Migration_Decisions.md#р20) | Срок открыт |
| [Rates / список курсов](../ALBASE_Inventory/Rates_Analysis.md#L5) | Ввести и изменить курс на дату | Справочник курсов | [Р01](Migration_Decisions.md#р01) / [Р21](Migration_Decisions.md#р21) | Срок открыт |
| [iRate](../ALBASE_Inventory/Rates_Analysis.md#L22) | Выбрать курс для расчёта или пересчитать валюту | Сервис выбора курса | [Р21](Migration_Decisions.md#р21) | Срок открыт |

### 7. Будильники и фоновая обработка

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Alarm List / Alarm](../ALBASE_Inventory/Alarm_List_Analysis.md#L5) | Видеть назначенное, открыть источник и поставить личное напоминание | Мои будильники и навигация | [Р01](Migration_Decisions.md#р01) / [Р12](Migration_Decisions.md#р12) | Срок открыт |
| [Project Editor / Alarm List](../ALBASE_Inventory/Alarm_List_Analysis.md#L19) | Назначить и закрыть напоминания проекта | Напоминания по проектам | [Р05](Migration_Decisions.md#р05) / [Р12](Migration_Decisions.md#р12) | Срок открыт |
| [Contract / Request / PO / Serv Call](../ALBASE_Inventory/Alarm_List_Analysis.md#L32) | Произвести операционные напоминания | Маршрутизация операционных задач | [Р05](Migration_Decisions.md#р05) / [Р12](Migration_Decisions.md#р12) | Срок открыт |
| [Client Editor / ALBASE_service](../ALBASE_Inventory/ALBASE_Service_Analysis.md#L31) | Назначить проверку организации и согласовать открытые задачи | Единая очередь проверок организаций с назначением всем действующим ответственным и сверкой при их смене | [Согласовано](Migration_Scope.md#проверка-организаций) / [Р12](Migration_Decisions.md#р12) | Срок открыт |
| [ALBASE_service / статусы](../ALBASE_Inventory/ALBASE_Service_Analysis.md#L11) | Пересчитать состояния проекта, в том числе по гарантии/просрочке | Фоновые правила статуса и истории | Правила Active, Frozen и гарантии / [Р06](Migration_Decisions.md#р06) / [Р12](Migration_Decisions.md#р12) / [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [ALBASE_service / актуальность КП](../ALBASE_Inventory/ALBASE_Service_Analysis.md#L25) | Скорректировать признак последнего КП | Правило актуальности КП | Согласовано | Срок открыт |

### 8. Сервис, CSO и регистры оборудования

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Serv Calls Find / Serv Calls](../ALBASE_Inventory/Serv_Call_Editor_Analysis.md#L5) | Найти, открыть и архивировать обращение | Реестр обращений с логическим удалением | [Р01](Migration_Decisions.md#р01) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [Serv Call Editor](../ALBASE_Inventory/Serv_Call_Editor_Analysis.md#L12) | Создать и редактировать обращение | Карточка сервисного обращения | [Р01](Migration_Decisions.md#р01) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [Serv Call events / «Проблема»](../ALBASE_Inventory/Serv_Call_Editor_Analysis.md#L24) | Сохранить историю, действия и персональные напоминания | События обращения | [Р05](Migration_Decisions.md#р05) / [Р12](Migration_Decisions.md#р12) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [Serv Call Editor / закрытие и отчёты](../ALBASE_Inventory/Serv_Call_Editor_Analysis.md#L43) | Закрыть обращение и вывести сервисные данные | Закрытие обращения и отчётность сервиса | [Р01](Migration_Decisions.md#р01) / [Р05](Migration_Decisions.md#р05) / [Р19](Migration_Decisions.md#р19) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [CSO Editor / шапка, инженеры, визиты](../ALBASE_Inventory/CSO_Editor_Analysis.md#L5) | Создать документ работ по обращению и вести исполнение | Карточка и состав работ CSO | [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [CSO Editor / Excel](../ALBASE_Inventory/CSO_Editor_Analysis.md#L39) | Напечатать CSO или импортировать результат из Excel | Вывод и приём данных CSO | [Р19](Migration_Decisions.md#р19) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [CSO Editor / защита и возврат](../ALBASE_Inventory/CSO_Editor_Analysis.md#L55) | Заблокировать CSO и передать результат в обращение | Защита CSO и возврат результата | [Р05](Migration_Decisions.md#р05) / [Р23](Migration_Decisions.md#р23) | Срок открыт |
| [Serv find / Serv List / Serv Editor](../ALBASE_Inventory/Serv_Editor_Analysis.md#L5) | Найти и создать установку, заполнить из договора | Реестр сервисных установок | [Р01](Migration_Decisions.md#р01) / [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [Serv Editor / состав, модернизация и типы](../ALBASE_Inventory/Serv_Editor_Analysis.md#L23) | Вести оборудование и связи установок | Компоненты, классификатор и связи оборудования | [Р01](Migration_Decisions.md#р01) / [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [Serv Editor / гарантия и история](../ALBASE_Inventory/Serv_Editor_Analysis.md#L41) | Вести гарантию, пользователей и обращения прибора | Гарантия, пользователи и история сервисной установки | [Р19](Migration_Decisions.md#р19) / [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [Install Base find / Installed List / Install Base Editor](../ALBASE_Inventory/Install_Base_Editor_Analysis.md#L5) | Найти и вести карточку исторического реестра | Исторический Install Base с самостоятельным составом | [Р01](Migration_Decisions.md#р01) / [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [Install Base Editor / состав и гарантия](../ALBASE_Inventory/Install_Base_Editor_Analysis.md#L25) | Сохранить компоненты, классификацию и статус | Исторический состав и гарантия установок | [Р22](Migration_Decisions.md#р22) | Срок открыт |
| [Sold equipment](../ALBASE_Inventory/Sold_Equipment_Analysis.md#L5) | Найти исторические примеры цены и описания | Экран Sold equipment и переходы из КП отложены | [Р26](Migration_Decisions.md#р26) | Отложено |

### 9. Командировки, ISO, бухгалтерский учёт и вывод

| Сценарий и источник | Действие | Экран или сервис ALB | Согласование | Поставка |
| --- | --- | --- | --- | --- |
| [Trips Find / Trips List / Trip Editor](../ALBASE_Inventory/Trips_Analysis.md#L5) | Найти, оформить и удалить командировку | Командировки и справочники | [Р01](Migration_Decisions.md#р01) / [Р19](Migration_Decisions.md#р19) / [Р25](Migration_Decisions.md#р25) | Первая |
| [Trips Find / Grafik](../ALBASE_Inventory/Trips_Analysis.md#L14) | Смотреть и вести график работы инженеров | Рабочий график инженеров | [Р01](Migration_Decisions.md#р01) / [Р25](Migration_Decisions.md#р25) | Первая |
| [ISO docs list / ISO docs list old](../ALBASE_Inventory/ISO_Documents_Analysis.md#L5) | Найти и открыть документ СМК | Чтение документов СМК | [Р24](Migration_Decisions.md#р24) | Отложено |
| [ISO Editor / ISO Folders](../ALBASE_Inventory/ISO_Documents_Analysis.md#L10) | Вести документы, версии и ознакомление | Реестр версий и ознакомления | [Р01](Migration_Decisions.md#р01) / [Р12](Migration_Decisions.md#р12) / [Р24](Migration_Decisions.md#р24) | Отложено |
| [Bookkeeper menu / Project Card](../ALBASE_Inventory/Bookkeeper_Project_Card_Analysis.md#L5) | Открыть финансовую карточку договора и проекта | Финансовая карточка проекта | [Р01](Migration_Decisions.md#р01) / [Р02](Migration_Decisions.md#р02) / [Р18](Migration_Decisions.md#р18) / [Р21](Migration_Decisions.md#р21) | Срок открыт |
| [Suppliers paym / редактор](../ALBASE_Inventory/Suppliers_Payments_Analysis.md#L5) | Вести платёж или предоплату по Invoice или Spec | Оплаты поставщикам и сверка распределения | [Р14](Migration_Decisions.md#р14) / [Р16](Migration_Decisions.md#р16) / [Р18](Migration_Decisions.md#р18) | Срок открыт |
| [Signatures / шаблоны документов](../ALBASE_Inventory/Signatures_Analysis.md#L5) | Администрировать изображения и подставлять подписи | Правила подписания и защищённое хранилище образцов | [Р01](Migration_Decisions.md#р01) / [Р19](Migration_Decisions.md#р19) | Срок открыт |
| [Банк / поля счёта для выставления документов](../ALBASE_Inventory/Bank_Account_Details.md#L3) | Определить источник полей для расчётных документов | Источник данных для выставления счетов | Согласовано (справочник) / Отложено (банковские операции) | Поля счёта — для первой печатной формы. Банковские операции отложены |
| [Отчёты Access, Excel, Word и XML](../ALBASE_Inventory/Reports/Reports_Inventory.md#L1) | Зафиксировать выходы и эффекты формирования документов | Сначала КП, договор и счёт. Единая форма на одном или двух языках рассматривается при проектировании | [Р15](Migration_Decisions.md#р15) / [Р19](Migration_Decisions.md#р19) | Первая — КП, договор, счёт и выходы Р07. Очерёдность остальных открыта |

## Решения по модулям

Вопросы бизнес-логики с пометкой «не обсуждали» в реестре решений следуют правилам старой ALBASE. Приоритет имеют согласованные изменения ALB. Для правил Р12–Р26 пометка и её границы указаны в соответствующем решении.

| Решение | Модуль | Принято для ALB |
| --- | --- | --- |
| [Р01](Migration_Decisions.md#р01) | Учётные записи и права | Роли по обязанностям плюс индивидуальные права. Администратор приглашает пользователей, управляет ролями и настройками, просматривает рабочие модули. Рабочие операции требуют полномочий с учётом согласованных исключений. Root имеет все права. При замене сотрудника копируются рабочие роли и выбранные индивидуальные права. |
| [Р02](Migration_Decisions.md#р02) | Аудит и Continue work | Старый журнал остаётся в ALBASE. В ALB отдельно регистрируются изменения БД и значимые действия пользователя. На просмотр требуется отдельное право, в том числе администратору. Предусмотрена выгрузка с усечением по дате. Continue work возвращает к проекту по последнему рабочему действию с ним или его КП. |
| [Р03](Migration_Decisions.md#р03) | Настройки | Запись компании приоритетна, включая пустое значение. Администратор меняет значения и области известных ключей, Root управляет каталогом ключей. Дальнейший пересмотр политики отложен. |
| [Р04](Migration_Decisions.md#р04) | Адреса | Основной источник — текст. Регион необязателен. Привязки хранятся для основного адреса, юридический адрес можно собрать и исправить как текст. Конфликт привязок блокирует сохранение, повтор индекса даёт предупреждение. При формировании адреса на заданном языке перевод обязателен. |
| [Р05](Migration_Decisions.md#р05) | Подписки и конкуренты | Восемь типов событий. Открытое уведомление обновляется по получателю, типу и объекту. После закрытия создаётся новое. Назначать другим может администратор или пользователь с отдельным правом. В независимой матрице конкурентов переносятся количества и текст, итоги пересчитываются. |
| [Р06](Migration_Decisions.md#р06) | Проекты | Свои и чужие проекты, история, передача и смена статуса разграничены правами. Сохраняются SAF/AE, основной справочник рыночных кодов и согласованные переходы службы. Для Active с DDP и просроченной ожидаемой датой максимум fix ≤ 3 даёт Frozen, 4–7 даёт Order, выше 7 — Closed. Ручная смена статуса не останавливает автоматику. |
| [Р07](Migration_Decisions.md#р07) | Проектные выгрузки | Первая поставка. Excel для списка проектов, воронки, истории статусов, прогноза Agilent по PL и квартальных снимков. Обмен с Shark и сопоставление ID. Отметка только после создания файла по вошедшим в него проектам. Снимок формирует администратор или сотрудник с правом пересчёта прогноза. |
| [Р08](Migration_Decisions.md#р08) | КП | Новые КП — DDP1–3, старые CIP доступны для просмотра. Рабочим спискам и отчётам DDP требуется прямой запрос без UNION с CIP. Только товары из прайса. Состав заменяется целиком либо дополняется выбранными строками. Обновление цен, даты и курсов зависит от варианта DDP по Р08. Выпущенная версия неизменна. |
| [Р09](Migration_Decisions.md#р09) | Рекламации в КП | Отложены до появления рабочей потребности. |
| [Р10](Migration_Decisions.md#р10) | Договоры | После создания связанной заявки договор закрывается по fix, в Contracts остаётся выписка счетов. Подтверждение проходит в Request. Отдельный реестр Dogovor исключён. |
| [Р11](Migration_Decisions.md#р11) | Заявки | Confirm действует без лимита. Для ConfirmLite сумма CIP каждой строки переводится в валюту настроенного порога по курсу на дату подтверждения. При повторном подтверждении проверка выполняется заново. Возврат напечатанной заявки на исправление без дополнительного права. Дополнить черновик могут автор, администратор и обладатель права редактировать чужие заявки. |
| [Р12](Migration_Decisions.md#р12) | Будильники | Для готовности PO от ack_date отсчитываются назад пять дней плюс настроенный интервал. Для поставки по договору — один интервал до срока. Аттестация, документы, закрытие и перенос напоминаний следуют сценарию источника. Проверка организации общая, с переназначением всем действующим ответственным. |
| [Р13](Migration_Decisions.md#р13) | Bill и BO | При наличии строк для выпуска Invoice обязателен ненулевой Total NET. Расхождение со сверенным итогом показывается и допускает выпуск. BO сохраняет связь первичного и последующего включения в Invoice. |
| [Р14](Migration_Decisions.md#р14) | Spec | Опциональная спецификация по Bill одного или нескольких PO. Часть X или Y делится на Invoice выбором строк. Обычная строка ограничивается одним включением, BO — двумя. Действуют согласованные правила логического удаления и сохранения выпущенных документов. |
| [Р15](Migration_Decisions.md#р15) | Invoice | В ГТД отбираются Invoice с fix=6 и заполненной printed_date. Дату могут поставить печать Proforma/Spec и рабочая выгрузка Excel из карточки. Отметка approved для отбора не требуется. Возврат из ГТД очищает дату и возвращает Invoice на 6. |
| [Р16](Migration_Decisions.md#р16) | ГТД | Расходы распределяются по стоимости CIP всех или выбранных строк с учётом округления. Расчёт ВЭД учитывает предоплаты, себестоимость сохраняется по позициям для приёмки. |
| [Р17](Migration_Decisions.md#р17) | Delivery | Приход ставит конкретный Invoice на 9. Белое количество равно количеству Invoice, излишек факта учитывается отдельно. Недостача относительно Invoice запускает внутренний Request, строки дозаказа определяются по разнице заказа и факта. При нескольких PO общая заявка наследует уровень изменившейся части. |
| [Р18](Migration_Decisions.md#р18) | Финансовая карточка | Платежи клиента, счета и оплаты поставщиков, конвертации, SAF и прочие расходы с итогами по договору. Отдельная оплата относится к Invoice или Spec. Возможны частичное распределение и нераспределённая сумма. Предоплаты используются в ВЭД. |
| [Р19](Migration_Decisions.md#р19) | Печать | Первыми готовятся КП, договор и счёт для всех нужных компаний и языков. Для каждого отчёта рассматривается универсальная одноязычная и двуязычная форма с подстановкой данных и ресурсов. Повторный выпуск той же версии воспроизводит первый экземпляр, включая язык, подписи и оформление. |
| [Р20](Migration_Decisions.md#р20) | Прайс-лист | Сохраняются профили импорта, снимки цен, сравнение и брокерская проверка. Брокер определяется по поставщику с общим назначением для поставщика 0. Для проверки используется CanCheck. Текущий прайс хранится в основной БД, история цен — в SQLite на отдельном NVMe. Каждый новый снимок резервируется отдельно. |
| [Р21](Migration_Decisions.md#р21) | Курсы | Курс к UAH на дату операции, затем последний доступный к этой дате, при отсутствии истории — 1. Для кросс-курса обе стороны выбираются самостоятельно. Дата и фиксация значений зависят от сценария документа. |
| [Р22](Migration_Decisions.md#р22) | Установленное оборудование | Serv ведёт сервисную историю, Install Base хранит независимый состав. Совпадение ID не объединяет установки. Служба проверяет warr_end по каждой установке, без дней продления. Сервисные сценарии сохраняют собственный расчёт гарантии. |
| [Р23](Migration_Decisions.md#р23) | Сервис и CSO | Для ручного закрытия обращения достаточно даты, CSO необязателен. Защитой CSO управляет close_CSO. Сохранённый CSO передаёт в обращение номер, ID, время, описание работ и дату закрытия. Excel-шаблон вмещает пять визитов. |
| [Р24](Migration_Decisions.md#р24) | Документы СМК | Весь модуль отложен до следующей поставки, включая просмотр файлов, версии, ознакомление и связанные назначения. |
| [Р25](Migration_Decisions.md#р25) | Командировки и график | Первая поставка. Командировки со справочниками и самостоятельный график инженеров. Поездка автоматически не меняет смены. Редактирование графика — право 42 старой модели. |
| [Р26](Migration_Decisions.md#р26) | Проданное оборудование | Экран Sold equipment и вызовы из КП отложены. В редакторах CIP и DDP1–3 команды открытия отключены. |

## Архив цен по товару

**Решение Р20.** Текущий каталог и цены остаются в основной БД ALB. Архив снимков хранится в SQLite на отдельном NVMe. Каждый новый снимок резервируется отдельно на независимом носителе. В карточке товара можно посмотреть прежние базовые и специальные цены и найти цену в конкретном снимке. История ALBASE содержит 237 снимков для 14 поставщиков. Для восьми сочетаний поставщика и дня есть повторные снимки, поэтому сохраняются ID и дата снимка, а также исходная дата цены. [Р20](Migration_Decisions.md#р20) · [Состав и объём снимков](../ALBASE_Inventory/Price_List_Analysis.md#L108)

**Доступ к архиву.** В проектной схеме карточка товара обращается к сервису одним запросом за период или за последними ценами. Режим WAL поддерживает параллельное чтение с одной фоновой записью. [SQLite WAL](https://www.sqlite.org/wal.html)

| Операция | Как обеспечить быстрый и воспроизводимый результат |
| --- | --- |
| История выбранного товара | Хранить короткие строки в таблице `WITHOUT ROWID` с составным ключом «поставщик, идентификатор артикула в архиве, дата снимка, ID снимка, ID исходной строки». Ключ хранит историю одного артикула рядом в B-дереве. Базовая и специальная цены и исходная дата цены лежат в той же строке. Последние N записей читаются обратным проходом по диапазону ключей. Словарь архивных артикулов хранит исходный код, включая коды, исчезнувшие из рабочего каталога. [Организация таблицы SQLite](https://www.sqlite.org/withoutrowid.html) · [Поиск и сортировка по индексу](https://www.sqlite.org/queryplanner.html) |
| Цена в снимке на выбранную дату | Сначала найти последний опубликованный снимок поставщика до конца заданного дня по индексу «поставщик, дата снимка, ID снимка». Внутри дня для старых копий использовать ID как явный порядок, пользователь также может выбрать конкретную копию. Затем найти товар по полному префиксу ключа. Если в этом снимке товара нет, показать отсутствие. Для прежнего списка по дате самой цены сортируются лишь найденные строки одного товара. |
| Запись и восстановление | При создании снимка читать согласованное состояние прайса поставщика. Каждую копию сохранять как отдельный неизменяемый сжатый файл с шапкой, строками, контрольной суммой и числом записей на другом носителе. Из него транзакционно загружать поисковую таблицу. Публиковать только проверенную копию, повтор загрузки распознавать по ID снимка. Там, где импорт требует предварительного снимка, разрешать импорт после его публикации. Незавершённую загрузку можно повторить из сохранённого файла. |
| Резервирование | Основной PostgreSQL резервируется без таблиц истории. Для архива в независимое резервное хранилище передаётся каждый новый неизменяемый файл со своим описанием. Индекс SQLite восстанавливается из этих файлов. Периодическая согласованная копия готового индекса может сократить время восстановления. [SQLite Online Backup API](https://www.sqlite.org/backup.html) |

**Результаты замеров.** На полной копии из 26 799 264 строк при четырёх читателях и одновременной загрузке снимка из 262 775 строк p95 поиска цены на дату составил 0,0163 мс в SQLite и 0,2039 мс в PostgreSQL. Измерено время локального запроса до получения результата клиентом. [Методика, размер архивов и восстановление](Price_History_SQLite_PostgreSQL_Benchmark.md)

## Открытые вопросы и проверки

| Область | Что остаётся определить или проверить |
| --- | --- |
| Объём поставки | Для строк «Срок открыт» определить, какие модули нужны целиком в первой поставке, а какие нужны лишь для подготовки первых документов. Для печати уточнить конкретный перечень компаний, языков и шаблонов и порядок следующих выходов. [Р07](Migration_Decisions.md#р07) · [Р19](Migration_Decisions.md#р19) |
| Права, аудит и настройки | Состав рабочих ролей по операциям, формат выгрузки журнала и усечения по дате. Отдельный пересмотр политики параметров. [Р01](Migration_Decisions.md#р01) · [Р02](Migration_Decisions.md#р02) · [Р03](Migration_Decisions.md#р03) |
| Проекты, КП и договоры | После отмены одного КП остаётся вопрос остальных DDP при fix=99. Подобрать схему хранения DDP и истории CIP и проверить запросы без UNION. Определить числовой уровень блокировки Contract при создании Request. [Р06](Migration_Decisions.md#р06) · [Р08](Migration_Decisions.md#р08) · [Р10](Migration_Decisions.md#р10) |
| ВЭД, поставки и оплаты | Получить рабочую книгу ВЭД для проверки формул и ручных корректировок. На рабочих примерах сверить BO и обратные ссылки Bill/Spec/Invoice, отмену и повтор приёмки, параллельное проведение и смену источника оплаты. Это проверки реализации действующих правил. [Р13](Migration_Decisions.md#р13) · [Р16](Migration_Decisions.md#р16) · [Проверки при приёмке](Migration_Decisions.md#проверки-при-проектировании-и-приёмке) |
| Архив цен | Уточнить допустимые задержки поиска в карточке ALB и восстановления архива, срок хранения и привязку истории к товару при переименовании или повторном использовании артикула. При переносе сохранить исходные ID, даты и значения старых снимков. |
| Исторические маршруты | Проверить достижимость альтернативных форм и источников, в том числе старого Install Base и прямого подбора Request в Invoice. Для СМК выбор экранов и хранения отложен вместе с модулем. [Проверки проектирования](Migration_Decisions.md#проверки-при-проектировании-и-приёмке) |

**Исключения.** Реестр Dogovor и справочник Projects market codes 2020 исключены. Исторический market_code хранится исходным текстом. Для Acc, Stock и Bug Report действуют границы плана, включая передачу прихода в Stock. По банку нужны только поля для выставления счетов. Банковские операции и разбор bOrder, его дубля и bLogTable отложены. К рекламациям КП возвращаемся при рабочей потребности. [Общие границы переноса](Migration_Scope.md#границы-переноса-и-обследования)
