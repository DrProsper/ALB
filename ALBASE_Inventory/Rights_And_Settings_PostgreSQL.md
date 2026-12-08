# ALBASE — сверка справочников с PostgreSQL

Снимок на 4 декабря 2026 года. Источник — albase на 127.0.0.1:5432, транзакция REPEATABLE READ READ ONLY. Имена пользователей и произвольные значения настроек не включены. Количество назначений учитывает явные строки users_rights, включая повторы. [Использование справочников в Access](Rights_And_Settings_Analysis.md)

Всего 13 модулей, 43 прав, 361 строк назначений у 32 пользователей и 336 строк настроек. Повторяются 9 пары «пользователь + право». Назначений с отсутствующим определением права — 0.

## Подтверждённые ссылки из кода

- ID 1 — Projects / Add. Список владельцев Projects Menu требует явного назначения этого права активному пользователю. [Источник CEList](Forms/0218.txt#L1113)
- ID 37 — Installed / Service engineer. Явное назначение используют списки сервисных инженеров. [SQL выбора инженеров](Queries/0131.sql), [SQL редактора установки](Queries/0326.sql)
- Contract CIP / FromCompany — общая настройка с компанией и языком 0, значение 2. [Проверка в списке предложений](VBA/0209.form.cls#L62)
- Funnel / FileStatusChange — одна непустая общая настройка с компанией и языком 0. [Использование в экспорте](VBA/0218.form.cls#L401)

## Модули

| ID | Модуль | В списке назначения |
| ---: | --- | --- |
| 1 | Projects | True |
| 2 | Quotations | True |
| 3 | Customers | True |
| 4 | Orders | True |
| 5 | GTD | True |
| 6 | Installed | True |
| 7 | Stock | True |
| 8 | Price list | True |
| 11 | Bookkeeping | True |
| 14 | Administration | True |
| 25 | Order form | True |
| 39 | Service | True |
| 40 | ISO documents | True |

## Права

| ID | ID модуля | Модуль | Имя в коде | Название | Явных назначений |
| ---: | ---: | --- | --- | --- | ---: |
| 1 | 1 | Projects | Add | Создание | 15 |
| 3 | 1 | Projects | Edit | Исправление | 15 |
| 4 | 14 | Administration | Admin | Администрирование | 7 |
| 5 | 2 | Quotations | MakeDDPContract | Создание DDP контрактов без печати КП | 4 |
| 6 | 1 | Projects | ExportToShark | Экспорт в Шарк | 2 |
| 7 | 1 | Projects | Have not historical projects | Выводить в историю проектов С&S | 13 |
| 8 | 1 | Projects | Not export to funnel | Не экспортировать проекты в Шарк (Excel) | 5 |
| 9 | 2 | Quotations | Need approval | "Не требуется подтверждение для печати КП | 14 |
| 10 | 2 | Quotations | Can approve | Может подтверждатьфиксацию КП | 5 |
| 11 | 11 | Bookkeeping | Edit | Работа с модулем Bookkeeping | 6 |
| 12 | 1 | Projects | View | Просмотр по кнопке ALL | 22 |
| 13 | 25 | Order form | Confirm | Подтверждение заявки на заказ | 8 |
| 14 | 25 | Order form | ConfirmLite | Подтверждение заявки на заказ < $5000 | 4 |
| 15 | 1 | Projects | My funnel | Вход в My funnel | 21 |
| 16 | 1 | Projects | My funnel all | Вход в My funnel любого пользователя | 10 |
| 17 | 1 | Projects | My funnel XL | Вывод My funnel в XL | 11 |
| 18 | 1 | Projects | Clear ExportToShark | Нажимать кнопку "Clear all export to shark flags" | 1 |
| 19 | 1 | Projects | ViewAll | Просмотр списка любых (не своих) проектов | 16 |
| 21 | 3 | Customers | Export | Кнопки Export/Print labels в событиях | 10 |
| 22 | 3 | Customers | Export to Shark | Кнопка Shark в событиях | 3 |
| 23 | 6 | Installed | Export | Кнопки Export в списке установленного оборудования | 9 |
| 24 | 4 | Orders | Edit | Манипуляции с заказами и инвойсами | 13 |
| 25 | 25 | Order form | View | Просмотр списка заявок на заказ и создание новых | 26 |
| 26 | 25 | Order form | View all | Просмотр списка чужих заявок на заказ | 19 |
| 27 | 25 | Order form | Delete | Удаление заявок | 21 |
| 28 | 8 | Price list | Suppliers | Исправление справочника поставщиков | 9 |
| 29 | 1 | Projects | Broker check | Подтверждать брокерскую проверку контракта | 7 |
| 30 | 14 | Administration | Logbook | Доступ к журналу операций | 2 |
| 31 | 3 | Customers | Checked | Блокировать организацию от изменений | 4 |
| 32 | 1 | Projects | SetOwner | Перехватывать чужие проекты на себя | 11 |
| 33 | 5 | GTD | Add | Создание ГТД (брокер) | 3 |
| 34 | 5 | GTD | Edit | Исправление в ГТД (брокер) | 4 |
| 35 | 5 | GTD | ReturnInvoices | Возврат инвойсов на доработку | 7 |
| 36 | 8 | Price list | CanCheck | Может снимать флаг  проверки названий и пошлин | 3 |
| 37 | 6 | Installed | Service engineer | Сервисный инженер () | 9 |
| 38 | 39 | Service | close_CSO | Закрытие CSO от изменения | 3 |
| 39 | 7 | Stock | Can edit XL remains | Может редактировать остатки, импортированные из XL | 4 |
| 40 | 25 | Order form | Confirm10k | Подтверждение заявки на заказ < $10000 | 3 |
| 41 | 3 | Customers | ExportList | Експортировать список организаций в XL | 2 |
| 42 | 39 | Service | Editing Grafik | Право редактировать График работы инженеров | 2 |
| 43 | 3 | Customers | Export to XL | Экспортировать в Excel список контактов с e-mail | 2 |
| 44 | 1 | Projects | Export to Funnel quarters | Переносить проекты пользователя в Funnel quarters | 6 |
| 45 | 40 | ISO documents | Administration | Администрирование документов ISO | 0 |

## Ключи настроек

| Группа | Ключ | ID компании | ID языка | Строк | Пустых значений |
| --- | --- | ---: | ---: | ---: | ---: |
| Bookkeeper | AccountLang | 0 | 0 | 1 | 0 |
| Contract CIP | caption_left_eng | 0 | 0 | 1 | 0 |
| Contract CIP | caption_left_rus | 0 | 0 | 1 | 0 |
| Contract CIP | caption_left_ukr | 0 | 0 | 1 | 0 |
| Contract CIP | caption_right_eng | 0 | 0 | 1 | 0 |
| Contract CIP | caption_right_rus | 0 | 0 | 1 | 0 |
| Contract CIP | caption_right_ukr | 0 | 0 | 1 | 0 |
| Contract CIP | FromCompany | 0 | 0 | 1 | 0 |
| Contract CIP | position_left_1 | 0 | 0 | 1 | 0 |
| Contract CIP | position_left_2 | 0 | 0 | 1 | 0 |
| Contract CIP | sign_left_1 | 0 | 0 | 1 | 0 |
| Contract CIP | sign_left_2 | 0 | 0 | 1 | 0 |
| Contract DDP | Dogovor_DDP | 1 | 1 | 1 | 0 |
| Contract DDP | Dogovor_DDP | 1 | 3 | 1 | 0 |
| Contract DDP | Dogovor_DDP | 3 | 1 | 1 | 0 |
| Contract DDP | Dogovor_DDP | 3 | 3 | 1 | 0 |
| Contract DDP | FileToExport | 1 | 3 | 1 | 0 |
| Contract DDP | FileToExport | 3 | 3 | 1 | 0 |
| Contract DDP fields | caption_left | 1 | 1 | 1 | 0 |
| Contract DDP fields | caption_left | 1 | 3 | 1 | 0 |
| Contract DDP fields | caption_left | 3 | 1 | 1 | 0 |
| Contract DDP fields | caption_left | 3 | 3 | 1 | 0 |
| Contract DDP fields | caption_right | 1 | 1 | 1 | 0 |
| Contract DDP fields | caption_right | 1 | 3 | 1 | 0 |
| Contract DDP fields | caption_right | 3 | 1 | 1 | 0 |
| Contract DDP fields | caption_right | 3 | 3 | 1 | 0 |
| Contract DDP fields | comp_accid | 1 | 0 | 1 | 0 |
| Contract DDP fields | comp_accid | 3 | 0 | 1 | 0 |
| Contract DDP fields | dodatok | 1 | 1 | 1 | 0 |
| Contract DDP fields | dodatok | 1 | 3 | 1 | 0 |
| Contract DDP fields | dodatok | 3 | 1 | 1 | 0 |
| Contract DDP fields | dodatok | 3 | 3 | 1 | 0 |
| Contract DDP fields | footer_text | 1 | 1 | 1 | 0 |
| Contract DDP fields | footer_text | 1 | 3 | 1 | 0 |
| Contract DDP fields | footer_text | 3 | 1 | 1 | 0 |
| Contract DDP fields | footer_text | 3 | 3 | 1 | 0 |
| Contract DDP fields | position_left_1 | 1 | 1 | 1 | 0 |
| Contract DDP fields | position_left_1 | 1 | 3 | 1 | 0 |
| Contract DDP fields | position_left_1 | 3 | 1 | 1 | 0 |
| Contract DDP fields | position_left_1 | 3 | 3 | 1 | 0 |
| Contract DDP fields | position_left_2 | 1 | 1 | 1 | 0 |
| Contract DDP fields | position_left_2 | 1 | 3 | 1 | 0 |
| Contract DDP fields | position_left_2 | 3 | 1 | 1 | 0 |
| Contract DDP fields | position_left_2 | 3 | 3 | 1 | 0 |
| Contract DDP fields | position_left_3 | 3 | 1 | 1 | 0 |
| Contract DDP fields | position_left_3 | 3 | 3 | 1 | 0 |
| Contract DDP fields | sign_left_2 | 1 | 1 | 1 | 0 |
| Contract DDP fields | sign_left_2 | 1 | 3 | 1 | 0 |
| Contract DDP fields | sign_left_2 | 3 | 1 | 1 | 0 |
| Contract DDP fields | sign_left_2 | 3 | 3 | 1 | 0 |
| Contract DDP fields | sign_left_3 | 3 | 1 | 1 | 0 |
| Contract DDP fields | sign_left_3 | 3 | 3 | 1 | 0 |
| Contract DDP fields serv | caption_left | 1 | 3 | 1 | 0 |
| Contract DDP fields serv | caption_right | 1 | 3 | 1 | 0 |
| Contract DDP fields serv | position_left_3 | 1 | 3 | 1 | 0 |
| Contract DDP fields serv | position_left_4 | 1 | 3 | 1 | 0 |
| Customers | AlarmToControl | 0 | 0 | 1 | 0 |
| Customers | FileToExportXL | 0 | 0 | 1 | 0 |
| Funnel | FileStatusChange | 0 | 0 | 1 | 0 |
| Funnel | FileToExport | 0 | 0 | 1 | 0 |
| Funnel | FileToExportPL | 0 | 0 | 1 | 0 |
| Funnel | FileToExportToShark | 0 | 0 | 1 | 0 |
| Funnel quarters | FileToExport | 0 | 0 | 1 | 0 |
| GTD | FileToExport_ved | 0 | 0 | 1 | 0 |
| GTD | import_tax_percent | 0 | 0 | 1 | 0 |
| Invoice | Account_EUR | 2 | 0 | 1 | 0 |
| Invoice | Account_EUR | 4 | 0 | 1 | 1 |
| Invoice | Account_USD | 2 | 0 | 1 | 0 |
| Invoice | Account_USD | 4 | 0 | 1 | 0 |
| Invoice | AgilentContract_date | 0 | 0 | 1 | 0 |
| Invoice | AgilentContract_no | 0 | 0 | 1 | 0 |
| Invoice | AJ | 2 | 0 | 1 | 0 |
| Invoice | BALI_Account_EUR | 0 | 0 | 1 | 0 |
| Invoice | BALI_Account_USD | 0 | 0 | 1 | 0 |
| Invoice | ContractTemplate | 0 | 0 | 1 | 0 |
| Invoice | ContractTemplateYear | 0 | 0 | 1 | 0 |
| Invoice | default_unit | 0 | 0 | 1 | 0 |
| Invoice | Delivery_terms_rus | 0 | 0 | 1 | 0 |
| Invoice | Delivery_terms_ukr | 0 | 0 | 1 | 0 |
| Invoice | FileToExport_rus | 0 | 0 | 1 | 0 |
| Invoice | FileToExport_ukr | 0 | 0 | 1 | 0 |
| Invoice | instrument_name | 0 | 0 | 1 | 0 |
| Invoice | instrument_name_trans | 0 | 0 | 1 | 0 |
| Invoice | Payment_terms_rus | 0 | 0 | 1 | 0 |
| Invoice | Payment_terms_ukr | 0 | 0 | 1 | 0 |
| Invoice | position_left_1 | 2 | 0 | 1 | 0 |
| Invoice | position_left_1 | 4 | 0 | 1 | 0 |
| Invoice | position_left_2_rus | 2 | 0 | 1 | 0 |
| Invoice | position_left_2_rus | 4 | 0 | 1 | 0 |
| Invoice | position_left_2_ukr | 2 | 0 | 1 | 0 |
| Invoice | position_left_2_ukr | 4 | 0 | 1 | 0 |
| Invoice | position_right_1 | 2 | 0 | 1 | 0 |
| Invoice | position_right_1 | 4 | 0 | 1 | 0 |
| Invoice | position_right_2_rus | 2 | 0 | 1 | 0 |
| Invoice | position_right_2_rus | 4 | 0 | 1 | 0 |
| Invoice | position_right_2_ukr | 2 | 0 | 1 | 0 |
| Invoice | position_right_2_ukr | 4 | 0 | 1 | 0 |
| Invoice | ShipToDDP | 2 | 0 | 1 | 0 |
| Invoice | ShipToDDP | 4 | 0 | 1 | 0 |
| Invoice | sign_count | 0 | 0 | 1 | 0 |
| Invoice | sign_left_1 | 2 | 0 | 1 | 0 |
| Invoice | sign_left_1 | 4 | 0 | 1 | 0 |
| Invoice | sign_left_2_rus | 2 | 0 | 1 | 0 |
| Invoice | sign_left_2_rus | 4 | 0 | 1 | 0 |
| Invoice | sign_left_2_ukr | 2 | 0 | 1 | 0 |
| Invoice | sign_left_2_ukr | 4 | 0 | 1 | 0 |
| Invoice | sign_right | 2 | 0 | 1 | 0 |
| Invoice | sign_right_1 | 2 | 0 | 1 | 0 |
| Invoice | sign_right_1 | 4 | 0 | 1 | 0 |
| Invoice | sign_right_2_rus | 2 | 0 | 1 | 0 |
| Invoice | sign_right_2_rus | 4 | 0 | 1 | 0 |
| Invoice | sign_right_2_ukr | 2 | 0 | 1 | 0 |
| Invoice | sign_right_2_ukr | 4 | 0 | 1 | 0 |
| Invoice | VWR | 2 | 0 | 1 | 0 |
| Invoice | Waters | 2 | 0 | 1 | 0 |
| Invoice | YearContract_date_EUR | 0 | 0 | 1 | 0 |
| Invoice | YearContract_date_USD | 0 | 0 | 1 | 0 |
| Invoice | YearContract_no_EUR | 0 | 0 | 1 | 0 |
| Invoice | YearContract_no_USD | 0 | 0 | 1 | 0 |
| Offer CIP | Min sale K | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI eng | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI eng | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI eng | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI eng | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI eng | Validity conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI rus | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI rus | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI rus | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI rus | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI rus | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI rus | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI rus | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI rus | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI rus | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI rus | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI ukr | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI ukr | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI ukr | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ALSI ukr | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP ALSI ukr | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP BALI eng | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP BALI eng | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP BALI eng | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP BALI eng | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI eng | Validity conditions english | 0 | 0 | 1 | 1 |
| Offer CIP BALI rus | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Delivery conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Info 1 english | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Info 2 english | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Payment conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI rus | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Delivery conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Info 1 english | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Info 2 english | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Payment conditions english | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP BALI ukr | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer CIP eng | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP eng | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP eng | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP eng | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP eng | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP eng | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP eng | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP eng | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP eng | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP eng | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP eng | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP eng | Validity conditions english | 0 | 0 | 1 | 1 |
| Offer CIP rus | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP rus | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP rus | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP rus | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP rus | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP rus | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP rus | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP rus | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP rus | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP rus | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP rus | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP rus | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Delivery conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ukr | Info 1 | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Info 1 english | 0 | 0 | 1 | 1 |
| Offer CIP ukr | Info 2 | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Info 2 english | 0 | 0 | 1 | 1 |
| Offer CIP ukr | Payment conditions | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Payment conditions english | 0 | 0 | 1 | 1 |
| Offer CIP ukr | Quotation signature | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Signed by | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Validity conditions | 0 | 0 | 1 | 0 |
| Offer CIP ukr | Validity conditions english | 0 | 0 | 1 | 0 |
| Offer DDP | broker_proc | 0 | 0 | 1 | 0 |
| Offer DDP | inspector_work | 0 | 0 | 1 | 0 |
| Offer DDP | margin_ddp_proc | 0 | 0 | 1 | 0 |
| Offer DDP | Min sale K | 0 | 0 | 1 | 0 |
| Offer DDP | pf_proc | 0 | 0 | 1 | 0 |
| Offer DDP | send_inv_usd | 0 | 0 | 1 | 0 |
| Offer DDP | send_usd | 0 | 0 | 1 | 0 |
| Offer DDP2 ALSI rus | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP2 ALSI ukr | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP2 rus | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP2 ukr | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Info 1 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Info 2 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Info 3 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Payment conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Tax Procedure | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | Validity conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI rus | VAT | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Info 1 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Info 2 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Info 3 | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Payment conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Tax Procedure | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | Validity conditions | 0 | 0 | 1 | 0 |
| Offer DDP ALSI ukr | VAT | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Info 1 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Info 2 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Info 3 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Payment conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Quotation signature | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Signed by | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Tax Procedure | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | Validity conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab rus | VAT | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Delivery conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | FileToExport | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Info 1 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Info 2 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Info 3 | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Payment conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Quotation signature | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Signed by | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Tax Procedure | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | Validity conditions | 0 | 0 | 1 | 0 |
| Offer DDP MixLab ukr | VAT | 0 | 0 | 1 | 0 |
| Order | FileToExport | 0 | 0 | 1 | 0 |
| Order | FileToExport_ukr | 0 | 0 | 1 | 0 |
| Order | SellerContactid | 0 | 0 | 1 | 0 |
| Order | Sellerid | 0 | 0 | 1 | 0 |
| Order | ShipToContactDDP | 1 | 0 | 1 | 0 |
| Order | ShipToContactDDP | 3 | 0 | 1 | 0 |
| Order | ShipToDDP | 1 | 0 | 1 | 0 |
| Order | ShipToDDP | 3 | 0 | 1 | 0 |
| OrderForm | HistoryDate | 0 | 0 | 1 | 0 |
| Orders | Agilent OLS | 0 | 0 | 1 | 0 |
| Orders | Agilent order | 0 | 0 | 1 | 0 |
| Orders | Alarm_date_attestation | 0 | 0 | 1 | 0 |
| Orders | Alarm_date_diff | 0 | 0 | 1 | 0 |
| Orders | DefaultSupplier | 0 | 0 | 1 | 0 |
| Orders | Order | 0 | 0 | 1 | 0 |
| Price List | AgilentID | 0 | 0 | 1 | 0 |
| Price List | AgilentSP1 | 0 | 0 | 1 | 0 |
| Price List | AgilentUnknownPL | 0 | 0 | 1 | 0 |
| Price List | BundlePrefix | 0 | 0 | 1 | 0 |
| Price List | BundlesGroup | 0 | 0 | 1 | 0 |
| Price List | Check_alarm_to_user | 0 | 0 | 1 | 0 |
| Price List | Check_alarm_to_user2 | 0 | 0 | 1 | 0 |
| Request | delivery_to | 0 | 0 | 1 | 0 |
| Request | delivery_to_resp | 0 | 0 | 1 | 0 |
| Service | CSO | 1 | 0 | 1 | 0 |
| Service | CSO | 3 | 0 | 1 | 0 |
| Service | Eval report | 0 | 0 | 1 | 0 |
| Service | Installation report | 1 | 0 | 1 | 0 |
| Service | Installation report | 3 | 0 | 1 | 0 |
| Service | Service work report | 0 | 0 | 1 | 0 |
| Specifications | contract_date | 0 | 0 | 1 | 0 |
| Specifications | contract_no | 0 | 0 | 1 | 0 |
| Specifications | deliv_days1 | 0 | 0 | 1 | 0 |
| Specifications | deliv_days2 | 0 | 0 | 1 | 0 |
| Specifications | deliv_terms1 | 0 | 0 | 1 | 0 |
| Specifications | deliv_terms1u | 0 | 0 | 1 | 0 |
| Specifications | deliv_terms2 | 0 | 0 | 1 | 0 |
| Specifications | deliv_terms2u | 0 | 0 | 1 | 0 |
| Specifications | FileToExport | 0 | 0 | 1 | 0 |
| Specifications | header1_text | 0 | 0 | 1 | 0 |
| Specifications | header1_textu | 0 | 0 | 1 | 0 |
| Specifications | header2_text | 0 | 0 | 1 | 0 |
| Specifications | header2_textu | 0 | 0 | 1 | 0 |
| Specifications | paym_days1 | 0 | 0 | 1 | 0 |
| Specifications | paym_days2 | 0 | 0 | 1 | 0 |
| Specifications | paym_days3 | 0 | 0 | 1 | 0 |
| Specifications | paym_terms1 | 0 | 0 | 1 | 0 |
| Specifications | paym_terms1u | 0 | 0 | 1 | 0 |
| Specifications | paym_terms2 | 0 | 0 | 1 | 0 |
| Specifications | paym_terms2u | 0 | 0 | 1 | 0 |
| Specifications | paym_terms3 | 0 | 0 | 1 | 0 |
| Specifications | paym_terms3u | 0 | 0 | 1 | 0 |
| Stock | AKT1 | 1 | 0 | 1 | 0 |
| Stock | AKT2 | 1 | 0 | 1 | 0 |
| Stock | Default company | 0 | 0 | 1 | 0 |
| Stock | Default stock | 1 | 0 | 1 | 0 |
| Stock | Default stock | 3 | 0 | 1 | 0 |
| Stock | Document out1 | 1 | 0 | 1 | 0 |
| Stock | Document out2 | 1 | 0 | 1 | 0 |
| Stock | LastImportRemains | 0 | 0 | 1 | 0 |
| Stock | resid | 0 | 0 | 1 | 0 |
| Stock | Start accounting date | 0 | 0 | 1 | 0 |
| Trip | FileToExport | 0 | 0 | 1 | 0 |
