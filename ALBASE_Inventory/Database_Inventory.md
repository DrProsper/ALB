# Инвентаризация ALBASE

Шаг 1 по [плану проекта](../ALBASE_Project_Development_Plan.md). Имена объектов Access и пути выгрузки также доступны в [машиночитаемом каталоге](Catalog.json). [Функциональная матрица старой ALBASE](Functional_Matrix.md) · [Проектная документация ALB](../ALB.Documents/README.md)

| Объекты | Количество |
| --- | ---: |
| Формы и подформы | 292 |
| Формы с VBA | 290 |
| Статические ссылки SourceObject | 150 |
| Самостоятельные модули VBA | 47, из них классов 17 |
| Запросы с выгруженным SQL | 596 |
| Связанные ODBC-таблицы | 193 |
| Временные таблицы TMP | 74 |

DAO читал исходный MDB в режиме только чтения. Access 16 выгрузил формы и код из временной копии. SHA-256 исходника совпал до и после выгрузки. Свойства форм и VBA сохранены в UTF-8. SQL сохранён в диалекте исходного запроса.

Исключены 51 форма и 26 таблиц по префиксам Acc и Stock, 94 служебных запроса этих объектов и 2 встроенных запроса отчётов. Отчёты и макросы как объекты не выгружались. Связи с подформами, которые назначаются из VBA во время работы, предстоит установить по коду.

Из 596 запросов 90 имеют обычные имена, 493 привязаны к включённым формам, у 12 встроенных запросов владелец не установлен, 1 имеет служебное имя другого формата. Последние 13 сохранены в каталоге для проверки происхождения. SQL динамических запросов следует искать в VBA.

Две ссылки VBA Access пометил как отсутствующие в среде выгрузки. Их идентификаторы предстоит уточнить перед проверкой поведения старой системы. Список распознанных библиотек есть в Catalog.json.


## Область дальнейшего анализа

Пометка **вне анализа** означает, что объект исключён по [правилам плана](../ALBASE_Project_Development_Plan.md). Числа в сводке отражают исходную выгрузку.

- Запросы с начальной цифрой 1 или 2 — 25.
- Таблицы Access с префиксом public_ — 3.
- Модули с префиксом Stock — 3.
- Bug Report — 3 объекта форм и 10 встроенных запросов.
- Projects market codes 2020 — форма с VBA, таблица и два встроенных запроса. Исторические коды проектов хранятся текстом в `projects.market_code`.

## Связь заказов и серверная фиксация

Один Request штатно дробится на несколько PO по строкам. Распространение уровня `fix` перенесено в PostgreSQL. При изменении PO цепочка идёт через `fix_po_upd_trg()` → `fix_req_upd_trg()` → `fix_contract_upd_trg()` к Request, Contract и связанным КП CIP/DDP. Заявка получает уровень изменившегося PO, без вычисления общего значения по остальным частям. [PO](PO_Analysis.md#5-выходы-и-распространение-статусов), [Request](Request_Analysis.md#5-выходы-из-модуля), [Contract](Contract_Analysis.md#4-серверная-фиксация-и-граница-request), [Offer](Offer_Analysis.md#вывод-фиксация-и-договор).

Статус Project меняется двумя путями. При печати подтверждённой заявки отчёт повышает `req.fix` с 3 до 4 и находит связанный через Contract активный проект, чтобы перевести его из Active (1) в Order (8). Отдельно Windows-служба `ALBASE_service` периодически читает максимальный уровень КП DDP, до которого дошёл каскад `fix`, и переводит оставшийся Active в Order при `MAX(offer2.fix)=4–7` или Closed при `MAX(offer2.fix)>7`. PostgreSQL регистрирует смену статуса в истории проекта. Служба также обрабатывает гарантию, просрочку, `islast` и будильники. [Project Editor](Project_Editor_Analysis.md#4-статусы-и-экспорт-в-shark), [печать заявки](Reports/037.cls#L31), [разбор Windows-службы](ALBASE_Service_Analysis.md), [история статуса](../albase_schema.backup#L1643).

Для дальнейшего разбора смежных модулей учитывать входящие переходы той же цепочки. GTD меняет уровень Invoice через `gtd_inv`, а Invoice передаёт его в Bill через позиции. Вставка и удаление Bill меняют уровень PO, обновление Bill передаёт ему новый уровень. В закупочном маршруте Delivery проводит приход и записывает уровень в Invoice, откуда он распространяется через Bill. При прямой отгрузке со склада исходный уровень устанавливается в PO. [GTD и Invoice](../albase_schema.backup#L957), [Invoice → Bill](../albase_schema.backup#L1077), [Bill → PO](../albase_schema.backup#L776), [запись Invoice из Delivery](VBA/0084.form.cls#L271), [складская ветка PO](PO_Analysis.md#3-отгрузка-со-склада).

## Формы и подформы

Определения Access содержат свойства форм, контролов, источники данных, привязки событий и поля связи подформ. В таблице приведены статические значения SourceObject.

| Форма | Свойства | VBA | SourceObject |
| --- | --- | --- | --- |
| Ag report edit | [Access](Forms/0001.txt) | [VBA](VBA/0001.form.cls) | Form.Ag report edit sub1, Form.Ag report edit sub2, Form.Ag report edit sub3 |
| Ag report edit sub1 | [Access](Forms/0002.txt) | [VBA](VBA/0002.form.cls) |  |
| Ag report edit sub2 | [Access](Forms/0003.txt) | [VBA](VBA/0003.form.cls) |  |
| Ag report edit sub3 | [Access](Forms/0004.txt) | [VBA](VBA/0004.form.cls) |  |
| Ag reports | [Access](Forms/0005.txt) | [VBA](VBA/0005.form.cls) | Form.Ag reports subform |
| Ag reports subform | [Access](Forms/0006.txt) | [VBA](VBA/0006.form.cls) |  |
| Alarm | [Access](Forms/0007.txt) | [VBA](VBA/0007.form.cls) |  |
| Alarm List | [Access](Forms/0008.txt) | [VBA](VBA/0008.form.cls) | Form.Alarm |
| albase_params | [Access](Forms/0009.txt) | [VBA](VBA/0009.form.cls) |  |
| Bank Conpany Editor | [Access](Forms/0010.txt) | [VBA](VBA/0010.form.cls) |  |
| Bank Editor | [Access](Forms/0011.txt) | [VBA](VBA/0011.form.cls) |  |
| Bank List | [Access](Forms/0012.txt) | [VBA](VBA/0012.form.cls) | Form.Bank List subform |
| Bank List subform | [Access](Forms/0013.txt) | [VBA](VBA/0013.form.cls) |  |
| Bank Operation groups | [Access](Forms/0014.txt) | [VBA](VBA/0014.form.cls) | Form.Bank Operation groups subform |
| Bank Operation groups subform | [Access](Forms/0015.txt) | [VBA](VBA/0015.form.cls) |  |
| Bank Operation types | [Access](Forms/0016.txt) | [VBA](VBA/0016.form.cls) | Form.Bank Operation types subform |
| Bank Operation types editor | [Access](Forms/0017.txt) | [VBA](VBA/0017.form.cls) |  |
| Bank Operation types subform | [Access](Forms/0018.txt) | [VBA](VBA/0018.form.cls) |  |
| Bank Select document | [Access](Forms/0019.txt) | [VBA](VBA/0019.form.cls) | Form.Bank Select document subform |
| Bank Select document subform | [Access](Forms/0020.txt) | [VBA](VBA/0020.form.cls) |  |
| Bank Statement | [Access](Forms/0021.txt) | [VBA](VBA/0021.form.cls) | Form.Bank Statement subform |
| Bank Statement editor | [Access](Forms/0022.txt) | [VBA](VBA/0022.form.cls) |  |
| Bank Statement subform | [Access](Forms/0023.txt) | [VBA](VBA/0023.form.cls) |  |
| Bill | [Access](Forms/0024.txt) | [VBA](VBA/0024.form.cls) | Form.Bill subform |
| Bill add to invoice | [Access](Forms/0025.txt) | [VBA](VBA/0025.form.cls) | Form.Bill add to invoice subform2, Form.Bill add to invoice subform |
| Bill add to invoice subform | [Access](Forms/0026.txt) | [VBA](VBA/0026.form.cls) |  |
| Bill add to invoice subform2 | [Access](Forms/0027.txt) | [VBA](VBA/0027.form.cls) |  |
| Bill subform | [Access](Forms/0028.txt) | [VBA](VBA/0028.form.cls) |  |
| Bo | [Access](Forms/0029.txt) | [VBA](VBA/0029.form.cls) | Form.Bo subform |
| Bo subform | [Access](Forms/0030.txt) | [VBA](VBA/0030.form.cls) |  |
| Bookkeeper menu | [Access](Forms/0031.txt) | [VBA](VBA/0031.form.cls) |  |
| Bookkeeper Project card | [Access](Forms/0032.txt) | [VBA](VBA/0032.form.cls) | Form.Bookkeeper Project card paym, Form.Bookkeeper Project card supp, Form.Bookkeeper Project card bill, Form.Bookkeeper Project card conv, Form.Bookkeeper Project card out, Form.Bookkeeper Project card saf, Form.Bookkeeper Project card addexp |
| Bookkeeper Project card addexp | [Access](Forms/0033.txt) | [VBA](VBA/0033.form.cls) |  |
| Bookkeeper Project card bill | [Access](Forms/0034.txt) | [VBA](VBA/0034.form.cls) |  |
| Bookkeeper Project card conv | [Access](Forms/0035.txt) | [VBA](VBA/0035.form.cls) |  |
| Bookkeeper Project card out | [Access](Forms/0036.txt) | [VBA](VBA/0036.form.cls) |  |
| Bookkeeper Project card paym | [Access](Forms/0037.txt) | [VBA](VBA/0037.form.cls) |  |
| Bookkeeper Project card saf | [Access](Forms/0038.txt) | [VBA](VBA/0038.form.cls) |  |
| Bookkeeper Project card supp | [Access](Forms/0039.txt) | [VBA](VBA/0039.form.cls) |  |
| Bookkeeper Projects | [Access](Forms/0040.txt) | [VBA](VBA/0040.form.cls) | Form.Bookkeeper Projects subform |
| Bookkeeper Projects subform | [Access](Forms/0041.txt) | [VBA](VBA/0041.form.cls) |  |
| Bug Report *(вне анализа)* | [Access](Forms/0042.txt) | [VBA](VBA/0042.form.cls) | Form.Bug Report subform1, Form.Bug Report subform2 |
| Bug Report subform1 *(вне анализа)* | [Access](Forms/0043.txt) | [VBA](VBA/0043.form.cls) |  |
| Bug Report subform2 *(вне анализа)* | [Access](Forms/0044.txt) | [VBA](VBA/0044.form.cls) |  |
| Client Add City | [Access](Forms/0045.txt) | [VBA](VBA/0045.form.cls) |  |
| Client Add Country | [Access](Forms/0046.txt) | [VBA](VBA/0046.form.cls) |  |
| Client Add Region | [Access](Forms/0047.txt) | [VBA](VBA/0047.form.cls) |  |
| Client Add Street | [Access](Forms/0048.txt) | [VBA](VBA/0048.form.cls) |  |
| Client Address | [Access](Forms/0049.txt) | [VBA](VBA/0049.form.cls) |  |
| Client Contacts | [Access](Forms/0050.txt) | [VBA](VBA/0050.form.cls) | Form.Client Contacts Facts, Form.Client Contscts Competitors, Form.Client Contscts Complements |
| Client Contacts Facts | [Access](Forms/0051.txt) | [VBA](VBA/0051.form.cls) |  |
| Client Contacts Interests | [Access](Forms/0052.txt) | [VBA](VBA/0052.form.cls) |  |
| Client Contacts List | [Access](Forms/0053.txt) | [VBA](VBA/0053.form.cls) |  |
| Client Contacts new | [Access](Forms/0054.txt) | [VBA](VBA/0054.form.cls) | Form.Client Contacts Facts, Form.Client Contscts Competitors, Form.Client Contscts Complements, Form.Client Contacts List |
| Client Contacts Select Event | [Access](Forms/0055.txt) | [VBA](VBA/0055.form.cls) | Form.Client Contacts Select Event subform |
| Client Contacts Select Event subform | [Access](Forms/0056.txt) | [VBA](VBA/0056.form.cls) |  |
| Client Contscts Competitors | [Access](Forms/0057.txt) | [VBA](VBA/0057.form.cls) |  |
| Client Contscts Complements | [Access](Forms/0058.txt) | [VBA](VBA/0058.form.cls) |  |
| Client documents | [Access](Forms/0059.txt) | [VBA](VBA/0059.form.cls) |  |
| Client Editor | [Access](Forms/0060.txt) | [VBA](VBA/0060.form.cls) |  |
| Clients and Contacts Find | [Access](Forms/0061.txt) | [VBA](VBA/0061.form.cls) |  |
| Clients List | [Access](Forms/0062.txt) | [VBA](VBA/0062.form.cls) | Form.Clients List subform |
| Clients List subform | [Access](Forms/0063.txt) | [VBA](VBA/0063.form.cls) |  |
| Competitors | [Access](Forms/0064.txt) | [VBA](VBA/0064.form.cls) |  |
| Competitors equipment | [Access](Forms/0065.txt) | [VBA](VBA/0065.form.cls) |  |
| Competitors equipment 3 | [Access](Forms/0066.txt) | [VBA](VBA/0066.form.cls) |  |
| Contacts Event Editor | [Access](Forms/0067.txt) | [VBA](VBA/0067.form.cls) |  |
| Contacts Events | [Access](Forms/0068.txt) | [VBA](VBA/0068.form.cls) | Form.Contacts Events subform |
| Contacts Events List | [Access](Forms/0069.txt) | [VBA](VBA/0069.form.cls) |  |
| Contacts Events subform | [Access](Forms/0070.txt) | [VBA](VBA/0070.form.cls) |  |
| Contacts List | [Access](Forms/0071.txt) | [VBA](VBA/0071.form.cls) |  |
| Contract | [Access](Forms/0072.txt) | [VBA](VBA/0072.form.cls) | Form.Contract_grpups, Form.Contract schet |
| Contract schet | [Access](Forms/0073.txt) | [VBA](VBA/0073.form.cls) |  |
| Contract_details | [Access](Forms/0074.txt) | [VBA](VBA/0074.form.cls) |  |
| Contract_grpups | [Access](Forms/0075.txt) | [VBA](VBA/0075.form.cls) |  |
| Contracts List | [Access](Forms/0076.txt) | [VBA](VBA/0076.form.cls) |  |
| CSO Changed | [Access](Forms/0077.txt) | [VBA](VBA/0077.form.cls) |  |
| CSO Editor | [Access](Forms/0078.txt) | [VBA](VBA/0078.form.cls) | Form.CSO Changed, Form.CSO Recommend, Form.CSO Visits |
| CSO Recommend | [Access](Forms/0079.txt) | [VBA](VBA/0079.form.cls) |  |
| CSO Visits | [Access](Forms/0080.txt) | [VBA](VBA/0080.form.cls) |  |
| Currency Rates | [Access](Forms/0081.txt) | [VBA](VBA/0081.form.cls) |  |
| Date select | [Access](Forms/0082.txt) | [VBA](VBA/0082.form.cls) |  |
| DatePicker | [Access](Forms/0083.txt) | [VBA](VBA/0083.form.cls) |  |
| Delivery | [Access](Forms/0084.txt) | [VBA](VBA/0084.form.cls) | Form.Delivery subform |
| Delivery bundles | [Access](Forms/0085.txt) | [VBA](VBA/0085.form.cls) |  |
| Delivery list | [Access](Forms/0086.txt) | [VBA](VBA/0086.form.cls) | Form.delivery list subform, Form.delivery list details |
| Delivery list details | [Access](Forms/0087.txt) | [VBA](VBA/0087.form.cls) |  |
| Delivery list subform | [Access](Forms/0088.txt) | [VBA](VBA/0088.form.cls) |  |
| Delivery subform | [Access](Forms/0089.txt) | [VBA](VBA/0089.form.cls) |  |
| Dogovor | [Access](Forms/0090.txt) | [VBA](VBA/0090.form.cls) |  |
| Dogovor List | [Access](Forms/0091.txt) | [VBA](VBA/0091.form.cls) |  |
| Enter password | [Access](Forms/0092.txt) | [VBA](VBA/0092.form.cls) |  |
| Funnel | [Access](Forms/0093.txt) | [VBA](VBA/0093.form.cls) | Form.Funnel subform |
| Funnel quarters | [Access](Forms/0094.txt) | [VBA](VBA/0094.form.cls) | Form.Funnel quarters subform |
| Funnel quarters subform | [Access](Forms/0095.txt) | [VBA](VBA/0095.form.cls) |  |
| Funnel subform | [Access](Forms/0096.txt) | [VBA](VBA/0096.form.cls) |  |
| GTD | [Access](Forms/0097.txt) | [VBA](VBA/0097.form.cls) | Form.GTD subform, Form.GTD invoices, Form.GTD requests |
| GTD complects | [Access](Forms/0098.txt) | [VBA](VBA/0098.form.cls) |  |
| GTD invoices | [Access](Forms/0099.txt) | [VBA](VBA/0099.form.cls) |  |
| GTD list | [Access](Forms/0100.txt) | [VBA](VBA/0100.form.cls) | Form.GTD list subform, Form.GTD list invoices, Form.GTD list requests |
| GTD list invoices | [Access](Forms/0101.txt) | [VBA](VBA/0101.form.cls) |  |
| GTD list requests | [Access](Forms/0102.txt) | [VBA](VBA/0102.form.cls) |  |
| GTD list subform | [Access](Forms/0103.txt) | [VBA](VBA/0103.form.cls) |  |
| GTD new | [Access](Forms/0104.txt) | [VBA](VBA/0104.form.cls) | Form.GTD new invoices, Form.GTD new requests |
| GTD new invoices | [Access](Forms/0105.txt) | [VBA](VBA/0105.form.cls) |  |
| GTD new requests | [Access](Forms/0106.txt) | [VBA](VBA/0106.form.cls) |  |
| GTD paym | [Access](Forms/0107.txt) | [VBA](VBA/0107.form.cls) | Form.GTD paym subform |
| GTD paym details | [Access](Forms/0108.txt) | [VBA](VBA/0108.form.cls) | Form.GTD paym details subform |
| GTD paym details subform | [Access](Forms/0109.txt) | [VBA](VBA/0109.form.cls) |  |
| GTD paym subform | [Access](Forms/0110.txt) | [VBA](VBA/0110.form.cls) |  |
| GTD paym2 | [Access](Forms/0111.txt) | [VBA](VBA/0111.form.cls) | Form.GTD paym subform |
| GTD requests | [Access](Forms/0112.txt) | [VBA](VBA/0112.form.cls) |  |
| GTD subform | [Access](Forms/0113.txt) | [VBA](VBA/0113.form.cls) |  |
| Hotels | [Access](Forms/0114.txt) | [VBA](VBA/0114.form.cls) |  |
| Input date | [Access](Forms/0115.txt) | [VBA](VBA/0115.form.cls) |  |
| Input form | [Access](Forms/0116.txt) | [VBA](VBA/0116.form.cls) |  |
| Install base Editor | [Access](Forms/0117.txt) | [VBA](VBA/0117.form.cls) | Form.Installed List Products |
| Install Base find | [Access](Forms/0118.txt) | [VBA](VBA/0118.form.cls) |  |
| Installed List | [Access](Forms/0119.txt) | [VBA](VBA/0119.form.cls) | Form.Installed List Subform |
| Installed List Products | [Access](Forms/0120.txt) | [VBA](VBA/0120.form.cls) |  |
| Installed List Subform | [Access](Forms/0121.txt) | [VBA](VBA/0121.form.cls) |  |
| Installed Select Eq Type | [Access](Forms/0122.txt) | [VBA](VBA/0122.form.cls) |  |
| Installrd List EditEqTypes | [Access](Forms/0123.txt) | [VBA](VBA/0123.form.cls) |  |
| Invoice | [Access](Forms/0124.txt) | [VBA](VBA/0124.form.cls) | Form.Invoice bundles, Form.Invoice subform |
| Invoice bundles | [Access](Forms/0125.txt) | [VBA](VBA/0125.form.cls) |  |
| Invoice list | [Access](Forms/0126.txt) | [VBA](VBA/0126.form.cls) | Form.Invoice list subform, Form.Invoice list details |
| Invoice list details | [Access](Forms/0127.txt) | [VBA](VBA/0127.form.cls) |  |
| Invoice list subform | [Access](Forms/0128.txt) | [VBA](VBA/0128.form.cls) |  |
| Invoice subform | [Access](Forms/0129.txt) | [VBA](VBA/0129.form.cls) |  |
| ISO docs | [Access](Forms/0130.txt) | [VBA](VBA/0130.form.cls) | Form.ISO docs list |
| ISO docs list | [Access](Forms/0131.txt) | [VBA](VBA/0131.form.cls) |  |
| ISO docs list old | [Access](Forms/0132.txt) | [VBA](VBA/0132.form.cls) |  |
| ISO Editor | [Access](Forms/0133.txt) | [VBA](VBA/0133.form.cls) |  |
| ISO Folders | [Access](Forms/0134.txt) | [VBA](VBA/0134.form.cls) |  |
| Log book | [Access](Forms/0135.txt) | [VBA](VBA/0135.form.cls) | Form.Log Book Subform |
| Log Book Subform | [Access](Forms/0136.txt) | [VBA](VBA/0136.form.cls) |  |
| Login Form | [Access](Forms/0137.txt) | [VBA](VBA/0137.form.cls) |  |
| Main menu | [Access](Forms/0138.txt) | [VBA](VBA/0138.form.cls) |  |
| Msgbox | [Access](Forms/0139.txt) | [VBA](VBA/0139.form.cls) |  |
| Offer Find product | [Access](Forms/0140.txt) | [VBA](VBA/0140.form.cls) |  |
| Offer Import | [Access](Forms/0141.txt) | [VBA](VBA/0141.form.cls) | Form.Offer Imrort details |
| Offer Import All | [Access](Forms/0142.txt) | [VBA](VBA/0142.form.cls) |  |
| Offer Import All pattern | [Access](Forms/0143.txt) | [VBA](VBA/0143.form.cls) | Form.Offer Import All patterns |
| Offer Import All patterns | [Access](Forms/0144.txt) | [VBA](VBA/0144.form.cls) |  |
| Offer Imrort details | [Access](Forms/0145.txt) | [VBA](VBA/0145.form.cls) |  |
| Offer_CIP | [Access](Forms/0146.txt) | [VBA](VBA/0146.form.cls) | Form.Offer_CIP_groгps, Form.Offer_CIP_SR_Add, Form.DatePicker |
| Offer_CIP_groгps | [Access](Forms/0147.txt) | [VBA](VBA/0147.form.cls) |  |
| Offer_CIP_SR | [Access](Forms/0148.txt) | [VBA](VBA/0148.form.cls) | Form.Offer_CIP_SR_SAF |
| Offer_CIP_SR_Add | [Access](Forms/0149.txt) | [VBA](VBA/0149.form.cls) |  |
| Offer_CIP_SR_SAF | [Access](Forms/0150.txt) | [VBA](VBA/0150.form.cls) |  |
| Offer_CIP_subform | [Access](Forms/0151.txt) | [VBA](VBA/0151.form.cls) |  |
| Offer_DDP | [Access](Forms/0152.txt) | [VBA](VBA/0152.form.cls) | Form.Offer_DDP_grpups, Form.Offer_DDP2 complaints, Form.Offer_DDP_SR_Add, Form.DatePicker |
| Offer_DDP_cont | [Access](Forms/0153.txt) | [VBA](VBA/0153.form.cls) |  |
| Offer_DDP_grpups | [Access](Forms/0154.txt) | [VBA](VBA/0154.form.cls) |  |
| Offer_DDP_grpups3 | [Access](Forms/0155.txt) | [VBA](VBA/0155.form.cls) |  |
| Offer_DDP_SR | [Access](Forms/0156.txt) | [VBA](VBA/0156.form.cls) | Form.Offer_DDP_SR_SAF |
| Offer_DDP_SR_Add | [Access](Forms/0157.txt) | [VBA](VBA/0157.form.cls) |  |
| Offer_DDP_SR_SAF | [Access](Forms/0158.txt) | [VBA](VBA/0158.form.cls) |  |
| Offer_DDP_subform | [Access](Forms/0159.txt) | [VBA](VBA/0159.form.cls) |  |
| Offer_DDP_taxes | [Access](Forms/0160.txt) | [VBA](VBA/0160.form.cls) |  |
| Offer_DDP2 | [Access](Forms/0161.txt) | [VBA](VBA/0161.form.cls) | Form.Offer_DDP2_grpups, Form.Offer_DDP2 complaints, Form.Offer_DDP2_SR_Add, Form.DatePicker |
| Offer_DDP2 complaints | [Access](Forms/0162.txt) | [VBA](VBA/0162.form.cls) |  |
| Offer_DDP2_grpups | [Access](Forms/0163.txt) | [VBA](VBA/0163.form.cls) |  |
| Offer_DDP2_SR | [Access](Forms/0164.txt) | [VBA](VBA/0164.form.cls) | Form.Offer_DDP2_SR_SAF |
| Offer_DDP2_SR_Add | [Access](Forms/0165.txt) | [VBA](VBA/0165.form.cls) |  |
| Offer_DDP2_SR_SAF | [Access](Forms/0166.txt) | [VBA](VBA/0166.form.cls) |  |
| Offer_DDP2_subform | [Access](Forms/0167.txt) | [VBA](VBA/0167.form.cls) |  |
| Offer_DDP3 | [Access](Forms/0168.txt) | [VBA](VBA/0168.form.cls) | Form.Offer_DDP3_grpups, Form.Offer_DDP2 complaints, Form.Offer_DDP2_SR_Add, Form.DatePicker |
| Offer_DDP3_grpups | [Access](Forms/0169.txt) | [VBA](VBA/0169.form.cls) |  |
| Offer_DDP3_subform | [Access](Forms/0170.txt) | [VBA](VBA/0170.form.cls) |  |
| pl_groups | [Access](Forms/0171.txt) | [VBA](VBA/0171.form.cls) |  |
| Po | [Access](Forms/0172.txt) | [VBA](VBA/0172.form.cls) | Form.PO subform |
| PO contracts | [Access](Forms/0173.txt) | [VBA](VBA/0173.form.cls) | Form.PO contracts subform, Form.Po contracts orders, Form.PO contracts conditions, Form.PO contracts docs |
| PO contracts conditions | [Access](Forms/0174.txt) | [VBA](VBA/0174.form.cls) |  |
| PO contracts DataPicker | [Access](Forms/0175.txt) | [VBA](VBA/0175.form.cls) |  |
| PO contracts docs | [Access](Forms/0176.txt) | [VBA](VBA/0176.form.cls) |  |
| Po contracts orders | [Access](Forms/0177.txt) | [VBA](VBA/0177.form.cls) |  |
| Po contracts subform | [Access](Forms/0178.txt) | [VBA](VBA/0178.form.cls) |  |
| Po list | [Access](Forms/0179.txt) | [VBA](VBA/0179.form.cls) | Form.Po list subform, Form.po list requests |
| po list requests | [Access](Forms/0180.txt) | [VBA](VBA/0180.form.cls) |  |
| Po list subform | [Access](Forms/0181.txt) | [VBA](VBA/0181.form.cls) |  |
| PO menu | [Access](Forms/0182.txt) | [VBA](VBA/0182.form.cls) |  |
| po requests | [Access](Forms/0183.txt) | [VBA](VBA/0183.form.cls) | Form.po requests sub2, Form.po requests sub3, Form.po requests sub1 |
| po requests sub1 | [Access](Forms/0184.txt) | [VBA](VBA/0184.form.cls) |  |
| po requests sub2 | [Access](Forms/0185.txt) | [VBA](VBA/0185.form.cls) |  |
| po requests sub3 | [Access](Forms/0186.txt) | [VBA](VBA/0186.form.cls) |  |
| Po subform | [Access](Forms/0187.txt) | [VBA](VBA/0187.form.cls) |  |
| price editor Bundle | [Access](Forms/0188.txt) | [VBA](VBA/0188.form.cls) | Form.price editor bundle subform, Form.Wait please |
| price editor bundle subform | [Access](Forms/0189.txt) | [VBA](VBA/0189.form.cls) |  |
| price editor DDP | [Access](Forms/0190.txt) | [VBA](VBA/0190.form.cls) | Form.Wait please |
| price editor NET | [Access](Forms/0191.txt) | [VBA](VBA/0191.form.cls) | Form.Wait please |
| price editor select | [Access](Forms/0192.txt) | [VBA](VBA/0192.form.cls) |  |
| Price import | [Access](Forms/0193.txt) | [VBA](VBA/0193.form.cls) |  |
| Price list | [Access](Forms/0194.txt) | [VBA](VBA/0194.form.cls) | Form.price list subform |
| Price list control | [Access](Forms/0195.txt) | [VBA](VBA/0195.form.cls) | Form.price list control subform |
| price list control subform | [Access](Forms/0196.txt) | [VBA](VBA/0196.form.cls) |  |
| price list subform | [Access](Forms/0197.txt) | [VBA](VBA/0197.form.cls) |  |
| Product hist | [Access](Forms/0198.txt) | [VBA](VBA/0198.form.cls) | Form.Product hist subform, Form.Wait please |
| Product hist subform | [Access](Forms/0199.txt) | [VBA](VBA/0199.form.cls) |  |
| Product hist2 | [Access](Forms/0200.txt) | [VBA](VBA/0200.form.cls) | Form.Product hist2 subform |
| Product hist2 subform | [Access](Forms/0201.txt) | [VBA](VBA/0201.form.cls) |  |
| Project check | [Access](Forms/0202.txt) | [VBA](VBA/0202.form.cls) | Form.Project check subform |
| Project check subform | [Access](Forms/0203.txt) | [VBA](VBA/0203.form.cls) |  |
| Project check subform2 | [Access](Forms/0204.txt) | [VBA](VBA/0204.form.cls) |  |
| Project check2 | [Access](Forms/0205.txt) | [VBA](VBA/0205.form.cls) | Form.Project check subform |
| Project competitors | [Access](Forms/0206.txt) | [VBA](VBA/0206.form.cls) |  |
| Project details | [Access](Forms/0207.txt) | [VBA](VBA/0207.form.cls) |  |
| Project Editor | [Access](Forms/0208.txt) | [VBA](VBA/0208.form.cls) | Form.Project Details, Form.Project editor QList |
| Project editor QList | [Access](Forms/0209.txt) | [VBA](VBA/0209.form.cls) |  |
| Project List | [Access](Forms/0210.txt) | [VBA](VBA/0210.form.cls) | Form.Projects list subform |
| Project SAF | [Access](Forms/0211.txt) | [VBA](VBA/0211.form.cls) | Form.Project SAF_Add |
| Project SAF_Add | [Access](Forms/0212.txt) | [VBA](VBA/0212.form.cls) |  |
| Project Shark IDs | [Access](Forms/0213.txt) | [VBA](VBA/0213.form.cls) |  |
| Project SR | [Access](Forms/0214.txt) | [VBA](VBA/0214.form.cls) | Form.Project SAF |
| Projects list subform | [Access](Forms/0215.txt) | [VBA](VBA/0215.form.cls) |  |
| Projects market codes | [Access](Forms/0216.txt) | [VBA](VBA/0216.form.cls) |  |
| Projects market codes 2020 *(вне анализа)* | [Access](Forms/0217.txt) | [VBA](VBA/0217.form.cls) |  |
| Projects Menu | [Access](Forms/0218.txt) | [VBA](VBA/0218.form.cls) |  |
| Request | [Access](Forms/0219.txt) | [VBA](VBA/0219.form.cls) | Form.Request subform, Form.Request eq |
| Request add to invoice | [Access](Forms/0220.txt) | [VBA](VBA/0220.form.cls) | Form.Request add to invoice subform2, Form.Request add to invoice subform |
| Request add to invoice subform | [Access](Forms/0221.txt) | [VBA](VBA/0221.form.cls) |  |
| Request add to invoice subform2 | [Access](Forms/0222.txt) | [VBA](VBA/0222.form.cls) |  |
| Request eq | [Access](Forms/0223.txt) | — |  |
| Request list | [Access](Forms/0224.txt) | [VBA](VBA/0224.form.cls) | Form.Request list subform, Form.Request PO List |
| Request list subform | [Access](Forms/0225.txt) | [VBA](VBA/0225.form.cls) |  |
| Request PO List | [Access](Forms/0226.txt) | [VBA](VBA/0226.form.cls) |  |
| Request subform | [Access](Forms/0227.txt) | [VBA](VBA/0227.form.cls) |  |
| Serv Call Editor | [Access](Forms/0228.txt) | [VBA](VBA/0228.form.cls) | Form.Serv Call Events |
| Serv Call events | [Access](Forms/0229.txt) | [VBA](VBA/0229.form.cls) |  |
| Serv Call Find Eq | [Access](Forms/0230.txt) | [VBA](VBA/0230.form.cls) |  |
| Serv Calls | [Access](Forms/0231.txt) | [VBA](VBA/0231.form.cls) | Form.Serv Calls List |
| Serv Calls Find | [Access](Forms/0232.txt) | [VBA](VBA/0232.form.cls) |  |
| Serv Calls List | [Access](Forms/0233.txt) | [VBA](VBA/0233.form.cls) |  |
| Serv Editor | [Access](Forms/0234.txt) | [VBA](VBA/0234.form.cls) | Form.Serv Editor Products |
| Serv Editor Products | [Access](Forms/0235.txt) | [VBA](VBA/0235.form.cls) |  |
| Serv find | [Access](Forms/0236.txt) | [VBA](VBA/0236.form.cls) |  |
| Serv History | [Access](Forms/0237.txt) | [VBA](VBA/0237.form.cls) | Form.Serv History Subform |
| Serv History Subform | [Access](Forms/0238.txt) | [VBA](VBA/0238.form.cls) |  |
| Serv List | [Access](Forms/0239.txt) | [VBA](VBA/0239.form.cls) | Form.Serv List Subform |
| Serv List EditEqTypes | [Access](Forms/0240.txt) | [VBA](VBA/0240.form.cls) |  |
| Serv List Subform | [Access](Forms/0241.txt) | [VBA](VBA/0241.form.cls) |  |
| Serv Select Eq Type | [Access](Forms/0242.txt) | [VBA](VBA/0242.form.cls) |  |
| Serv Users History | [Access](Forms/0243.txt) | [VBA](VBA/0243.form.cls) | Form.Serv Users History subform |
| Serv Users History subform | [Access](Forms/0244.txt) | [VBA](VBA/0244.form.cls) |  |
| signatures | [Access](Forms/0245.txt) | — |  |
| Sold equipment | [Access](Forms/0246.txt) | [VBA](VBA/0246.form.cls) | Form.Sold equipment subform |
| Sold equipment subform | [Access](Forms/0247.txt) | [VBA](VBA/0247.form.cls) |  |
| Spec | [Access](Forms/0248.txt) | [VBA](VBA/0248.form.cls) | Form.Spec bundles, Form.Spec groups, Form.Spec subform, Form.Spec groups, Form.Spec subform, Form.Spec invoices |
| Spec bundles | [Access](Forms/0249.txt) | [VBA](VBA/0249.form.cls) |  |
| Spec groups | [Access](Forms/0250.txt) | [VBA](VBA/0250.form.cls) |  |
| Spec invoices | [Access](Forms/0251.txt) | [VBA](VBA/0251.form.cls) |  |
| Spec list | [Access](Forms/0252.txt) | [VBA](VBA/0252.form.cls) | Form.Spec list subform, Form.Spec list requests, Form.Spec list orders |
| Spec list orders | [Access](Forms/0253.txt) | [VBA](VBA/0253.form.cls) |  |
| Spec list requests | [Access](Forms/0254.txt) | [VBA](VBA/0254.form.cls) |  |
| Spec list subform | [Access](Forms/0255.txt) | [VBA](VBA/0255.form.cls) |  |
| Spec subform | [Access](Forms/0256.txt) | [VBA](VBA/0256.form.cls) |  |
| Spec subform magic | [Access](Forms/0257.txt) | [VBA](VBA/0257.form.cls) |  |
| Subscribe editor | [Access](Forms/0258.txt) | [VBA](VBA/0258.form.cls) |  |
| Subscribe list | [Access](Forms/0259.txt) | [VBA](VBA/0259.form.cls) |  |
| Subscriptions | [Access](Forms/0260.txt) | [VBA](VBA/0260.form.cls) | Form.Subscribe list |
| Suppliers | [Access](Forms/0261.txt) | [VBA](VBA/0261.form.cls) | Form.Suppliers Editor |
| Suppliers Editor | [Access](Forms/0262.txt) | [VBA](VBA/0262.form.cls) |  |
| Suppliers paym | [Access](Forms/0263.txt) | [VBA](VBA/0263.form.cls) | Form.Suppliers paym subform |
| Suppliers paym editor | [Access](Forms/0264.txt) | [VBA](VBA/0264.form.cls) | Form.Suppliers paym editor sub1, Form.Suppliers paym editor sub2, Form.Suppliers paym gtd |
| Suppliers paym editor sub1 | [Access](Forms/0265.txt) | [VBA](VBA/0265.form.cls) |  |
| Suppliers paym editor sub2 | [Access](Forms/0266.txt) | [VBA](VBA/0266.form.cls) |  |
| Suppliers paym gtd | [Access](Forms/0267.txt) | [VBA](VBA/0267.form.cls) |  |
| Suppliers paym sel inv | [Access](Forms/0268.txt) | [VBA](VBA/0268.form.cls) | Form.Suppliers paym sel inv sub |
| Suppliers paym sel inv sub | [Access](Forms/0269.txt) | [VBA](VBA/0269.form.cls) |  |
| Suppliers paym sel spec | [Access](Forms/0270.txt) | [VBA](VBA/0270.form.cls) | Form.Suppliers paym sel spec sub |
| Suppliers paym sel spec sub | [Access](Forms/0271.txt) | [VBA](VBA/0271.form.cls) |  |
| Suppliers paym subform | [Access](Forms/0272.txt) | [VBA](VBA/0272.form.cls) |  |
| Tax codes | [Access](Forms/0273.txt) | [VBA](VBA/0273.form.cls) |  |
| Trip Editor | [Access](Forms/0274.txt) | [VBA](VBA/0274.form.cls) | Form.Trip Editor Contacts, Form.Trip Editor Docs, Form.Trip Editor Contacts, Form.Trip Editor Docs, Form.Trip Editor Contacts, Form.Trip Editor Docs, Form.Trip Hotels |
| Trip Editor Contacts | [Access](Forms/0275.txt) | [VBA](VBA/0275.form.cls) |  |
| Trip Editor Docs | [Access](Forms/0276.txt) | [VBA](VBA/0276.form.cls) |  |
| Trip Employee | [Access](Forms/0277.txt) | [VBA](VBA/0277.form.cls) | Form.Trip Employee list |
| Trip Employee list | [Access](Forms/0278.txt) | [VBA](VBA/0278.form.cls) |  |
| Trip Hotels | [Access](Forms/0279.txt) | [VBA](VBA/0279.form.cls) |  |
| trip_grafik | [Access](Forms/0280.txt) | [VBA](VBA/0280.form.cls) |  |
| Trips | [Access](Forms/0281.txt) | [VBA](VBA/0281.form.cls) | Form.Trips List |
| Trips Find | [Access](Forms/0282.txt) | [VBA](VBA/0282.form.cls) |  |
| Trips List | [Access](Forms/0283.txt) | [VBA](VBA/0283.form.cls) |  |
| Units | [Access](Forms/0284.txt) | [VBA](VBA/0284.form.cls) | Form.Units editor |
| Units editor | [Access](Forms/0285.txt) | [VBA](VBA/0285.form.cls) |  |
| Users Editor | [Access](Forms/0286.txt) | [VBA](VBA/0286.form.cls) |  |
| Users List | [Access](Forms/0287.txt) | [VBA](VBA/0287.form.cls) | Form.Users Editor |
| Users password | [Access](Forms/0288.txt) | [VBA](VBA/0288.form.cls) |  |
| Users Rights | [Access](Forms/0289.txt) | [VBA](VBA/0289.form.cls) |  |
| Users Rights Add | [Access](Forms/0290.txt) | [VBA](VBA/0290.form.cls) |  |
| Wait please | [Access](Forms/0291.txt) | [VBA](VBA/0291.form.cls) |  |
| Wait please lonely | [Access](Forms/0292.txt) | [VBA](VBA/0292.form.cls) |  |

## Самостоятельные модули VBA

| Модуль | Тип | Файл |
| --- | --- | --- |
| Сумма прописью | Стандартный модуль | [VBA](VBA/0001.bas) |
| basRegistry | Стандартный модуль | [VBA](VBA/0002.bas) |
| basReportStringLast | Стандартный модуль | [VBA](VBA/0003.bas) |
| Check_Attach_Table | Стандартный модуль | [VBA](VBA/0004.bas) |
| Clients | Стандартный модуль | [VBA](VBA/0005.bas) |
| Clipboard | Стандартный модуль | [VBA](VBA/0006.bas) |
| CloseButton | Класс | [VBA](VBA/0007.cls) |
| Contacts | Стандартный модуль | [VBA](VBA/0008.bas) |
| Contracts | Стандартный модуль | [VBA](VBA/0009.bas) |
| DialogsFiles | Стандартный модуль | [VBA](VBA/0010.bas) |
| Events | Стандартный модуль | [VBA](VBA/0011.bas) |
| Ext FunctionLibacc++ | Стандартный модуль | [VBA](VBA/0012.bas) |
| FileHandler | Стандартный модуль | [VBA](VBA/0013.bas) |
| FormsLibrary | Стандартный модуль | [VBA](VBA/0014.bas) |
| FormTransrorm | Стандартный модуль | [VBA](VBA/0015.bas) |
| Global_Var | Стандартный модуль | [VBA](VBA/0016.bas) |
| iAcc | Класс | [VBA](VBA/0017.cls) |
| iAddress | Класс | [VBA](VBA/0018.cls) |
| iAlarm | Класс | [VBA](VBA/0019.cls) |
| iClient | Класс | [VBA](VBA/0020.cls) |
| iCn | Класс | [VBA](VBA/0021.cls) |
| iCompany | Класс | [VBA](VBA/0022.cls) |
| iCompany_acc | Класс | [VBA](VBA/0023.cls) |
| iContact | Класс | [VBA](VBA/0024.cls) |
| iCurrency | Класс | [VBA](VBA/0025.cls) |
| iEntry | Класс | [VBA](VBA/0026.cls) |
| iFormat | Класс | [VBA](VBA/0027.cls) |
| ImportPrice | Стандартный модуль | [VBA](VBA/0028.bas) |
| InstalldBase | Стандартный модуль | [VBA](VBA/0029.bas) |
| Invoices | Стандартный модуль | [VBA](VBA/0030.bas) |
| iParam | Класс | [VBA](VBA/0031.cls) |
| iProduct | Класс | [VBA](VBA/0032.cls) |
| iRate | Класс | [VBA](VBA/0033.cls) |
| iSupplier | Класс | [VBA](VBA/0034.cls) |
| iUser | Класс | [VBA](VBA/0035.cls) |
| Offers | Стандартный модуль | [VBA](VBA/0036.bas) |
| Po | Стандартный модуль | [VBA](VBA/0037.bas) |
| Print Report | Стандартный модуль | [VBA](VBA/0038.bas) |
| Product | Стандартный модуль | [VBA](VBA/0039.bas) |
| ServBase | Стандартный модуль | [VBA](VBA/0040.bas) |
| SQL_tools | Стандартный модуль | [VBA](VBA/0041.bas) |
| Stock_remains *(вне анализа)* | Стандартный модуль | [VBA](VBA/0042.bas) |
| Stock_reserves *(вне анализа)* | Стандартный модуль | [VBA](VBA/0043.bas) |
| Stock_user_funcs *(вне анализа)* | Стандартный модуль | [VBA](VBA/0044.bas) |
| Units | Стандартный модуль | [VBA](VBA/0045.bas) |
| UserLib | Стандартный модуль | [VBA](VBA/0046.bas) |
| WindowsAPI | Стандартный модуль | [VBA](VBA/0047.bas) |

## Запросы

| Запрос | Форма или отметка | SQL |
| --- | --- | --- |
| ~sq_cAg report edit~sq_cList | Ag report edit | [SQL](Queries/0001.sql) |
| ~sq_cAg report edit~sq_cList2 | Ag report edit | [SQL](Queries/0002.sql) |
| ~sq_cAg report edit~sq_cList3 | Ag report edit | [SQL](Queries/0003.sql) |
| ~sq_cAg reports~sq_cList | Ag reports | [SQL](Queries/0004.sql) |
| ~sq_cAg reports~sq_cList2 | Ag reports | [SQL](Queries/0005.sql) |
| ~sq_cAg reports~sq_cList3 | Ag reports | [SQL](Queries/0006.sql) |
| ~sq_cAg reports1~sq_cList1 | Кандидат в владельцы — Ag reports1 | [SQL](Queries/0007.sql) |
| ~sq_cAg reports1~sq_cList2 | Кандидат в владельцы — Ag reports1 | [SQL](Queries/0008.sql) |
| ~sq_cAg reports1~sq_cList3 | Кандидат в владельцы — Ag reports1 | [SQL](Queries/0009.sql) |
| ~sq_calbase_params~sq_cparam_groupF | albase_params | [SQL](Queries/0010.sql) |
| ~sq_cBank Conpany Editor~sq_cbase_currencyid | Bank Conpany Editor | [SQL](Queries/0011.sql) |
| ~sq_cBank Editor~sq_caccid | Bank Editor | [SQL](Queries/0012.sql) |
| ~sq_cBank Editor~sq_ccompanyid | Bank Editor | [SQL](Queries/0013.sql) |
| ~sq_cBank Editor~sq_ccurrencyid | Bank Editor | [SQL](Queries/0014.sql) |
| ~sq_cBank List~sq_cBanks | Bank List | [SQL](Queries/0015.sql) |
| ~sq_cBank List~sq_ccompanyid | Bank List | [SQL](Queries/0016.sql) |
| ~sq_cBank List~sq_cList | Bank List | [SQL](Queries/0017.sql) |
| ~sq_cBank Operation groups~sq_clist | Bank Operation groups | [SQL](Queries/0018.sql) |
| ~sq_cBank Operation types editor~sq_caccid_d | Bank Operation types editor | [SQL](Queries/0019.sql) |
| ~sq_cBank Operation types editor~sq_caccid_d2 | Bank Operation types editor | [SQL](Queries/0020.sql) |
| ~sq_cBank Operation types editor~sq_caccid_k | Bank Operation types editor | [SQL](Queries/0021.sql) |
| ~sq_cBank Operation types editor~sq_caccid_k2 | Bank Operation types editor | [SQL](Queries/0022.sql) |
| ~sq_cBank Operation types editor~sq_ctableid | Bank Operation types editor | [SQL](Queries/0023.sql) |
| ~sq_cBank Operation types~sq_cList | Bank Operation types | [SQL](Queries/0024.sql) |
| ~sq_cBank Operation types~sq_coper_groupid | Bank Operation types | [SQL](Queries/0025.sql) |
| ~sq_cBank Select document~sq_ctableid | Bank Select document | [SQL](Queries/0026.sql) |
| ~sq_cBank Statement editor~sq_coper_groupid | Bank Statement editor | [SQL](Queries/0027.sql) |
| ~sq_cBank Statement editor~sq_coper_typeid | Bank Statement editor | [SQL](Queries/0028.sql) |
| ~sq_cBank Statement~sq_cList | Bank Statement | [SQL](Queries/0029.sql) |
| ~sq_cBill add to invoice~sq_cBillList | Bill add to invoice | [SQL](Queries/0030.sql) |
| ~sq_cBill add to invoice~sq_cList | Bill add to invoice | [SQL](Queries/0031.sql) |
| ~sq_cBill~sq_ccurrencyid | Bill | [SQL](Queries/0032.sql) |
| ~sq_cBill~sq_csold_toid | Bill | [SQL](Queries/0033.sql) |
| ~sq_cBo~sq_cList | Bo | [SQL](Queries/0034.sql) |
| ~sq_cBookkeeper menu~sq_cCEList | Bookkeeper menu | [SQL](Queries/0035.sql) |
| ~sq_cBookkeeper menu~sq_ccompanyid | Bookkeeper menu | [SQL](Queries/0036.sql) |
| ~sq_cBookkeeper Project card bill~sq_csupplierid | Bookkeeper Project card bill | [SQL](Queries/0037.sql) |
| ~sq_cBookkeeper Project card supp~sq_csupplierid | Bookkeeper Project card supp | [SQL](Queries/0038.sql) |
| ~sq_cBookkeeper Project card~sq_cAddExp | Bookkeeper Project card | [SQL](Queries/0039.sql) |
| ~sq_cBookkeeper Project card~sq_cbill | Bookkeeper Project card | [SQL](Queries/0040.sql) |
| ~sq_cBookkeeper Project card~sq_cConfigurations | Bookkeeper Project card | [SQL](Queries/0041.sql) |
| ~sq_cBookkeeper Project card~sq_ccontract_paym | Bookkeeper Project card | [SQL](Queries/0042.sql) |
| ~sq_cBookkeeper Project card~sq_cconv | Bookkeeper Project card | [SQL](Queries/0043.sql) |
| ~sq_cBookkeeper Project card~sq_ccurrencyid | Bookkeeper Project card | [SQL](Queries/0044.sql) |
| ~sq_cBookkeeper Project card~sq_cout | Bookkeeper Project card | [SQL](Queries/0045.sql) |
| ~sq_cBookkeeper Project card~sq_cSAF | Bookkeeper Project card | [SQL](Queries/0046.sql) |
| ~sq_cBookkeeper Project card~sq_csupp | Bookkeeper Project card | [SQL](Queries/0047.sql) |
| ~sq_cBookkeeper Projects subform~sq_ccompanyid | Bookkeeper Projects subform | [SQL](Queries/0048.sql) |
| ~sq_cBug Report subform1~sq_cbug_state *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0049.sql) |
| ~sq_cBug Report subform1~sq_cbug_type *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0050.sql) |
| ~sq_cBug Report subform1~sq_cform_name *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0051.sql) |
| ~sq_cBug Report subform1~sq_cmodule_name *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0052.sql) |
| ~sq_cBug Report subform1~sq_cuserid *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0053.sql) |
| ~sq_cBug Report subform2~sq_cuserid *(вне анализа)* | Bug Report subform2 | [SQL](Queries/0054.sql) |
| ~sq_cBug Report~sq_cList *(вне анализа)* | Bug Report | [SQL](Queries/0055.sql) |
| ~sq_cBug Report~sq_cList2 *(вне анализа)* | Bug Report | [SQL](Queries/0056.sql) |
| ~sq_cClient Add City~sq_cprefix | Client Add City | [SQL](Queries/0057.sql) |
| ~sq_cClient Add City~sq_cprefix2 | Client Add City | [SQL](Queries/0058.sql) |
| ~sq_cClient Add City~sq_cprefix3 | Client Add City | [SQL](Queries/0059.sql) |
| ~sq_cClient Add City~sq_cregionid | Client Add City | [SQL](Queries/0060.sql) |
| ~sq_cClient Add Region~sq_ccountryid | Client Add Region | [SQL](Queries/0061.sql) |
| ~sq_cClient Add Street~sq_ccityid | Client Add Street | [SQL](Queries/0062.sql) |
| ~sq_cClient Add Street~sq_cprefix | Client Add Street | [SQL](Queries/0063.sql) |
| ~sq_cClient Add Street~sq_cprefix2 | Client Add Street | [SQL](Queries/0064.sql) |
| ~sq_cClient Add Street~sq_cprefix3 | Client Add Street | [SQL](Queries/0065.sql) |
| ~sq_cClient Address~sq_cCityList | Client Address | [SQL](Queries/0066.sql) |
| ~sq_cClient Address~sq_cCountryList | Client Address | [SQL](Queries/0067.sql) |
| ~sq_cClient Address~sq_cRegionList | Client Address | [SQL](Queries/0068.sql) |
| ~sq_cClient Address~sq_cStreetList | Client Address | [SQL](Queries/0069.sql) |
| ~sq_cClient Contacts 123~sq_cClient Contacts Facts | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0070.sql) |
| ~sq_cClient Contacts 123~sq_cClient Contscts Competitors | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0071.sql) |
| ~sq_cClient Contacts 123~sq_cClient Contscts Complements | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0072.sql) |
| ~sq_cClient Contacts 123~sq_cdepartment | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0073.sql) |
| ~sq_cClient Contacts 123~sq_cDepList | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0074.sql) |
| ~sq_cClient Contacts 123~sq_cList | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0075.sql) |
| ~sq_cClient Contacts 123~sq_cprefix | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0076.sql) |
| ~sq_cClient Contacts 123~sq_cprefix_eng | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0077.sql) |
| ~sq_cClient Contacts 123~sq_cprefix_ukr | Кандидат в владельцы — Client Contacts 123 | [SQL](Queries/0078.sql) |
| ~sq_cClient Contacts Interests~sq_cinterestid | Client Contacts Interests | [SQL](Queries/0079.sql) |
| ~sq_cClient Contacts new~sq_cClient Contacts Facts | Client Contacts new | [SQL](Queries/0080.sql) |
| ~sq_cClient Contacts new~sq_cClient Contscts Competitors | Client Contacts new | [SQL](Queries/0081.sql) |
| ~sq_cClient Contacts new~sq_cClient Contscts Complements | Client Contacts new | [SQL](Queries/0082.sql) |
| ~sq_cClient Contacts new~sq_cdepartment | Client Contacts new | [SQL](Queries/0083.sql) |
| ~sq_cClient Contacts new~sq_cDepList | Client Contacts new | [SQL](Queries/0084.sql) |
| ~sq_cClient Contacts new~sq_cList | Client Contacts new | [SQL](Queries/0085.sql) |
| ~sq_cClient Contacts new~sq_cprefix | Client Contacts new | [SQL](Queries/0086.sql) |
| ~sq_cClient Contacts new~sq_cprefix_eng | Client Contacts new | [SQL](Queries/0087.sql) |
| ~sq_cClient Contacts new~sq_cprefix_ukr | Client Contacts new | [SQL](Queries/0088.sql) |
| ~sq_cClient Contacts Select Event~sq_cfact_group | Client Contacts Select Event | [SQL](Queries/0089.sql) |
| ~sq_cClient Contacts Select Event~sq_cfactid | Client Contacts Select Event | [SQL](Queries/0090.sql) |
| ~sq_cClient Contacts Select Event~sq_cuserid | Client Contacts Select Event | [SQL](Queries/0091.sql) |
| ~sq_cClient Contacts~sq_cClient Contacts Facts | Client Contacts | [SQL](Queries/0092.sql) |
| ~sq_cClient Contacts~sq_cClient Contscts Competitors | Client Contacts | [SQL](Queries/0093.sql) |
| ~sq_cClient Contacts~sq_cClient Contscts Complements | Client Contacts | [SQL](Queries/0094.sql) |
| ~sq_cClient Contacts~sq_cdepartment | Client Contacts | [SQL](Queries/0095.sql) |
| ~sq_cClient Contacts~sq_cDepList | Client Contacts | [SQL](Queries/0096.sql) |
| ~sq_cClient Contacts~sq_cList | Client Contacts | [SQL](Queries/0097.sql) |
| ~sq_cClient Contacts~sq_cprefix | Client Contacts | [SQL](Queries/0098.sql) |
| ~sq_cClient Contacts~sq_cprefix_eng | Client Contacts | [SQL](Queries/0099.sql) |
| ~sq_cClient Contacts~sq_cprefix_ukr | Client Contacts | [SQL](Queries/0100.sql) |
| ~sq_cClient Contscts Competitors~sq_ceqid | Client Contscts Competitors | [SQL](Queries/0101.sql) |
| ~sq_cClient Contscts Complements~sq_ceqid | Client Contscts Complements | [SQL](Queries/0102.sql) |
| ~sq_cClient documents~sq_cauthorid | Client documents | [SQL](Queries/0103.sql) |
| ~sq_cClient Editor~sq_cat_group | Client Editor | [SQL](Queries/0104.sql) |
| ~sq_cClient Editor~sq_coccupationid | Client Editor | [SQL](Queries/0105.sql) |
| ~sq_cClients and Contacts Find~sq_cEquipment1 | Clients and Contacts Find | [SQL](Queries/0106.sql) |
| ~sq_cClients and Contacts Find~sq_cEquipment2 | Clients and Contacts Find | [SQL](Queries/0107.sql) |
| ~sq_cClients and Contacts Find~sq_cEquipment3 | Clients and Contacts Find | [SQL](Queries/0108.sql) |
| ~sq_cClients and Contacts Find~sq_cministryid | Clients and Contacts Find | [SQL](Queries/0109.sql) |
| ~sq_cClients and Contacts Find~sq_coccupationid | Clients and Contacts Find | [SQL](Queries/0110.sql) |
| ~sq_cCompetitors~sq_cEqType1 | Competitors | [SQL](Queries/0111.sql) |
| ~sq_cCompetitors~sq_cEqType2 | Competitors | [SQL](Queries/0112.sql) |
| ~sq_cCompetitors~sq_cEqType3 | Competitors | [SQL](Queries/0113.sql) |
| ~sq_cContacts Event Editor~sq_cfact_group | Contacts Event Editor | [SQL](Queries/0114.sql) |
| ~sq_cContacts Event Editor~sq_cuserid | Contacts Event Editor | [SQL](Queries/0115.sql) |
| ~sq_cContacts Events~sq_cfact_group | Contacts Events | [SQL](Queries/0116.sql) |
| ~sq_cContacts Events~sq_cfactid | Contacts Events | [SQL](Queries/0117.sql) |
| ~sq_cContacts Events~sq_cuserid | Contacts Events | [SQL](Queries/0118.sql) |
| ~sq_cContract_details~sq_cunit | Contract_details | [SQL](Queries/0119.sql) |
| ~sq_cContract_grpups~sq_cunits | Contract_grpups | [SQL](Queries/0120.sql) |
| ~sq_cContract~sq_ccomp_accid | Contract | [SQL](Queries/0121.sql) |
| ~sq_cContract~sq_ccompanyid | Contract | [SQL](Queries/0122.sql) |
| ~sq_cContract~sq_cContract_grpups | Contract | [SQL](Queries/0123.sql) |
| ~sq_cContract~sq_ccurrencyid | Contract | [SQL](Queries/0124.sql) |
| ~sq_cContract~sq_cInvoiceList | Contract | [SQL](Queries/0125.sql) |
| ~sq_cContract~sq_clangid | Contract | [SQL](Queries/0126.sql) |
| ~sq_cContract~sq_cprint_currency | Contract | [SQL](Queries/0127.sql) |
| ~sq_cCSO Changed~sq_csourceid | CSO Changed | [SQL](Queries/0128.sql) |
| ~sq_cCSO Editor~sq_ccompanyid | CSO Editor | [SQL](Queries/0129.sql) |
| ~sq_cCSO Editor~sq_cCSO_EngList | CSO Editor | [SQL](Queries/0130.sql) |
| ~sq_cCSO Editor~sq_cEngList | CSO Editor | [SQL](Queries/0131.sql) |
| ~sq_cCSO Editor~sq_cevalid | CSO Editor | [SQL](Queries/0132.sql) |
| ~sq_cCSO Editor~sq_chandlingid | CSO Editor | [SQL](Queries/0133.sql) |
| ~sq_cCSO Editor~sq_cListCh | CSO Editor | [SQL](Queries/0134.sql) |
| ~sq_cCSO Editor~sq_cListRec | CSO Editor | [SQL](Queries/0135.sql) |
| ~sq_cCSO Editor~sq_cListVisits | CSO Editor | [SQL](Queries/0136.sql) |
| ~sq_cCSO Editor~sq_creviewid | CSO Editor | [SQL](Queries/0137.sql) |
| ~sq_cCSO Editor~sq_cserv_typeid | CSO Editor | [SQL](Queries/0138.sql) |
| ~sq_cCurrency Rates~sq_ccurr_from | Currency Rates | [SQL](Queries/0139.sql) |
| ~sq_cCurrency Rates~sq_ccurr_to | Currency Rates | [SQL](Queries/0140.sql) |
| ~sq_cDelivery list subform~sq_cSuppliers | Delivery list subform | [SQL](Queries/0141.sql) |
| ~sq_cDelivery list~sq_cList | Delivery list | [SQL](Queries/0142.sql) |
| ~sq_cDelivery list~sq_cList2 | Delivery list | [SQL](Queries/0143.sql) |
| ~sq_cDelivery~sq_cList | Delivery | [SQL](Queries/0144.sql) |
| ~sq_cDelivery~sq_cnotes | Delivery | [SQL](Queries/0145.sql) |
| ~sq_cDogovor~sq_ccomp_accid | Dogovor | [SQL](Queries/0146.sql) |
| ~sq_cDogovor~sq_ccompanyid | Dogovor | [SQL](Queries/0147.sql) |
| ~sq_cDogovor~sq_cContract_grpups | Dogovor | [SQL](Queries/0148.sql) |
| ~sq_cDogovor~sq_ccurrencyid | Dogovor | [SQL](Queries/0149.sql) |
| ~sq_cDogovor~sq_cInvoiceList | Dogovor | [SQL](Queries/0150.sql) |
| ~sq_cDogovor~sq_cprint_currency | Dogovor | [SQL](Queries/0151.sql) |
| ~sq_cFunnel quarters subform~sq_cproject_status1 | Funnel quarters subform | [SQL](Queries/0152.sql) |
| ~sq_cFunnel quarters subform~sq_cproject_status2 | Funnel quarters subform | [SQL](Queries/0153.sql) |
| ~sq_cFunnel quarters subform~sq_cproject_status3 | Funnel quarters subform | [SQL](Queries/0154.sql) |
| ~sq_cFunnel quarters subform~sq_csupplier | Funnel quarters subform | [SQL](Queries/0155.sql) |
| ~sq_cFunnel quarters~sq_cList | Funnel quarters | [SQL](Queries/0156.sql) |
| ~sq_cFunnel subform~sq_cproject_status1 | Funnel subform | [SQL](Queries/0157.sql) |
| ~sq_cFunnel subform~sq_cproject_status2 | Funnel subform | [SQL](Queries/0158.sql) |
| ~sq_cFunnel subform~sq_cproject_status3 | Funnel subform | [SQL](Queries/0159.sql) |
| ~sq_cFunnel subform~sq_csupplier | Funnel subform | [SQL](Queries/0160.sql) |
| ~sq_cGTD list subform~sq_cSuppliers | GTD list subform | [SQL](Queries/0161.sql) |
| ~sq_cGTD list~sq_cinvoices | GTD list | [SQL](Queries/0162.sql) |
| ~sq_cGTD list~sq_cList | GTD list | [SQL](Queries/0163.sql) |
| ~sq_cGTD list~sq_cRequests | GTD list | [SQL](Queries/0164.sql) |
| ~sq_cGTD new~sq_cList | GTD new | [SQL](Queries/0165.sql) |
| ~sq_cGTD new~sq_cList2 | GTD new | [SQL](Queries/0166.sql) |
| ~sq_cGTD paym details~sq_cList | GTD paym details | [SQL](Queries/0167.sql) |
| ~sq_cGTD paym subform~sq_ccurrencyid | GTD paym subform | [SQL](Queries/0168.sql) |
| ~sq_cGTD paym subform~sq_cdescription | GTD paym subform | [SQL](Queries/0169.sql) |
| ~sq_cGTD paym~sq_cList | GTD paym | [SQL](Queries/0170.sql) |
| ~sq_cGTD paym2~sq_cList | GTD paym2 | [SQL](Queries/0171.sql) |
| ~sq_cGTD subform~sq_ctaxcodeid | GTD subform | [SQL](Queries/0172.sql) |
| ~sq_cGTD~sq_cInvoices | GTD | [SQL](Queries/0173.sql) |
| ~sq_cGTD~sq_cList | GTD | [SQL](Queries/0174.sql) |
| ~sq_cGTD~sq_cRequests | GTD | [SQL](Queries/0175.sql) |
| ~sq_cInstall base Editor~sq_ccomplectid | Install base Editor | [SQL](Queries/0176.sql) |
| ~sq_cInstall base Editor~sq_ccontractid | Install base Editor | [SQL](Queries/0177.sql) |
| ~sq_cInstall base Editor~sq_cinstalled_userid | Install base Editor | [SQL](Queries/0178.sql) |
| ~sq_cInstall base Editor~sq_cInstalledListProducts | Install base Editor | [SQL](Queries/0179.sql) |
| ~sq_cInstall base Editor~sq_cinsteq_typeid1 | Install base Editor | [SQL](Queries/0180.sql) |
| ~sq_cInstall base Editor~sq_cinsteq_typeid2 | Install base Editor | [SQL](Queries/0181.sql) |
| ~sq_cInstall base Editor~sq_cinsteq_typeid3 | Install base Editor | [SQL](Queries/0182.sql) |
| ~sq_cInstall base Editor~sq_cinsteq_typeid4 | Install base Editor | [SQL](Queries/0183.sql) |
| ~sq_cInstall base Editor~sq_cprojectid | Install base Editor | [SQL](Queries/0184.sql) |
| ~sq_cInstall base Editor~sq_csold_userid | Install base Editor | [SQL](Queries/0185.sql) |
| ~sq_cInstall Base find~sq_cat_gname | Install Base find | [SQL](Queries/0186.sql) |
| ~sq_cInstall Base find~sq_ccityid | Install Base find | [SQL](Queries/0187.sql) |
| ~sq_cInstall Base find~sq_cInstalledBy | Install Base find | [SQL](Queries/0188.sql) |
| ~sq_cInstall Base find~sq_coccupationid | Install Base find | [SQL](Queries/0189.sql) |
| ~sq_cInstall Base find~sq_cOldModel_name | Install Base find | [SQL](Queries/0190.sql) |
| ~sq_cInstall Base find~sq_cSoldBy | Install Base find | [SQL](Queries/0191.sql) |
| ~sq_cInstall Base find~sq_cStreet | Install Base find | [SQL](Queries/0192.sql) |
| ~sq_cInstalled Select Eq Type~sq_cEqType1 | Installed Select Eq Type | [SQL](Queries/0193.sql) |
| ~sq_cInstalled Select Eq Type~sq_cEqType2 | Installed Select Eq Type | [SQL](Queries/0194.sql) |
| ~sq_cInstalled Select Eq Type~sq_cEqType3 | Installed Select Eq Type | [SQL](Queries/0195.sql) |
| ~sq_cInstalled Select Eq Type~sq_cEqType4 | Installed Select Eq Type | [SQL](Queries/0196.sql) |
| ~sq_cInstallrd List EditEqTypes~sq_cEqType1 | Installrd List EditEqTypes | [SQL](Queries/0197.sql) |
| ~sq_cInstallrd List EditEqTypes~sq_cEqType2 | Installrd List EditEqTypes | [SQL](Queries/0198.sql) |
| ~sq_cInstallrd List EditEqTypes~sq_cEqType3 | Installrd List EditEqTypes | [SQL](Queries/0199.sql) |
| ~sq_cInstallrd List EditEqTypes~sq_cEqType4 | Installrd List EditEqTypes | [SQL](Queries/0200.sql) |
| ~sq_cInstallrd List EditEqTypes~sq_csupplierid | Installrd List EditEqTypes | [SQL](Queries/0201.sql) |
| ~sq_cInvoice list subform~sq_ccompanyid | Invoice list subform | [SQL](Queries/0202.sql) |
| ~sq_cInvoice list subform~sq_cSuppliers | Invoice list subform | [SQL](Queries/0203.sql) |
| ~sq_cInvoice~sq_ccompanyid | Invoice | [SQL](Queries/0204.sql) |
| ~sq_cInvoice~sq_ccountryid | Invoice | [SQL](Queries/0205.sql) |
| ~sq_cInvoice~sq_ccurrencyid | Invoice | [SQL](Queries/0206.sql) |
| ~sq_cInvoice~sq_cList | Invoice | [SQL](Queries/0207.sql) |
| ~sq_cInvoice~sq_cList2 | Invoice | [SQL](Queries/0208.sql) |
| ~sq_cInvoice~sq_csupplierid | Invoice | [SQL](Queries/0209.sql) |
| ~sq_cISO Editor~sq_cISO_Users | ISO Editor | [SQL](Queries/0210.sql) |
| ~sq_cISO Editor~sq_cUsersList | ISO Editor | [SQL](Queries/0211.sql) |
| ~sq_cLog Book Subform~sq_ctable_id | Log Book Subform | [SQL](Queries/0212.sql) |
| ~sq_cLog Book Subform~sq_cuserid | Log Book Subform | [SQL](Queries/0213.sql) |
| ~sq_cLog book~sq_cList | Log book | [SQL](Queries/0214.sql) |
| ~sq_cOffer Import All pattern~sq_cList | Offer Import All pattern | [SQL](Queries/0215.sql) |
| ~sq_cOffer Import All~sq_cdoc_no | Offer Import All | [SQL](Queries/0216.sql) |
| ~sq_cOffer Import All~sq_cprefix | Offer Import All | [SQL](Queries/0217.sql) |
| ~sq_cOffer Import All~sq_csuffix | Offer Import All | [SQL](Queries/0218.sql) |
| ~sq_cOffer Import~sq_cdetails | Offer Import | [SQL](Queries/0219.sql) |
| ~sq_cOffer Import~sq_cdoc_no | Offer Import | [SQL](Queries/0220.sql) |
| ~sq_cOffer Import~sq_cprefix | Offer Import | [SQL](Queries/0221.sql) |
| ~sq_cOffer Import~sq_csuffix | Offer Import | [SQL](Queries/0222.sql) |
| ~sq_cOffer_CIP_SR_Add~sq_ccurrencyid | Offer_CIP_SR_Add | [SQL](Queries/0223.sql) |
| ~sq_cOffer_CIP_SR_SAF~sq_ccurrencyid | Offer_CIP_SR_SAF | [SQL](Queries/0224.sql) |
| ~sq_cOffer_CIP_SR~sq_cList | Offer_CIP_SR | [SQL](Queries/0225.sql) |
| ~sq_cOffer_CIP~sq_ccompanyid | Offer_CIP | [SQL](Queries/0226.sql) |
| ~sq_cOffer_CIP~sq_ccurrencyid | Offer_CIP | [SQL](Queries/0227.sql) |
| ~sq_cOffer_CIP~sq_cdelivery_to | Offer_CIP | [SQL](Queries/0228.sql) |
| ~sq_cOffer_CIP~sq_clogoid | Offer_CIP | [SQL](Queries/0229.sql) |
| ~sq_cOffer_CIP~sq_cOffer groгps | Offer_CIP | [SQL](Queries/0230.sql) |
| ~sq_cOffer_CIP~sq_cOffer_CIP_SR_Add | Offer_CIP | [SQL](Queries/0231.sql) |
| ~sq_cOffer_DDP_SR_Add~sq_ccurrencyid | Offer_DDP_SR_Add | [SQL](Queries/0232.sql) |
| ~sq_cOffer_DDP_SR~sq_cList | Offer_DDP_SR | [SQL](Queries/0233.sql) |
| ~sq_cOffer_DDP_subform~sq_cfooter_text | Offer_DDP_subform | [SQL](Queries/0234.sql) |
| ~sq_cOffer_DDP_subform~sq_coff_groupid | Offer_DDP_subform | [SQL](Queries/0235.sql) |
| ~sq_cOffer_DDP_subform~sq_cpl_id | Offer_DDP_subform | [SQL](Queries/0236.sql) |
| ~sq_cOffer_DDP_subform~sq_csupplierid | Offer_DDP_subform | [SQL](Queries/0237.sql) |
| ~sq_cOffer_DDP_taxes~sq_ctaxcodeid | Offer_DDP_taxes | [SQL](Queries/0238.sql) |
| ~sq_cOffer_DDP~sq_ccompanyid | Offer_DDP | [SQL](Queries/0239.sql) |
| ~sq_cOffer_DDP~sq_cComplaints | Offer_DDP | [SQL](Queries/0240.sql) |
| ~sq_cOffer_DDP~sq_ccurrencyid | Offer_DDP | [SQL](Queries/0241.sql) |
| ~sq_cOffer_DDP~sq_cdelivery_to | Offer_DDP | [SQL](Queries/0242.sql) |
| ~sq_cOffer_DDP~sq_clogoid | Offer_DDP | [SQL](Queries/0243.sql) |
| ~sq_cOffer_DDP~sq_cOffer groгps | Offer_DDP | [SQL](Queries/0244.sql) |
| ~sq_cOffer_DDP~sq_cOffer_DDP_SR_Add | Offer_DDP | [SQL](Queries/0245.sql) |
| ~sq_cOffer_DDP~sq_ctax_groups | Offer_DDP | [SQL](Queries/0246.sql) |
| ~sq_cOffer_DDP2 complaints~sq_cdestid | Offer_DDP2 complaints | [SQL](Queries/0247.sql) |
| ~sq_cOffer_DDP2_SR~sq_cList | Offer_DDP2_SR | [SQL](Queries/0248.sql) |
| ~sq_cOffer_DDP2~sq_ccompanyid | Offer_DDP2 | [SQL](Queries/0249.sql) |
| ~sq_cOffer_DDP2~sq_cComplaints | Offer_DDP2 | [SQL](Queries/0250.sql) |
| ~sq_cOffer_DDP2~sq_ccurrencyid | Offer_DDP2 | [SQL](Queries/0251.sql) |
| ~sq_cOffer_DDP2~sq_cdelivery_to | Offer_DDP2 | [SQL](Queries/0252.sql) |
| ~sq_cOffer_DDP2~sq_clogoid | Offer_DDP2 | [SQL](Queries/0253.sql) |
| ~sq_cOffer_DDP2~sq_cOffer groгps | Offer_DDP2 | [SQL](Queries/0254.sql) |
| ~sq_cOffer_DDP2~sq_cOffer_DDP_SR_Add | Offer_DDP2 | [SQL](Queries/0255.sql) |
| ~sq_cOffer_DDP2~sq_ctax_groups | Offer_DDP2 | [SQL](Queries/0256.sql) |
| ~sq_cOffer_DDP3~sq_ccompanyid | Offer_DDP3 | [SQL](Queries/0257.sql) |
| ~sq_cOffer_DDP3~sq_cComplaints | Offer_DDP3 | [SQL](Queries/0258.sql) |
| ~sq_cOffer_DDP3~sq_ccurrencyid | Offer_DDP3 | [SQL](Queries/0259.sql) |
| ~sq_cOffer_DDP3~sq_cdelivery_to | Offer_DDP3 | [SQL](Queries/0260.sql) |
| ~sq_cOffer_DDP3~sq_clogoid | Offer_DDP3 | [SQL](Queries/0261.sql) |
| ~sq_cOffer_DDP3~sq_cOffer groгps | Offer_DDP3 | [SQL](Queries/0262.sql) |
| ~sq_cOffer_DDP3~sq_cOffer_DDP_SR_Add | Offer_DDP3 | [SQL](Queries/0263.sql) |
| ~sq_cOffer_DDP3~sq_ctax_groups | Offer_DDP3 | [SQL](Queries/0264.sql) |
| ~sq_cPO contracts conditions~sq_cdescr2 | PO contracts conditions | [SQL](Queries/0265.sql) |
| ~sq_cPO contracts docs~sq_cdescription | PO contracts docs | [SQL](Queries/0266.sql) |
| ~sq_cPO contracts~sq_cList3 | PO contracts | [SQL](Queries/0267.sql) |
| ~sq_cPO contracts~sq_cList4 | PO contracts | [SQL](Queries/0268.sql) |
| ~sq_cPo list subform~sq_cSuppliers | Po list subform | [SQL](Queries/0269.sql) |
| ~sq_cPo list~sq_cList | Po list | [SQL](Queries/0270.sql) |
| ~sq_cPo list~sq_crequests | Po list | [SQL](Queries/0271.sql) |
| ~sq_cpo requests~sq_csub2 | po requests | [SQL](Queries/0272.sql) |
| ~sq_cpo requests~sq_csub3 | po requests | [SQL](Queries/0273.sql) |
| ~sq_cpo requests~sq_cSuppliers | po requests | [SQL](Queries/0274.sql) |
| ~sq_cPO~sq_cat_group | PO | [SQL](Queries/0275.sql) |
| ~sq_cPO~sq_cat_group2 | PO | [SQL](Queries/0276.sql) |
| ~sq_cPO~sq_ccurrencyid | PO | [SQL](Queries/0277.sql) |
| ~sq_cPO~sq_cList | PO | [SQL](Queries/0278.sql) |
| ~sq_cPO~sq_csupplierid | PO | [SQL](Queries/0279.sql) |
| ~sq_cprice editor bundle subform~sq_ccurrencyid | price editor bundle subform | [SQL](Queries/0280.sql) |
| ~sq_cprice editor bundle subform~sq_cpl_id | price editor bundle subform | [SQL](Queries/0281.sql) |
| ~sq_cprice editor bundle subform~sq_csupplierid | price editor bundle subform | [SQL](Queries/0282.sql) |
| ~sq_cprice editor Bundle~sq_ccurrencyid | price editor Bundle | [SQL](Queries/0283.sql) |
| ~sq_cprice editor Bundle~sq_chist_list | price editor Bundle | [SQL](Queries/0284.sql) |
| ~sq_cprice editor Bundle~sq_cpl_id | price editor Bundle | [SQL](Queries/0285.sql) |
| ~sq_cprice editor Bundle~sq_cprice editor bundle subform | price editor Bundle | [SQL](Queries/0286.sql) |
| ~sq_cprice editor Bundle~sq_csupplierid | price editor Bundle | [SQL](Queries/0287.sql) |
| ~sq_cprice editor DDP~sq_ccurrencyid | price editor DDP | [SQL](Queries/0288.sql) |
| ~sq_cprice editor DDP~sq_cpl_id | price editor DDP | [SQL](Queries/0289.sql) |
| ~sq_cprice editor DDP~sq_csupplierid | price editor DDP | [SQL](Queries/0290.sql) |
| ~sq_cprice editor DDP~sq_cunitid | price editor DDP | [SQL](Queries/0291.sql) |
| ~sq_cprice editor NET~sq_ccoo | price editor NET | [SQL](Queries/0292.sql) |
| ~sq_cprice editor NET~sq_ccurrencyid | price editor NET | [SQL](Queries/0293.sql) |
| ~sq_cprice editor NET~sq_cpl_id | price editor NET | [SQL](Queries/0294.sql) |
| ~sq_cprice editor NET~sq_csupplierid | price editor NET | [SQL](Queries/0295.sql) |
| ~sq_cprice editor NET~sq_ctaxcodeid | price editor NET | [SQL](Queries/0296.sql) |
| ~sq_cprice editor NET~sq_cunitid | price editor NET | [SQL](Queries/0297.sql) |
| ~sq_cPrice import~sq_cSupplier | Price import | [SQL](Queries/0298.sql) |
| ~sq_cprice list control subform~sq_cbrokerid | price list control subform | [SQL](Queries/0299.sql) |
| ~sq_cprice list~sq_cList | price list | [SQL](Queries/0300.sql) |
| ~sq_cProject competitors~sq_cListFrom | Project competitors | [SQL](Queries/0301.sql) |
| ~sq_cProject competitors~sq_cListTo | Project competitors | [SQL](Queries/0302.sql) |
| ~sq_cProject Editor~sq_cat_group | Project Editor | [SQL](Queries/0303.sql) |
| ~sq_cProject Editor~sq_csolution_level | Project Editor | [SQL](Queries/0304.sql) |
| ~sq_cProject List~sq_cList | Project List | [SQL](Queries/0305.sql) |
| ~sq_cProject SAF~sq_cList | Project SAF | [SQL](Queries/0306.sql) |
| ~sq_cProjects list subform~sq_cproject_status | Projects list subform | [SQL](Queries/0307.sql) |
| ~sq_cProjects market codes 2020~sq_cL1 *(вне анализа)* | Projects market codes 2020 | [SQL](Queries/0308.sql) |
| ~sq_cProjects market codes 2020~sq_cL2 *(вне анализа)* | Projects market codes 2020 | [SQL](Queries/0309.sql) |
| ~sq_cRequest add to invoice~sq_cBillList | Request add to invoice | [SQL](Queries/0310.sql) |
| ~sq_cRequest add to invoice~sq_cList | Request add to invoice | [SQL](Queries/0311.sql) |
| ~sq_cRequest list subform~sq_cCEList | Request list subform | [SQL](Queries/0312.sql) |
| ~sq_cRequest~sq_ceq | Request | [SQL](Queries/0313.sql) |
| ~sq_cRequest~sq_cList | Request | [SQL](Queries/0314.sql) |
| ~sq_cRequest~sq_cSuppliers | Request | [SQL](Queries/0315.sql) |
| ~sq_cServ Call Find Eq~sq_cList | Serv Call Find Eq | [SQL](Queries/0316.sql) |
| ~sq_cServ Calls Find~sq_ccompanyid | Serv Calls Find | [SQL](Queries/0317.sql) |
| ~sq_cServ Calls Find~sq_cengineerid | Serv Calls Find | [SQL](Queries/0318.sql) |
| ~sq_cServ Calls Find~sq_chandlingid | Serv Calls Find | [SQL](Queries/0319.sql) |
| ~sq_cServ Calls Find~sq_cproblemid | Serv Calls Find | [SQL](Queries/0320.sql) |
| ~sq_cServ Calls Find~sq_creplyid | Serv Calls Find | [SQL](Queries/0321.sql) |
| ~sq_cServ Calls Find~sq_cserv_typeid | Serv Calls Find | [SQL](Queries/0322.sql) |
| ~sq_cServ Editor~sq_ccompanyid | Serv Editor | [SQL](Queries/0323.sql) |
| ~sq_cServ Editor~sq_ccontractid | Serv Editor | [SQL](Queries/0324.sql) |
| ~sq_cServ Editor~sq_cdepartment | Serv Editor | [SQL](Queries/0325.sql) |
| ~sq_cServ Editor~sq_cinstalled_userid | Serv Editor | [SQL](Queries/0326.sql) |
| ~sq_cServ Editor~sq_cinsteq_typeid1 | Serv Editor | [SQL](Queries/0327.sql) |
| ~sq_cServ Editor~sq_cinsteq_typeid2 | Serv Editor | [SQL](Queries/0328.sql) |
| ~sq_cServ Editor~sq_cinsteq_typeid3 | Serv Editor | [SQL](Queries/0329.sql) |
| ~sq_cServ Editor~sq_cinsteq_typeid4 | Serv Editor | [SQL](Queries/0330.sql) |
| ~sq_cServ Editor~sq_cList | Serv Editor | [SQL](Queries/0331.sql) |
| ~sq_cServ Editor~sq_cprojectid | Serv Editor | [SQL](Queries/0332.sql) |
| ~sq_cServ Editor~sq_csold_userid | Serv Editor | [SQL](Queries/0333.sql) |
| ~sq_cServ History Subform~sq_ccontactid | Serv History Subform | [SQL](Queries/0334.sql) |
| ~sq_cServ History Subform~sq_cengineerid | Serv History Subform | [SQL](Queries/0335.sql) |
| ~sq_cServ History Subform~sq_chandlingid | Serv History Subform | [SQL](Queries/0336.sql) |
| ~sq_cServ History Subform~sq_cproblemid | Serv History Subform | [SQL](Queries/0337.sql) |
| ~sq_cServ History Subform~sq_creplyid | Serv History Subform | [SQL](Queries/0338.sql) |
| ~sq_cServ History Subform~sq_cserial_no | Serv History Subform | [SQL](Queries/0339.sql) |
| ~sq_cServ History Subform~sq_cserv_typeid | Serv History Subform | [SQL](Queries/0340.sql) |
| ~sq_cServ History~sq_cList | Serv History | [SQL](Queries/0341.sql) |
| ~sq_cServ Users History~sq_cCustomers | Serv Users History | [SQL](Queries/0342.sql) |
| ~sq_cServ Users History~sq_cDepList | Serv Users History | [SQL](Queries/0343.sql) |
| ~sq_cServ Users History~sq_cList | Serv Users History | [SQL](Queries/0344.sql) |
| ~sq_cSold equipment~sq_cList | Sold equipment | [SQL](Queries/0345.sql) |
| ~sq_cSpec list subform~sq_cdelivery_over | Spec list subform | [SQL](Queries/0346.sql) |
| ~sq_cSpec~sq_cinvoices | Spec | [SQL](Queries/0347.sql) |
| ~sq_cSpec~sq_cList | Spec | [SQL](Queries/0348.sql) |
| ~sq_cSpec~sq_cList2 | Spec | [SQL](Queries/0349.sql) |
| ~sq_cSpec~sq_cListG_X | Spec | [SQL](Queries/0350.sql) |
| ~sq_cSpec~sq_cListG_Y | Spec | [SQL](Queries/0351.sql) |
| ~sq_cSpec~sq_cListY | Spec | [SQL](Queries/0352.sql) |
| ~sq_cSubscribe editor~sq_csubscribe_type_id | Subscribe editor | [SQL](Queries/0353.sql) |
| ~sq_cSubscribe editor~sq_cuserid | Subscribe editor | [SQL](Queries/0354.sql) |
| ~sq_cSubscriptions~sq_cList | Subscriptions | [SQL](Queries/0355.sql) |
| ~sq_cSubscriptions~sq_cuserid | Subscriptions | [SQL](Queries/0356.sql) |
| ~sq_cSuppliers Editor~sq_ccurrencyid | Suppliers Editor | [SQL](Queries/0357.sql) |
| ~sq_cSuppliers paym editor~sq_cGTD | Suppliers paym editor | [SQL](Queries/0358.sql) |
| ~sq_cSuppliers paym editor~sq_cList | Suppliers paym editor | [SQL](Queries/0359.sql) |
| ~sq_cSuppliers paym editor~sq_cList2 | Suppliers paym editor | [SQL](Queries/0360.sql) |
| ~sq_cSuppliers paym sel inv~sq_cList | Suppliers paym sel inv | [SQL](Queries/0361.sql) |
| ~sq_cSuppliers paym sel spec~sq_cList | Suppliers paym sel spec | [SQL](Queries/0362.sql) |
| ~sq_cTrip Editor Docs~sq_ctrip_docid | Trip Editor Docs | [SQL](Queries/0363.sql) |
| ~sq_cTrip Editor~sq_ccompanyid | Trip Editor | [SQL](Queries/0364.sql) |
| ~sq_cTrip Editor~sq_cContacts0 | Trip Editor | [SQL](Queries/0365.sql) |
| ~sq_cTrip Editor~sq_cContacts1 | Trip Editor | [SQL](Queries/0366.sql) |
| ~sq_cTrip Editor~sq_cContacts2 | Trip Editor | [SQL](Queries/0367.sql) |
| ~sq_cTrip Editor~sq_cDocs0 | Trip Editor | [SQL](Queries/0368.sql) |
| ~sq_cTrip Editor~sq_cDocs1 | Trip Editor | [SQL](Queries/0369.sql) |
| ~sq_cTrip Editor~sq_cDocs2 | Trip Editor | [SQL](Queries/0370.sql) |
| ~sq_cTrip Editor~sq_cemployeeid | Trip Editor | [SQL](Queries/0371.sql) |
| ~sq_cTrip Editor~sq_cHotels | Trip Editor | [SQL](Queries/0372.sql) |
| ~sq_cTrip Employee~sq_clist | Trip Employee | [SQL](Queries/0373.sql) |
| ~sq_cTrip Hotels~sq_chotelid | Trip Hotels | [SQL](Queries/0374.sql) |
| ~sq_cTrips Find~sq_ccompanyid | Trips Find | [SQL](Queries/0375.sql) |
| ~sq_cTrips Find~sq_cemployeeid | Trips Find | [SQL](Queries/0376.sql) |
| ~sq_cTrips~sq_cList | Trips | [SQL](Queries/0377.sql) |
| ~sq_cUnits~sq_cList | Units | [SQL](Queries/0378.sql) |
| ~sq_cUnits~sq_cUnitsEditor | Units | [SQL](Queries/0379.sql) |
| ~sq_cUsers List~sq_cListUser | Users List | [SQL](Queries/0380.sql) |
| ~sq_cUsers Rights Add~sq_cModuleList | Users Rights Add | [SQL](Queries/0381.sql) |
| ~sq_cUsers Rights Add~sq_cModuleRList | Users Rights Add | [SQL](Queries/0382.sql) |
| ~sq_cUsers Rights~sq_cRightsList | Users Rights | [SQL](Queries/0383.sql) |
| ~sq_cUsers Rights~sq_cUserList | Users Rights | [SQL](Queries/0384.sql) |
| ~sq_dOrder form~sq_dsub | Служебное имя | [SQL](Queries/0385.sql) |
| ~sq_fAg report edit sub1 | Ag report edit sub1 | [SQL](Queries/0386.sql) |
| ~sq_fAg report edit sub2 | Ag report edit sub2 | [SQL](Queries/0387.sql) |
| ~sq_fAg report edit sub3 | Ag report edit sub3 | [SQL](Queries/0388.sql) |
| ~sq_fAg reports subform | Ag reports subform | [SQL](Queries/0389.sql) |
| ~sq_falbase_params | albase_params | [SQL](Queries/0390.sql) |
| ~sq_fBank List subform | Bank List subform | [SQL](Queries/0391.sql) |
| ~sq_fBank Operation groups subform | Bank Operation groups subform | [SQL](Queries/0392.sql) |
| ~sq_fBank Operation types subform | Bank Operation types subform | [SQL](Queries/0393.sql) |
| ~sq_fBank Statement subform | Bank Statement subform | [SQL](Queries/0394.sql) |
| ~sq_fBill add to invoice subform | Bill add to invoice subform | [SQL](Queries/0395.sql) |
| ~sq_fBill subform | Bill subform | [SQL](Queries/0396.sql) |
| ~sq_fBookkeeper Project card addexp | Bookkeeper Project card addexp | [SQL](Queries/0397.sql) |
| ~sq_fBookkeeper Project card bill | Bookkeeper Project card bill | [SQL](Queries/0398.sql) |
| ~sq_fBookkeeper Project card conv | Bookkeeper Project card conv | [SQL](Queries/0399.sql) |
| ~sq_fBookkeeper Project card out | Bookkeeper Project card out | [SQL](Queries/0400.sql) |
| ~sq_fBookkeeper Project card paym | Bookkeeper Project card paym | [SQL](Queries/0401.sql) |
| ~sq_fBookkeeper Project card saf | Bookkeeper Project card saf | [SQL](Queries/0402.sql) |
| ~sq_fBookkeeper Project card supp | Bookkeeper Project card supp | [SQL](Queries/0403.sql) |
| ~sq_fBug Report subform1 *(вне анализа)* | Bug Report subform1 | [SQL](Queries/0404.sql) |
| ~sq_fBug Report subform2 *(вне анализа)* | Bug Report subform2 | [SQL](Queries/0405.sql) |
| ~sq_fClient Add Country | Client Add Country | [SQL](Queries/0406.sql) |
| ~sq_fClient Contacts Facts | Client Contacts Facts | [SQL](Queries/0407.sql) |
| ~sq_fClient Contacts Interests | Client Contacts Interests | [SQL](Queries/0408.sql) |
| ~sq_fClient Contacts List | Client Contacts List | [SQL](Queries/0409.sql) |
| ~sq_fClient Contacts Select Event subform | Client Contacts Select Event subform | [SQL](Queries/0410.sql) |
| ~sq_fClient Contscts Competitors | Client Contscts Competitors | [SQL](Queries/0411.sql) |
| ~sq_fClient Contscts Complements | Client Contscts Complements | [SQL](Queries/0412.sql) |
| ~sq_fClient documents | Client documents | [SQL](Queries/0413.sql) |
| ~sq_fContacts Event Editor | Contacts Event Editor | [SQL](Queries/0414.sql) |
| ~sq_fContacts Events List | Contacts Events List | [SQL](Queries/0415.sql) |
| ~sq_fContacts Events subform | Contacts Events subform | [SQL](Queries/0416.sql) |
| ~sq_fContract schet | Contract schet | [SQL](Queries/0417.sql) |
| ~sq_fContract_details | Contract_details | [SQL](Queries/0418.sql) |
| ~sq_fContract_grpups | Contract_grpups | [SQL](Queries/0419.sql) |
| ~sq_fContracts List | Contracts List | [SQL](Queries/0420.sql) |
| ~sq_fCSO Changed | CSO Changed | [SQL](Queries/0421.sql) |
| ~sq_fCSO Recommend | CSO Recommend | [SQL](Queries/0422.sql) |
| ~sq_fCSO Visits | CSO Visits | [SQL](Queries/0423.sql) |
| ~sq_fCurrency Rates | Currency Rates | [SQL](Queries/0424.sql) |
| ~sq_fDelivery bundles | Delivery bundles | [SQL](Queries/0425.sql) |
| ~sq_fDelivery list details | Delivery list details | [SQL](Queries/0426.sql) |
| ~sq_fDelivery list subform | Delivery list subform | [SQL](Queries/0427.sql) |
| ~sq_fDelivery subform | Delivery subform | [SQL](Queries/0428.sql) |
| ~sq_fDogovor List | Dogovor List | [SQL](Queries/0429.sql) |
| ~sq_fFunnel quarters subform | Funnel quarters subform | [SQL](Queries/0430.sql) |
| ~sq_fGTD complects | GTD complects | [SQL](Queries/0431.sql) |
| ~sq_fGTD invoices | GTD invoices | [SQL](Queries/0432.sql) |
| ~sq_fGTD list invoices | GTD list invoices | [SQL](Queries/0433.sql) |
| ~sq_fGTD list requests | GTD list requests | [SQL](Queries/0434.sql) |
| ~sq_fGTD list subform | GTD list subform | [SQL](Queries/0435.sql) |
| ~sq_fGTD new requests | GTD new requests | [SQL](Queries/0436.sql) |
| ~sq_fGTD paym details subform | GTD paym details subform | [SQL](Queries/0437.sql) |
| ~sq_fGTD paym subform | GTD paym subform | [SQL](Queries/0438.sql) |
| ~sq_fGTD requests | GTD requests | [SQL](Queries/0439.sql) |
| ~sq_fGTD subform | GTD subform | [SQL](Queries/0440.sql) |
| ~sq_fHotels | Hotels | [SQL](Queries/0441.sql) |
| ~sq_fInstalled List Products | Installed List Products | [SQL](Queries/0442.sql) |
| ~sq_fInvoice bundles | Invoice bundles | [SQL](Queries/0443.sql) |
| ~sq_fInvoice list details | Invoice list details | [SQL](Queries/0444.sql) |
| ~sq_fInvoice subform | Invoice subform | [SQL](Queries/0445.sql) |
| ~sq_fISO Folders | ISO Folders | [SQL](Queries/0446.sql) |
| ~sq_fLog Book Subform | Log Book Subform | [SQL](Queries/0447.sql) |
| ~sq_fOffer Import All patterns | Offer Import All patterns | [SQL](Queries/0448.sql) |
| ~sq_fOffer Imrort details | Offer Imrort details | [SQL](Queries/0449.sql) |
| ~sq_fOffer_CIP_groгps | Offer_CIP_groгps | [SQL](Queries/0450.sql) |
| ~sq_fOffer_CIP_SR_Add | Offer_CIP_SR_Add | [SQL](Queries/0451.sql) |
| ~sq_fOffer_CIP_SR_SAF | Offer_CIP_SR_SAF | [SQL](Queries/0452.sql) |
| ~sq_fOffer_DDP_grpups | Offer_DDP_grpups | [SQL](Queries/0453.sql) |
| ~sq_fOffer_DDP_grpups3 | Offer_DDP_grpups3 | [SQL](Queries/0454.sql) |
| ~sq_fOffer_DDP_SR_Add | Offer_DDP_SR_Add | [SQL](Queries/0455.sql) |
| ~sq_fOffer_DDP_SR_SAF | Offer_DDP_SR_SAF | [SQL](Queries/0456.sql) |
| ~sq_fOffer_DDP_subform | Offer_DDP_subform | [SQL](Queries/0457.sql) |
| ~sq_fOffer_DDP_taxes | Offer_DDP_taxes | [SQL](Queries/0458.sql) |
| ~sq_fOffer_DDP2 complaints | Offer_DDP2 complaints | [SQL](Queries/0459.sql) |
| ~sq_fOffer_DDP2_grpups | Offer_DDP2_grpups | [SQL](Queries/0460.sql) |
| ~sq_fOffer_DDP2_SR_Add | Offer_DDP2_SR_Add | [SQL](Queries/0461.sql) |
| ~sq_fOffer_DDP2_SR_SAF | Offer_DDP2_SR_SAF | [SQL](Queries/0462.sql) |
| ~sq_fOffer_DDP3_grpups | Offer_DDP3_grpups | [SQL](Queries/0463.sql) |
| ~sq_fOffer_DDP3_subform | Offer_DDP3_subform | [SQL](Queries/0464.sql) |
| ~sq_fPO contracts conditions | PO contracts conditions | [SQL](Queries/0465.sql) |
| ~sq_fPO contracts docs | PO contracts docs | [SQL](Queries/0466.sql) |
| ~sq_fpo list requests | po list requests | [SQL](Queries/0467.sql) |
| ~sq_fpo requests sub2 | po requests sub2 | [SQL](Queries/0468.sql) |
| ~sq_fpo requests sub3 | po requests sub3 | [SQL](Queries/0469.sql) |
| ~sq_fPo subform | Po subform | [SQL](Queries/0470.sql) |
| ~sq_fprice editor bundle subform | price editor bundle subform | [SQL](Queries/0471.sql) |
| ~sq_fProject Details | Project Details | [SQL](Queries/0472.sql) |
| ~sq_fProject editor QList | Project editor QList | [SQL](Queries/0473.sql) |
| ~sq_fProject SAF_Add | Project SAF_Add | [SQL](Queries/0474.sql) |
| ~sq_fRequest add to invoice subform | Request add to invoice subform | [SQL](Queries/0475.sql) |
| ~sq_fRequest add to invoice subform2 | Request add to invoice subform2 | [SQL](Queries/0476.sql) |
| ~sq_fRequest eq | Request eq | [SQL](Queries/0477.sql) |
| ~sq_fRequest list subform | Request list subform | [SQL](Queries/0478.sql) |
| ~sq_fRequest PO List | Request PO List | [SQL](Queries/0479.sql) |
| ~sq_fServ Call events | Serv Call events | [SQL](Queries/0480.sql) |
| ~sq_fServ Editor Products | Serv Editor Products | [SQL](Queries/0481.sql) |
| ~sq_fServ History Subform | Serv History Subform | [SQL](Queries/0482.sql) |
| ~sq_fServ Users History subform | Serv Users History subform | [SQL](Queries/0483.sql) |
| ~sq_fsignatures | signatures | [SQL](Queries/0484.sql) |
| ~sq_fSold equipment subform | Sold equipment subform | [SQL](Queries/0485.sql) |
| ~sq_fSpec bundles | Spec bundles | [SQL](Queries/0486.sql) |
| ~sq_fSpec groups | Spec groups | [SQL](Queries/0487.sql) |
| ~sq_fSpec invoices | Spec invoices | [SQL](Queries/0488.sql) |
| ~sq_fSpec list orders | Spec list orders | [SQL](Queries/0489.sql) |
| ~sq_fSpec list requests | Spec list requests | [SQL](Queries/0490.sql) |
| ~sq_fSpec subform | Spec subform | [SQL](Queries/0491.sql) |
| ~sq_fSubscribe list | Subscribe list | [SQL](Queries/0492.sql) |
| ~sq_fSuppliers Editor | Suppliers Editor | [SQL](Queries/0493.sql) |
| ~sq_fSuppliers paym editor sub1 | Suppliers paym editor sub1 | [SQL](Queries/0494.sql) |
| ~sq_fSuppliers paym editor sub2 | Suppliers paym editor sub2 | [SQL](Queries/0495.sql) |
| ~sq_fSuppliers paym gtd | Suppliers paym gtd | [SQL](Queries/0496.sql) |
| ~sq_fSuppliers paym sel inv sub | Suppliers paym sel inv sub | [SQL](Queries/0497.sql) |
| ~sq_fSuppliers paym sel spec sub | Suppliers paym sel spec sub | [SQL](Queries/0498.sql) |
| ~sq_fTax codes | Tax codes | [SQL](Queries/0499.sql) |
| ~sq_fTrip Editor Contacts | Trip Editor Contacts | [SQL](Queries/0500.sql) |
| ~sq_fTrip Editor Docs | Trip Editor Docs | [SQL](Queries/0501.sql) |
| ~sq_fTrip Employee list | Trip Employee list | [SQL](Queries/0502.sql) |
| ~sq_fTrip Hotels | Trip Hotels | [SQL](Queries/0503.sql) |
| ~sq_ftrip_grafik | trip_grafik | [SQL](Queries/0504.sql) |
| ~sq_fTrips List | Trips List | [SQL](Queries/0505.sql) |
| ~sq_fUnits editor | Units editor | [SQL](Queries/0506.sql) |
| 1 Андрею (доля гос заказов) *(вне анализа)* | — | [SQL](Queries/0507.sql) |
| 1 Для Андрея *(вне анализа)* | — | [SQL](Queries/0508.sql) |
| 1 Для Лены LC users *(вне анализа)* | — | [SQL](Queries/0509.sql) |
| 1 Исправление себестоимости в ГТД *(вне анализа)* | — | [SQL](Queries/0510.sql) |
| 1 Саше КП 2019 е-мэйлы *(вне анализа)* | — | [SQL](Queries/0511.sql) |
| 1 Саше проекты 2024 *(вне анализа)* | — | [SQL](Queries/0512.sql) |
| 1 Саше CROSS *(вне анализа)* | — | [SQL](Queries/0513.sql) |
| 1 Саше req 2019 е-мэйлы *(вне анализа)* | — | [SQL](Queries/0514.sql) |
| 1 Саше serv calls 2019 е-мэйлы *(вне анализа)* | — | [SQL](Queries/0515.sql) |
| 1 Auto offer max fix *(вне анализа)* | — | [SQL](Queries/0516.sql) |
| 1 AutoOldPtojectsToCancel *(вне анализа)* | — | [SQL](Queries/0517.sql) |
| 1 AutoOldPtojectsToClose *(вне анализа)* | — | [SQL](Queries/0518.sql) |
| 1 C&S by quantity *(вне анализа)* | — | [SQL](Queries/0519.sql) |
| 1 Odders by sales and customers *(вне анализа)* | — | [SQL](Queries/0520.sql) |
| 1 pl *(вне анализа)* | — | [SQL](Queries/0521.sql) |
| 1 q Контрагенты адреса *(вне анализа)* | — | [SQL](Queries/0522.sql) |
| 1Наташе *(вне анализа)* | — | [SQL](Queries/0523.sql) |
| 2 Саше Offers 18 *(вне анализа)* | — | [SQL](Queries/0524.sql) |
| 2 Саше Offers 22-23 *(вне анализа)* | — | [SQL](Queries/0525.sql) |
| 2 Саше Req 18 *(вне анализа)* | — | [SQL](Queries/0526.sql) |
| 2 Саше Req 22-23 *(вне анализа)* | — | [SQL](Queries/0527.sql) |
| 2 Саше Serv *(вне анализа)* | — | [SQL](Queries/0528.sql) |
| 2 Саше Summary *(вне анализа)* | — | [SQL](Queries/0529.sql) |
| 2 Саше Tickets 18 *(вне анализа)* | — | [SQL](Queries/0530.sql) |
| 2 Саше Tickets 22 23 *(вне анализа)* | — | [SQL](Queries/0531.sql) |
| Автогенерация групп по PL | — | [SQL](Queries/0532.sql) |
| Ведомость Д | — | [SQL](Queries/0533.sql) |
| Ведомость К | — | [SQL](Queries/0534.sql) |
| для 1с установленное оборудование | — | [SQL](Queries/0535.sql) |
| Для Ирины | — | [SQL](Queries/0536.sql) |
| Для Легы Контакты с почтой | — | [SQL](Queries/0537.sql) |
| Для Лены | — | [SQL](Queries/0538.sql) |
| Для Нийи | — | [SQL](Queries/0539.sql) |
| Запрос1 | — | [SQL](Queries/0540.sql) |
| Запрос2 | — | [SQL](Queries/0541.sql) |
| Запрос3 | — | [SQL](Queries/0542.sql) |
| Запрос4 | — | [SQL](Queries/0543.sql) |
| Запрос5 | — | [SQL](Queries/0544.sql) |
| Запрос6 | — | [SQL](Queries/0545.sql) |
| Контроль проверки позиций в прайс-листе | — | [SQL](Queries/0546.sql) |
| Контроль проверки позиций в прайс-листе (Suppliers) | — | [SQL](Queries/0547.sql) |
| Начальные остатки - совпадения | — | [SQL](Queries/0548.sql) |
| я Чего нет в прайс-листе | — | [SQL](Queries/0549.sql) |
| яяяя Закупки по организациям | — | [SQL](Queries/0550.sql) |
| q Clients Contacts with e-mails | — | [SQL](Queries/0551.sql) |
| q Contacts Events | — | [SQL](Queries/0552.sql) |
| q Contacts Events is mark | — | [SQL](Queries/0553.sql) |
| q Contacts Labels print | — | [SQL](Queries/0554.sql) |
| q Cross users - rights | — | [SQL](Queries/0555.sql) |
| q Find Installed Equipment | — | [SQL](Queries/0556.sql) |
| q Invoice - Price analytic | — | [SQL](Queries/0557.sql) |
| q Invoice - Price analytic add | — | [SQL](Queries/0558.sql) |
| q Invoice - Price analytic add2 | — | [SQL](Queries/0559.sql) |
| q Invoice - Price check | — | [SQL](Queries/0560.sql) |
| q Invoice add print | — | [SQL](Queries/0561.sql) |
| q Invoice BALI print | — | [SQL](Queries/0562.sql) |
| q Invoice BALI print repeated | — | [SQL](Queries/0563.sql) |
| q Invoice List | — | [SQL](Queries/0564.sql) |
| q Invoice print | — | [SQL](Queries/0565.sql) |
| q LoginUserList | — | [SQL](Queries/0566.sql) |
| q Offer CIP print | — | [SQL](Queries/0567.sql) |
| q Offer DDP print | — | [SQL](Queries/0568.sql) |
| q Offer DDP2 print | — | [SQL](Queries/0569.sql) |
| q Operation log для Саши | — | [SQL](Queries/0570.sql) |
| q Order form print | — | [SQL](Queries/0571.sql) |
| q Order form specification print | — | [SQL](Queries/0572.sql) |
| q Order request Instruments | — | [SQL](Queries/0573.sql) |
| q PO contracts | — | [SQL](Queries/0574.sql) |
| q PO contracts orders | — | [SQL](Queries/0575.sql) |
| q PO contracts orders add | — | [SQL](Queries/0576.sql) |
| q PO LIst report | — | [SQL](Queries/0577.sql) |
| q Po requests | — | [SQL](Queries/0578.sql) |
| q Po requests currency | — | [SQL](Queries/0579.sql) |
| q Price difference | — | [SQL](Queries/0580.sql) |
| q Proforma print | — | [SQL](Queries/0581.sql) |
| q Project states | — | [SQL](Queries/0582.sql) |
| q Project states bookkeeper | — | [SQL](Queries/0583.sql) |
| q Project status change | — | [SQL](Queries/0584.sql) |
| q Spec List | — | [SQL](Queries/0585.sql) |
| q Spec magic list | — | [SQL](Queries/0586.sql) |
| q Specification CIP print | — | [SQL](Queries/0587.sql) |
| q Specification DDP print | — | [SQL](Queries/0588.sql) |
| q Specification print | — | [SQL](Queries/0589.sql) |
| q Stock full log | — | [SQL](Queries/0590.sql) |
| q Stock_remains_list | — | [SQL](Queries/0591.sql) |
| q Suppliers paym list | — | [SQL](Queries/0592.sql) |
| Query1 | — | [SQL](Queries/0593.sql) |
| Query2 for tsyc | — | [SQL](Queries/0594.sql) |
| Temp_обнуление export to shark | — | [SQL](Queries/0595.sql) |
| tmp Проба сделать шахматку | — | [SQL](Queries/0596.sql) |

## Таблицы

С источниками PostgreSQL в [дампе схемы](../albase_schema.backup) сопоставлены 190 из 193 ODBC-связей по полному имени. Для остальных совпадение в дампе не найдено. Результат по каждой связи записан в поле schemaDumpType каталога.

| Имя в Access | Тип | Источник | Объект в дампе |
| --- | --- | --- | --- |
| ag_rep | ODBC | public.ag_rep | TABLE |
| ag_rep_det | ODBC | public.ag_rep_det | TABLE |
| ag_rep_prj | ODBC | public.ag_rep_prj | TABLE |
| alarms | ODBC | public.alarms | TABLE |
| albase_params | ODBC | public.albase_params | TABLE |
| bank_details | ODBC | public.bank_details | TABLE |
| bank_oper_groups | ODBC | public.bank_oper_groups | TABLE |
| bank_oper_types | ODBC | public.bank_oper_types | TABLE |
| bank_st | ODBC | public.bank_st | TABLE |
| bill | ODBC | public.bill | TABLE |
| bill_det | ODBC | public.bill_det | TABLE |
| bug_report | ODBC | public.bug_report | TABLE |
| bug_report_actions | ODBC | public.bug_report_actions | TABLE |
| city | ODBC | public.city | TABLE |
| client_atgroup | ODBC | public.client_atgroup | TABLE |
| client_compeq | ODBC | public.client_compeq | TABLE |
| client_docs | ODBC | public.client_docs | TABLE |
| client_eq | ODBC | public.client_eq | TABLE |
| client_interests | ODBC | public.client_interests | TABLE |
| client_ministry | ODBC | public.client_ministry | TABLE |
| client_occupation | ODBC | public.client_occupation | TABLE |
| clients | ODBC | public.clients | TABLE |
| company | ODBC | public.company | TABLE |
| company_acc | ODBC | public.company_acc | TABLE |
| competitors | ODBC | public.competitors | TABLE |
| competitors_eq | ODBC | public.competitors_eq | TABLE |
| complaints | ODBC | public.complaints | TABLE |
| complaints_dest | ODBC | public.complaints_dest | TABLE |
| complect | ODBC | public.complect | TABLE |
| complect_type | ODBC | public.complect_type | TABLE |
| contacts | ODBC | public.contacts | TABLE |
| contacts_eq | ODBC | public.contacts_eq | TABLE |
| contacts_facts | ODBC | public.contacts_facts | TABLE |
| contacts_inst_eq | ODBC | public.contacts_inst_eq | TABLE |
| contacts_installed | ODBC | public.contacts_installed | TABLE |
| contacts_interests | ODBC | public.contacts_interests | TABLE |
| contract | ODBC | public.contract | TABLE |
| contract_bill | ODBC | public.contract_bill | TABLE |
| contract_card | ODBC | public.contract_card | TABLE |
| contract_cond | ODBC | public.contract_cond | TABLE |
| contract_conv | ODBC | public.contract_conv | TABLE |
| contract_details | ODBC | public.contract_details | TABLE |
| contract_docs | ODBC | public.contract_docs | TABLE |
| contract_groups | ODBC | public.contract_groups | TABLE |
| contract_out | ODBC | public.contract_out | TABLE |
| contract_paym | ODBC | public.contract_paym | TABLE |
| contract_saf | ODBC | public.contract_saf | TABLE |
| contract_schet | ODBC | public.contract_schet | TABLE |
| contract_supp | ODBC | public.contract_supp | TABLE |
| country | ODBC | public.country | TABLE |
| cso | ODBC | public.cso | TABLE |
| cso_eng | ODBC | public.cso_eng | TABLE |
| cso_eq | ODBC | public.cso_eq | TABLE |
| cso_sources | ODBC | public.cso_sources | TABLE |
| cso_visits | ODBC | public.cso_visits | TABLE |
| curr_names | ODBC | public.curr_names | TABLE |
| currency_rates | ODBC | public.currency_rates | TABLE |
| deleted_alarms | ODBC | deleted.alarms | TABLE |
| deleted_contacts_eq | ODBC | deleted.contacts_eq | TABLE |
| dogovor | ODBC | public.dogovor | TABLE |
| eq_list | ODBC | public.eq_list | TABLE |
| facts | ODBC | public.facts | TABLE |
| fix_colors | ODBC | public.fix_colors | TABLE |
| funnel_q | ODBC | public.funnel_q | TABLE |
| funnel_q_det | ODBC | public.funnel_q_det | TABLE |
| gtd | ODBC | public.gtd | TABLE |
| gtd_comp | ODBC | public.gtd_comp | TABLE |
| gtd_det | ODBC | public.gtd_det | TABLE |
| gtd_inv | ODBC | public.gtd_inv | TABLE |
| gtd_paym | ODBC | public.gtd_paym | TABLE |
| gtd_paym_det | ODBC | public.gtd_paym_det | TABLE |
| gtd_prepaym | ODBC | public.gtd_prepaym | TABLE |
| gtd_prepaym_det | ODBC | public.gtd_prepaym_det | TABLE |
| hotels | ODBC | public.hotels | TABLE |
| insteq_types | ODBC | public.insteq_types | TABLE |
| inv_det | ODBC | public.inv_det | TABLE |
| invoice | ODBC | public.invoice | TABLE |
| iso_docs | ODBC | public.iso_docs | TABLE |
| iso_folders | ODBC | public.iso_folders | TABLE |
| iso_users | ODBC | public.iso_users | TABLE |
| langs | ODBC | public.langs | TABLE |
| modules | ODBC | public.modules | TABLE |
| modules_rights | ODBC | public.modules_rights | TABLE |
| offer | ODBC | public.offer | TABLE |
| offer_details | ODBC | public.offer_details | TABLE |
| offer_groups | ODBC | public.offer_groups | TABLE |
| offer_groups_pl_order | ODBC | public.offer_groups_pl_order | TABLE |
| offer_saf | ODBC | public.offer_saf | TABLE |
| offer_types | ODBC | public.offer_types | TABLE |
| offer2 | ODBC | public.offer2 | TABLE |
| offer2_details | ODBC | public.offer2_details | TABLE |
| offer2_groups | ODBC | public.offer2_groups | TABLE |
| offer2_saf | ODBC | public.offer2_saf | TABLE |
| operation_log | ODBC | public.operation_log | TABLE |
| pl_groups | ODBC | public.pl_groups | TABLE |
| po | ODBC | public.po | TABLE |
| po_atgroup | ODBC | public.po_atgroup | TABLE |
| po_det | ODBC | public.po_det | TABLE |
| price_backups | ODBC | public.price_backups | TABLE |
| price_backups_prices | ODBC | public.price_backups_prices | TABLE |
| price_descr | ODBC | public.price_descr | TABLE |
| price_list | ODBC | public.price_list | TABLE |
| price_list_brokers | ODBC | public.price_list_brokers | TABLE |
| price_list_bundles | ODBC | public.price_list_bundles | TABLE |
| price_weights | ODBC | public.price_weights | TABLE |
| projects | ODBC | public.projects | TABLE |
| projects_competitors | ODBC | public.projects_competitors | TABLE |
| projects_customer_types | ODBC | public.projects_customer_types | TABLE |
| projects_events | ODBC | public.projects_events | TABLE |
| projects_market_codes | ODBC | public.projects_market_codes | TABLE |
| projects_market_codes_2020 *(вне анализа)* | ODBC | public.projects_market_codes_2020 | TABLE |
| projects_solution_levels | ODBC | public.projects_solution_levels | TABLE |
| projects_sources | ODBC | public.projects_sources | TABLE |
| projects_status | ODBC | public.projects_status | TABLE |
| projects_status_change | ODBC | public.projects_status_change | TABLE |
| public_AspNetRoles *(вне анализа)* | ODBC | public.AspNetRoles | Нет совпадения |
| public_AspNetUserRoles *(вне анализа)* | ODBC | public.AspNetUserRoles | Нет совпадения |
| public_AspNetUsers *(вне анализа)* | ODBC | public.AspNetUsers | Нет совпадения |
| region | ODBC | public.region | TABLE |
| req | ODBC | public.req | TABLE |
| req_details | ODBC | public.req_details | TABLE |
| schet | ODBC | public.schet | TABLE |
| schet_details | ODBC | public.schet_details | TABLE |
| schet_out_state | ODBC | public.schet_out_state | TABLE |
| schet_paym_state | ODBC | public.schet_paym_state | TABLE |
| serv | ODBC | public.serv | TABLE |
| serv_eq | ODBC | public.serv_eq | TABLE |
| serv_handling | ODBC | public.serv_handling | TABLE |
| serv_hist | ODBC | public.serv_hist | TABLE |
| serv_hist_events | ODBC | public.serv_hist_events | TABLE |
| serv_hist_status | ODBC | public.serv_hist_status | TABLE |
| serv_ptoblrms | ODBC | public.serv_ptoblrms | TABLE |
| serv_reply | ODBC | public.serv_reply | TABLE |
| serv_type | ODBC | public.serv_type | TABLE |
| serv_users | ODBC | public.serv_users | TABLE |
| signatures | ODBC | public.signatures | TABLE |
| sold_eq | ODBC | public.sold_eq | TABLE |
| spec | ODBC | public.spec | TABLE |
| spec_det | ODBC | public.spec_det | TABLE |
| spec_groups | ODBC | public.spec_groups | TABLE |
| streets | ODBC | public.streets | TABLE |
| subscribe_types | ODBC | public.subscribe_types | TABLE |
| subscriptions | ODBC | public.subscriptions | TABLE |
| sup_paym | ODBC | public.sup_paym | TABLE |
| sup_paym_det | ODBC | public.sup_paym_det | TABLE |
| suppliers | ODBC | public.suppliers | TABLE |
| tables | ODBC | public.tables | TABLE |
| tax_codes | ODBC | public.tax_codes | TABLE |
| Tmp_acc_type_entry | TMP |  | — |
| Tmp_ag_rep_det | TMP |  | — |
| Tmp_ag_rep_prj | TMP |  | — |
| Tmp_bill | TMP |  | — |
| Tmp_bo | TMP |  | — |
| Tmp_bookkeeper_list | TMP |  | — |
| Tmp_bundle | TMP |  | — |
| Tmp_colors | TMP |  | — |
| Tmp_contact_eq | TMP |  | — |
| Tmp_contact_facts | TMP |  | — |
| Tmp_contact_interests | TMP |  | — |
| Tmp_contacts_inst_eq | TMP |  | — |
| Tmp_contract | TMP |  | — |
| Tmp_contract_bill | TMP |  | — |
| Tmp_contract_conv | TMP |  | — |
| Tmp_contract_groups | TMP |  | — |
| Tmp_contract_out | TMP |  | — |
| Tmp_contract_paym | TMP |  | — |
| Tmp_contract_saf | TMP |  | — |
| Tmp_contract_schet | TMP |  | — |
| Tmp_contract_supp | TMP |  | — |
| Tmp_cso_eng | TMP |  | — |
| Tmp_cso_eq | TMP |  | — |
| Tmp_cso_visits | TMP |  | — |
| Tmp_facts_marked | TMP |  | — |
| Tmp_funnel | TMP |  | — |
| Tmp_gtd_det | TMP |  | — |
| Tmp_gtd_inv | TMP |  | — |
| Tmp_gtd_list | TMP |  | — |
| Tmp_gtd_paym | TMP |  | — |
| Tmp_gtd_paym_det | TMP |  | — |
| Tmp_gtd_prepaym | TMP |  | — |
| Tmp_gtd_prepaym_det | TMP |  | — |
| Tmp_invoice | TMP |  | — |
| Tmp_invoice_list | TMP |  | — |
| Tmp_iso_users | TMP |  | — |
| Tmp_offer | TMP |  | — |
| Tmp_offer_groups | TMP |  | — |
| Tmp_offer_import | TMP |  | — |
| Tmp_offer_saf | TMP |  | — |
| Tmp_offer2 | TMP |  | — |
| Tmp_offer2_groups | TMP |  | — |
| Tmp_offer2_saf | TMP |  | — |
| Tmp_po | TMP |  | — |
| Tmp_po_list | TMP |  | — |
| Tmp_price_descr | TMP |  | — |
| Tmp_projects_competitors | TMP |  | — |
| Tmp_projects_events | TMP |  | — |
| Tmp_projects_instr | TMP |  | — |
| Tmp_projects_sel_offers | TMP |  | — |
| Tmp_req | TMP |  | — |
| Tmp_schet | TMP |  | — |
| Tmp_serv_eq | TMP |  | — |
| Tmp_serv_hist_events | TMP |  | — |
| Tmp_serv_users | TMP |  | — |
| Tmp_spec | TMP |  | — |
| Tmp_spec_groups | TMP |  | — |
| Tmp_spec_list | TMP |  | — |
| Tmp_Stock_dk | TMP |  | — |
| Tmp_stock_in | TMP |  | — |
| Tmp_stock_in_begin | TMP |  | — |
| Tmp_stock_in2 | TMP |  | — |
| Tmp_stock_inv | TMP |  | — |
| Tmp_stock_list | TMP |  | — |
| Tmp_stock_log | TMP |  | — |
| Tmp_stock_out | TMP |  | — |
| Tmp_stock_srv | TMP |  | — |
| Tmp_stock_tr | TMP |  | — |
| Tmp_sup_paym_det | TMP |  | — |
| Tmp_trip_contacts | TMP |  | — |
| Tmp_trip_docs | TMP |  | — |
| Tmp_trip_hotels | TMP |  | — |
| TmpExportPL | TMP |  | — |
| TmpImport | TMP |  | — |
| trip | ODBC | public.trip | TABLE |
| trip_clients | ODBC | public.trip_clients | TABLE |
| trip_contacts | ODBC | public.trip_contacts | TABLE |
| trip_doc_types | ODBC | public.trip_doc_types | TABLE |
| trip_docs | ODBC | public.trip_docs | TABLE |
| trip_employee | ODBC | public.trip_employee | TABLE |
| trip_grafik | ODBC | public.trip_grafik | TABLE |
| trip_hotels | ODBC | public.trip_hotels | TABLE |
| units | ODBC | public.units | TABLE |
| users | ODBC | public.users | TABLE |
| users_rights | ODBC | public.users_rights | TABLE |
| users_signs | ODBC | public.users_signs | TABLE |
| v_bookkeeper_list | ODBC | public.v_bookkeeper_list | VIEW |
| v_client_contacts | ODBC | public.v_client_contacts | VIEW |
| v_client_history | ODBC | public.v_client_history | VIEW |
| v_client_history_all | ODBC | public.v_client_history_all | VIEW |
| v_client_history2 | ODBC | public.v_client_history2 | VIEW |
| v_client_list | ODBC | public.v_client_list | VIEW |
| v_contacts_full_names | ODBC | public.v_contacts_full_names | VIEW |
| v_invoice_last_price | ODBC | public.v_invoice_last_price | VIEW |
| v_invoice_list | ODBC | public.v_invoice_list | VIEW |
| v_list_mark_events | ODBC | public.v_list_mark_events | VIEW |
| v_offers_add_obligations | ODBC | public.v_offers_add_obligations | VIEW |
| v_offers_by_projectid | ODBC | public.v_offers_by_projectid | VIEW |
| v_offers_eq_types_by_projectid | ODBC | public.v_offers_eq_types_by_projectid | VIEW |
| v_offers_for_funnels | ODBC | public.v_offers_for_funnels | VIEW |
| v_po_contract_list | ODBC | public.v_po_contract_list | VIEW |
| v_po_contract_list_po | ODBC | public.v_po_contract_list_po | VIEW |
| v_po_list | ODBC | public.v_po_list | VIEW |
| v_po_req_details | ODBC | public.v_po_req_details | VIEW |
| v_price_list | ODBC | public.v_price_list | VIEW |
| v_product_history | ODBC | public.v_product_history | VIEW |
| v_proj_list | ODBC | public.v_proj_list | VIEW |
| v_proj_list2020 | ODBC | public.v_proj_list2020 | VIEW |
| v_project_list | ODBC | public.v_project_list | VIEW |
| v_req_list | ODBC | public.v_req_list | VIEW |
| v_schet_list | ODBC | public.v_schet_list | VIEW |
| v_serv_calls_list | ODBC | public.v_serv_calls_list | VIEW |
| v_serv_insteq_types | ODBC | public.v_serv_insteq_types | VIEW |
| v_serv_list | ODBC | public.v_serv_list | VIEW |
| v_stock_dk_contract_details | ODBC | public.v_stock_dk_contract_details | VIEW |
| v_stock_in_list | ODBC | public.v_stock_in_list | VIEW |
| v_stock_out_list | ODBC | public.v_stock_out_list | VIEW |
| v_stock_rq_list | ODBC | public.v_stock_rq_list | VIEW |
| v_trip_list | ODBC | public.v_trip_list | VIEW |

## Дополнение по отчётам

Отчёты выгружены отдельным проходом. См. [каталог отчётов и правила постраничной печати](Reports/Reports_Inventory.md).
