# ALBASE — справочники прав и настроек

## Роль таблиц

| Таблица PostgreSQL | Назначение | Источник |
| --- | --- | --- |
| `public.modules` | Справочник модулей. `module_name` используется в программной проверке, `is_in_rights` ограничивает список модулей в форме назначения. | [Схема](../albase_schema.backup#L8510), [SQL выбора модуля](Queries/0381.sql) |
| `public.modules_rights` | Определения прав. `moduleid` связывает право с модулем, `rights_name` используется в коде, `show_name` выводится пользователю. | [Схема](../albase_schema.backup#L8604), [SQL выбора прав модуля](Queries/0382.sql) |
| `public.users_rights` | Явное назначение конкретному пользователю. `userid` определяет пользователя, `rights_id` — право, `id` — строку назначения. Некоторые запросы используют числовой ID напрямую, без вычисления административного наследования. | [Схема](../albase_schema.backup#L15367), [SQL списка назначений](Queries/0383.sql), [выбор владельцев проектов](Forms/0218.txt#L1113) |
| `public.albase_params` | Настройки приложения. Код ищет `param_value` по группе и имени с учётом компании и языка. | [Схема](../albase_schema.backup#L3134), [iParam](VBA/0031.cls#L22), [SQL групп](Queries/0010.sql), [SQL параметров группы](Queries/0390.sql) |

DAO подтвердил, что все четыре объекта Access связаны через ODBC с одноимёнными таблицами PostgreSQL. Связь Access вернула DAO 3151. Данные успешно сверены через прямое подключение к PostgreSQL. См. [снимок справочников](Rights_And_Settings_PostgreSQL.md).

## Как читать зависимости

- `iUser.Rights` получает ID права через `modules` и `modules_rights`, затем проверяет `users_rights` для текущего или явно переданного пользователя. При отсутствии прямого назначения административная ветка применяется только к существующему определению права, если `IgnoreAdmin` выключен и одновременно имя модуля отличается от Administration, а имя права — от Admin. [VBA](VBA/0035.cls#L174), [разбор входа и назначения прав](Login_Menu_Rights_Analysis.md#3-как-вычисляется-право)
- `iParam.Value` допускает точное значение компании и языка или общий уровень `0`. Getter сортирует по компании по возрастанию и языку по убыванию, затем берёт первую строку. Поэтому совпавшая общая компания `0` имеет приоритет над конкретной компанией. Если строка не найдена, результат — пустая строка, предупреждение зависит от `ShowWarnings` и `silent`. При одинаковых компании и языке дополнительная сортировка отсутствует. [Getter](VBA/0031.cls#L22)
- Setter использует тот же фильтр без `ORDER BY`, обновляет найденную строку и не вставляет отсутствующую. `listGroup` возвращает все подходящие строки группы с тем же порядком, что getter. Форма `albase_params` перечитывает список при смене группы. [Setter](VBA/0031.cls#L47), [listGroup](VBA/0031.cls#L77), [форма настроек](VBA/0009.form.cls#L11), [SQL списка](Queries/0390.sql)

## Уже разобранные модули

| Модуль | Зависимость и эффект | Источник |
| --- | --- | --- |
| Вход, меню и администрирование | Меню проверяет именованные права через `iUser.Rights`. Формы управления правами используют определения из двух справочников и напрямую читают, добавляют и удаляют строки `users_rights`. | [Главное меню](VBA/0138.form.cls#L19), [SQL назначений](Queries/0383.sql), [добавление](VBA/0290.form.cls#L14), [отзыв](VBA/0289.form.cls#L53) |
| Projects Menu | `CEList` берёт активных пользователей с явным назначением ID 1. Проверки просмотра и воронки обращаются к `iUser.Rights`. Экспорт истории статусов получает имя файла из параметра `Funnel / FileStatusChange` без указания компании и языка. | [Источник CEList](Forms/0218.txt#L1113), [права воронки](VBA/0218.form.cls#L301), [настройка экспорта](VBA/0218.form.cls#L401), [SQL истории](Queries/0584.sql) |
| Project Editor и предложения | Через `iUser.Rights` проверяются редактирование проекта, SR, полномочия подтверждающего смену владельца, режим исторических проектов и создание копии. Для выбора CIP-предложения в договор читается `Contract CIP / FromCompany` без указания компании и языка. | [Edit](VBA/0208.form.cls#L350), [SR](VBA/0208.form.cls#L310), [смена владельца](VBA/0208.form.cls#L872), [история клиента](VBA/0208.form.cls#L895), [копирование](VBA/0208.form.cls#L942), [настройка CIP](VBA/0209.form.cls#L62) |
| Адрес и карточка клиента | В разобранных пяти адресных формах явных вызовов этих справочников не найдено. В связанной карточке клиента `Customers / Checked` через `iUser.Rights` управляет блокировкой отдельных полей проверенного клиента. | [Адресный анализ](Address_Analysis.md), [CheckBlock](VBA/0060.form.cls#L911) |
| Clients and Contacts | Права Customers управляют блокировкой проверенных полей и экспортом. Admin управляет выбором пользователя подписки. Настройки задают адресата санкционной проверки, язык имени организации для банковских форм и реквизиты при выборе получателя Invoice. | [Права и настройки модуля](Clients_And_Contacts_Analysis.md#7-права-и-настройки) |
| Contract | Права Quotations влияют на создание договора, Broker check и Bookkeeping / Edit управляют полем брокерской проверки. Параметры задают допустимую компанию CIP, поля и шаблоны документов, а на переходе в Request — получателя доставки DDP. | [Права и настройки Contract](Contract_Analysis.md#6-права-и-настройки) |
| ALBASE_service | Подключается под фиксированной ролью PostgreSQL и не читает `modules`, `modules_rights`, `users_rights` или `albase_params`. Сервис адресует санкционные будильники пользователю 23, ответственному за проверку организаций. Client Editor берёт адресата из `Customers / AlarmToControl`. В живой базе значения совпадают. | [Права и настройки службы](ALBASE_Service_Analysis.md#5-права-настройки-и-внешние-зависимости) |

## Указатель обращений в выгрузке

Ссылки ниже охватывают найденные прямые упоминания четырёх таблиц и вызовы `iUser.Rights`, `iParam.Value`, `iParam.listGroup` в объектах каталога с учётом согласованных исключений. VBA форм и отчётов учтён отдельно от свойств, чтобы не удваивать вхождения. Указатель даёт точки входа для дальнейшего разбора. Семантика каждого вызова уточняется в документации соответствующего модуля.

### VBA форм и модулей

- Ag report edit — [21](VBA/0001.form.cls#L21), [41](VBA/0001.form.cls#L41), [341](VBA/0001.form.cls#L341), [431](VBA/0001.form.cls#L431), [691](VBA/0001.form.cls#L691), [873](VBA/0001.form.cls#L873), [925](VBA/0001.form.cls#L925)
- Bill — [109](VBA/0024.form.cls#L109), [112](VBA/0024.form.cls#L112), [114](VBA/0024.form.cls#L114), [115](VBA/0024.form.cls#L115), [117](VBA/0024.form.cls#L117), [118](VBA/0024.form.cls#L118), [119](VBA/0024.form.cls#L119), [120](VBA/0024.form.cls#L120), [121](VBA/0024.form.cls#L121), [122](VBA/0024.form.cls#L122), [124](VBA/0024.form.cls#L124), [125](VBA/0024.form.cls#L125), [126](VBA/0024.form.cls#L126), [127](VBA/0024.form.cls#L127), [130](VBA/0024.form.cls#L130), [132](VBA/0024.form.cls#L132), [133](VBA/0024.form.cls#L133), [134](VBA/0024.form.cls#L134), [135](VBA/0024.form.cls#L135), [137](VBA/0024.form.cls#L137), [153](VBA/0024.form.cls#L153), [154](VBA/0024.form.cls#L154), [161](VBA/0024.form.cls#L161), [163](VBA/0024.form.cls#L163), [166](VBA/0024.form.cls#L166), [175](VBA/0024.form.cls#L175), [176](VBA/0024.form.cls#L176), [177](VBA/0024.form.cls#L177), [179](VBA/0024.form.cls#L179), [180](VBA/0024.form.cls#L180), [182](VBA/0024.form.cls#L182), [183](VBA/0024.form.cls#L183), [192](VBA/0024.form.cls#L192), [193](VBA/0024.form.cls#L193), [194](VBA/0024.form.cls#L194), [195](VBA/0024.form.cls#L195), [197](VBA/0024.form.cls#L197), [198](VBA/0024.form.cls#L198), [199](VBA/0024.form.cls#L199), [200](VBA/0024.form.cls#L200), [203](VBA/0024.form.cls#L203), [267](VBA/0024.form.cls#L267), [399](VBA/0024.form.cls#L399), [754](VBA/0024.form.cls#L754)
- Bill add to invoice — [113](VBA/0025.form.cls#L113)
- Bo — [82](VBA/0029.form.cls#L82)
- Bookkeeper Project card — [164](VBA/0032.form.cls#L164)
- Bookkeeper Projects subform — [77](VBA/0041.form.cls#L77)
- Client Editor — [913](VBA/0060.form.cls#L913), [988](VBA/0060.form.cls#L988)
- Clients and Contacts Find — [283](VBA/0061.form.cls#L283), [394](VBA/0061.form.cls#L394), [441](VBA/0061.form.cls#L441), [457](VBA/0061.form.cls#L457), [463](VBA/0061.form.cls#L463), [605](VBA/0061.form.cls#L605), [606](VBA/0061.form.cls#L606), [607](VBA/0061.form.cls#L607), [608](VBA/0061.form.cls#L608), [609](VBA/0061.form.cls#L609), [610](VBA/0061.form.cls#L610), [611](VBA/0061.form.cls#L611), [612](VBA/0061.form.cls#L612), [613](VBA/0061.form.cls#L613), [614](VBA/0061.form.cls#L614)
- Clients List subform — [97](VBA/0063.form.cls#L97), [251](VBA/0063.form.cls#L251)
- Competitors — [157](VBA/0064.form.cls#L157)
- Contacts Events List — [323](VBA/0069.form.cls#L323), [327](VBA/0069.form.cls#L327)
- Contract — [33](VBA/0072.form.cls#L33), [107](VBA/0072.form.cls#L107), [242](VBA/0072.form.cls#L242), [264](VBA/0072.form.cls#L264), [266](VBA/0072.form.cls#L266), [831](VBA/0072.form.cls#L831), [937](VBA/0072.form.cls#L937), [938](VBA/0072.form.cls#L938), [1547](VBA/0072.form.cls#L1547), [1684](VBA/0072.form.cls#L1684), [1686](VBA/0072.form.cls#L1686), [1698](VBA/0072.form.cls#L1698), [1699](VBA/0072.form.cls#L1699), [1701](VBA/0072.form.cls#L1701), [1702](VBA/0072.form.cls#L1702), [1704](VBA/0072.form.cls#L1704), [1705](VBA/0072.form.cls#L1705)
- Contracts List — [46](VBA/0076.form.cls#L46), [124](VBA/0076.form.cls#L124), [235](VBA/0076.form.cls#L235), [237](VBA/0076.form.cls#L237), [253](VBA/0076.form.cls#L253), [254](VBA/0076.form.cls#L254), [256](VBA/0076.form.cls#L256), [257](VBA/0076.form.cls#L257), [259](VBA/0076.form.cls#L259), [260](VBA/0076.form.cls#L260)
- CSO Editor — [268](VBA/0078.form.cls#L268), [472](VBA/0078.form.cls#L472)
- Delivery — [221](VBA/0084.form.cls#L221), [222](VBA/0084.form.cls#L222)
- Funnel quarters — [39](VBA/0094.form.cls#L39)
- Funnel subform — [76](VBA/0096.form.cls#L76), [96](VBA/0096.form.cls#L96), [97](VBA/0096.form.cls#L97), [100](VBA/0096.form.cls#L100), [101](VBA/0096.form.cls#L101), [192](VBA/0096.form.cls#L192), [207](VBA/0096.form.cls#L207), [344](VBA/0096.form.cls#L344), [347](VBA/0096.form.cls#L347), [350](VBA/0096.form.cls#L350)
- GTD — [434](VBA/0097.form.cls#L434), [436](VBA/0097.form.cls#L436), [444](VBA/0097.form.cls#L444), [450](VBA/0097.form.cls#L450), [454](VBA/0097.form.cls#L454)
- GTD new — [71](VBA/0104.form.cls#L71)
- GTD paym — [56](VBA/0107.form.cls#L56)
- GTD paym2 — [48](VBA/0111.form.cls#L48)
- Install base Editor — [117](VBA/0117.form.cls#L117)
- Installed List — [171](VBA/0119.form.cls#L171)
- Installrd List EditEqTypes — [230](VBA/0123.form.cls#L230)
- Invoice — [34](VBA/0124.form.cls#L34), [148](VBA/0124.form.cls#L148), [151](VBA/0124.form.cls#L151), [538](VBA/0124.form.cls#L538), [540](VBA/0124.form.cls#L540), [658](VBA/0124.form.cls#L658), [660](VBA/0124.form.cls#L660), [755](VBA/0124.form.cls#L755), [756](VBA/0124.form.cls#L756), [757](VBA/0124.form.cls#L757), [758](VBA/0124.form.cls#L758), [760](VBA/0124.form.cls#L760), [761](VBA/0124.form.cls#L761), [762](VBA/0124.form.cls#L762), [763](VBA/0124.form.cls#L763), [910](VBA/0124.form.cls#L910), [911](VBA/0124.form.cls#L911), [913](VBA/0124.form.cls#L913), [914](VBA/0124.form.cls#L914)
- Invoice list — [202](VBA/0126.form.cls#L202)
- ISO docs — [11](VBA/0130.form.cls#L11)
- ISO Editor — [148](VBA/0133.form.cls#L148), [169](VBA/0133.form.cls#L169), [208](VBA/0133.form.cls#L208)
- Log book — [25](VBA/0135.form.cls#L25), [26](VBA/0135.form.cls#L26), [27](VBA/0135.form.cls#L27), [28](VBA/0135.form.cls#L28)
- Main menu — [21](VBA/0138.form.cls#L21), [38](VBA/0138.form.cls#L38), [51](VBA/0138.form.cls#L51), [58](VBA/0138.form.cls#L58), [139](VBA/0138.form.cls#L139)
- Offer_CIP — [35](VBA/0146.form.cls#L35), [131](VBA/0146.form.cls#L131), [183](VBA/0146.form.cls#L183), [193](VBA/0146.form.cls#L193), [194](VBA/0146.form.cls#L194), [196](VBA/0146.form.cls#L196), [197](VBA/0146.form.cls#L197), [199](VBA/0146.form.cls#L199), [200](VBA/0146.form.cls#L200), [467](VBA/0146.form.cls#L467), [502](VBA/0146.form.cls#L502), [504](VBA/0146.form.cls#L504), [1068](VBA/0146.form.cls#L1068), [1154](VBA/0146.form.cls#L1154), [1182](VBA/0146.form.cls#L1182), [1327](VBA/0146.form.cls#L1327), [1331](VBA/0146.form.cls#L1331), [1332](VBA/0146.form.cls#L1332), [1467](VBA/0146.form.cls#L1467), [1468](VBA/0146.form.cls#L1468), [1469](VBA/0146.form.cls#L1469), [1470](VBA/0146.form.cls#L1470), [1471](VBA/0146.form.cls#L1471), [1472](VBA/0146.form.cls#L1472), [1473](VBA/0146.form.cls#L1473), [1474](VBA/0146.form.cls#L1474), [1475](VBA/0146.form.cls#L1475), [1476](VBA/0146.form.cls#L1476), [1478](VBA/0146.form.cls#L1478), [1487](VBA/0146.form.cls#L1487), [1488](VBA/0146.form.cls#L1488)
- Offer_CIP_groгps — [147](VBA/0147.form.cls#L147)
- Offer_CIP_subform — [381](VBA/0151.form.cls#L381)
- Offer_DDP — [36](VBA/0152.form.cls#L36), [107](VBA/0152.form.cls#L107), [109](VBA/0152.form.cls#L109), [796](VBA/0152.form.cls#L796), [892](VBA/0152.form.cls#L892), [921](VBA/0152.form.cls#L921), [1060](VBA/0152.form.cls#L1060), [1062](VBA/0152.form.cls#L1062), [1063](VBA/0152.form.cls#L1063), [1224](VBA/0152.form.cls#L1224), [1225](VBA/0152.form.cls#L1225), [1226](VBA/0152.form.cls#L1226), [1227](VBA/0152.form.cls#L1227), [1228](VBA/0152.form.cls#L1228), [1229](VBA/0152.form.cls#L1229), [1232](VBA/0152.form.cls#L1232), [1237](VBA/0152.form.cls#L1237), [1238](VBA/0152.form.cls#L1238), [1242](VBA/0152.form.cls#L1242), [1243](VBA/0152.form.cls#L1243), [1245](VBA/0152.form.cls#L1245), [1246](VBA/0152.form.cls#L1246)
- Offer_DDP_grpups — [163](VBA/0154.form.cls#L163)
- Offer_DDP_grpups3 — [163](VBA/0155.form.cls#L163)
- Offer_DDP_subform — [267](VBA/0159.form.cls#L267), [399](VBA/0159.form.cls#L399)
- Offer_DDP2 — [33](VBA/0161.form.cls#L33), [137](VBA/0161.form.cls#L137), [188](VBA/0161.form.cls#L188), [190](VBA/0161.form.cls#L190), [380](VBA/0161.form.cls#L380), [382](VBA/0161.form.cls#L382), [1036](VBA/0161.form.cls#L1036), [1101](VBA/0161.form.cls#L1101), [1128](VBA/0161.form.cls#L1128), [1267](VBA/0161.form.cls#L1267), [1270](VBA/0161.form.cls#L1270), [1271](VBA/0161.form.cls#L1271), [1393](VBA/0161.form.cls#L1393), [1394](VBA/0161.form.cls#L1394), [1395](VBA/0161.form.cls#L1395), [1396](VBA/0161.form.cls#L1396), [1397](VBA/0161.form.cls#L1397), [1398](VBA/0161.form.cls#L1398), [1405](VBA/0161.form.cls#L1405), [1406](VBA/0161.form.cls#L1406), [1410](VBA/0161.form.cls#L1410), [1411](VBA/0161.form.cls#L1411), [1413](VBA/0161.form.cls#L1413), [1414](VBA/0161.form.cls#L1414)
- Offer_DDP2_grpups — [107](VBA/0163.form.cls#L107)
- Offer_DDP3 — [33](VBA/0168.form.cls#L33), [141](VBA/0168.form.cls#L141), [187](VBA/0168.form.cls#L187), [368](VBA/0168.form.cls#L368), [370](VBA/0168.form.cls#L370), [1004](VBA/0168.form.cls#L1004), [1069](VBA/0168.form.cls#L1069), [1096](VBA/0168.form.cls#L1096), [1235](VBA/0168.form.cls#L1235), [1238](VBA/0168.form.cls#L1238), [1239](VBA/0168.form.cls#L1239), [1361](VBA/0168.form.cls#L1361), [1362](VBA/0168.form.cls#L1362), [1363](VBA/0168.form.cls#L1363), [1364](VBA/0168.form.cls#L1364), [1365](VBA/0168.form.cls#L1365), [1366](VBA/0168.form.cls#L1366), [1373](VBA/0168.form.cls#L1373), [1374](VBA/0168.form.cls#L1374), [1378](VBA/0168.form.cls#L1378), [1379](VBA/0168.form.cls#L1379), [1381](VBA/0168.form.cls#L1381), [1382](VBA/0168.form.cls#L1382)
- Offer_DDP3_grpups — [107](VBA/0169.form.cls#L107)
- Po — [184](VBA/0172.form.cls#L184), [327](VBA/0172.form.cls#L327), [328](VBA/0172.form.cls#L328), [330](VBA/0172.form.cls#L330), [576](VBA/0172.form.cls#L576), [982](VBA/0172.form.cls#L982)
- PO contracts — [12](VBA/0173.form.cls#L12)
- PO contracts conditions — [58](VBA/0174.form.cls#L58), [87](VBA/0174.form.cls#L87)
- PO contracts DataPicker — [19](VBA/0175.form.cls#L19)
- PO contracts docs — [86](VBA/0176.form.cls#L86)
- Po contracts orders — [106](VBA/0177.form.cls#L106), [118](VBA/0177.form.cls#L118), [149](VBA/0177.form.cls#L149), [152](VBA/0177.form.cls#L152)
- Po contracts subform — [99](VBA/0178.form.cls#L99), [129](VBA/0178.form.cls#L129)
- Po list — [302](VBA/0179.form.cls#L302), [303](VBA/0179.form.cls#L303), [304](VBA/0179.form.cls#L304), [305](VBA/0179.form.cls#L305), [306](VBA/0179.form.cls#L306), [307](VBA/0179.form.cls#L307), [309](VBA/0179.form.cls#L309), [310](VBA/0179.form.cls#L310), [311](VBA/0179.form.cls#L311), [312](VBA/0179.form.cls#L312), [313](VBA/0179.form.cls#L313), [314](VBA/0179.form.cls#L314), [316](VBA/0179.form.cls#L316), [317](VBA/0179.form.cls#L317), [318](VBA/0179.form.cls#L318), [319](VBA/0179.form.cls#L319), [320](VBA/0179.form.cls#L320), [321](VBA/0179.form.cls#L321), [322](VBA/0179.form.cls#L322), [323](VBA/0179.form.cls#L323), [324](VBA/0179.form.cls#L324), [382](VBA/0179.form.cls#L382), [462](VBA/0179.form.cls#L462), [571](VBA/0179.form.cls#L571)
- PO menu — [14](VBA/0182.form.cls#L14), [53](VBA/0182.form.cls#L53)
- price editor Bundle — [43](VBA/0188.form.cls#L43), [45](VBA/0188.form.cls#L45)
- price editor DDP — [253](VBA/0190.form.cls#L253), [255](VBA/0190.form.cls#L255), [266](VBA/0190.form.cls#L266)
- price editor NET — [11](VBA/0191.form.cls#L11), [206](VBA/0191.form.cls#L206), [306](VBA/0191.form.cls#L306), [360](VBA/0191.form.cls#L360), [365](VBA/0191.form.cls#L365), [393](VBA/0191.form.cls#L393), [602](VBA/0191.form.cls#L602), [615](VBA/0191.form.cls#L615), [628](VBA/0191.form.cls#L628), [654](VBA/0191.form.cls#L654), [678](VBA/0191.form.cls#L678)
- price editor select — [30](VBA/0192.form.cls#L30), [34](VBA/0192.form.cls#L34)
- Price import — [14](VBA/0193.form.cls#L14), [40](VBA/0193.form.cls#L40), [484](VBA/0193.form.cls#L484), [616](VBA/0193.form.cls#L616)
- Project Editor — [315](VBA/0208.form.cls#L315), [350](VBA/0208.form.cls#L350), [883](VBA/0208.form.cls#L883), [887](VBA/0208.form.cls#L887), [902](VBA/0208.form.cls#L902), [949](VBA/0208.form.cls#L949)
- Project editor QList — [69](VBA/0209.form.cls#L69)
- Projects list subform — [208](VBA/0215.form.cls#L208)
- Projects Menu — [31](VBA/0218.form.cls#L31), [97](VBA/0218.form.cls#L97), [105](VBA/0218.form.cls#L105), [311](VBA/0218.form.cls#L311), [318](VBA/0218.form.cls#L318), [361](VBA/0218.form.cls#L361), [368](VBA/0218.form.cls#L368), [401](VBA/0218.form.cls#L401), [464](VBA/0218.form.cls#L464)
- Request — [23](VBA/0219.form.cls#L23), [24](VBA/0219.form.cls#L24), [430](VBA/0219.form.cls#L430), [431](VBA/0219.form.cls#L431), [536](VBA/0219.form.cls#L536), [537](VBA/0219.form.cls#L537)
- Request add to invoice — [99](VBA/0220.form.cls#L99)
- Request list subform — [116](VBA/0225.form.cls#L116), [120](VBA/0225.form.cls#L120)
- Serv Calls Find — [115](VBA/0232.form.cls#L115), [345](VBA/0232.form.cls#L345)
- Serv Editor — [141](VBA/0234.form.cls#L141)
- Serv List — [171](VBA/0239.form.cls#L171)
- Serv List EditEqTypes — [230](VBA/0240.form.cls#L230)
- Serv Users History — [81](VBA/0243.form.cls#L81)
- Spec — [83](VBA/0248.form.cls#L83), [85](VBA/0248.form.cls#L85), [86](VBA/0248.form.cls#L86), [87](VBA/0248.form.cls#L87), [88](VBA/0248.form.cls#L88), [89](VBA/0248.form.cls#L89), [91](VBA/0248.form.cls#L91), [92](VBA/0248.form.cls#L92), [93](VBA/0248.form.cls#L93), [94](VBA/0248.form.cls#L94), [95](VBA/0248.form.cls#L95), [111](VBA/0248.form.cls#L111), [112](VBA/0248.form.cls#L112), [118](VBA/0248.form.cls#L118), [120](VBA/0248.form.cls#L120), [123](VBA/0248.form.cls#L123), [132](VBA/0248.form.cls#L132), [133](VBA/0248.form.cls#L133), [134](VBA/0248.form.cls#L134), [136](VBA/0248.form.cls#L136), [137](VBA/0248.form.cls#L137), [139](VBA/0248.form.cls#L139), [140](VBA/0248.form.cls#L140), [149](VBA/0248.form.cls#L149), [150](VBA/0248.form.cls#L150), [151](VBA/0248.form.cls#L151), [152](VBA/0248.form.cls#L152), [155](VBA/0248.form.cls#L155), [558](VBA/0248.form.cls#L558)
- Spec list — [240](VBA/0252.form.cls#L240)
- Subscribe editor — [149](VBA/0258.form.cls#L149)
- Subscriptions — [43](VBA/0260.form.cls#L43)
- Suppliers — [34](VBA/0261.form.cls#L34)
- Suppliers paym sel spec — [21](VBA/0270.form.cls#L21)
- Trip Editor — [140](VBA/0274.form.cls#L140)
- trip_grafik — [11](VBA/0280.form.cls#L11)
- Trips Find — [83](VBA/0282.form.cls#L83)
- Users Rights — [55](VBA/0289.form.cls#L55), [64](VBA/0289.form.cls#L64), [75](VBA/0289.form.cls#L75)
- Users Rights Add — [20](VBA/0290.form.cls#L20)
- iParam — [26](VBA/0031.cls#L26), [51](VBA/0031.cls#L51), [81](VBA/0031.cls#L81)
- iProduct — [422](VBA/0032.cls#L422), [672](VBA/0032.cls#L672)
- iSupplier — [107](VBA/0034.cls#L107)
- iUser — [183](VBA/0035.cls#L183), [184](VBA/0035.cls#L184), [192](VBA/0035.cls#L192), [200](VBA/0035.cls#L200)
- UserLib — [22](VBA/0046.bas#L22), [353](VBA/0046.bas#L353), [839](VBA/0046.bas#L839), [841](VBA/0046.bas#L841)

### Сохранённые запросы

- ~sq_calbase_params~sq_cparam_groupF — [1](Queries/0010.sql#L1), [2](Queries/0010.sql#L2), [3](Queries/0010.sql#L3)
- ~sq_cBookkeeper menu~sq_cCEList — [2](Queries/0035.sql#L2), [3](Queries/0035.sql#L3)
- ~sq_cCSO Editor~sq_cEngList — [2](Queries/0131.sql#L2), [3](Queries/0131.sql#L3)
- ~sq_cServ Calls Find~sq_cengineerid — [2](Queries/0318.sql#L2), [3](Queries/0318.sql#L3)
- ~sq_cServ Editor~sq_cinstalled_userid — [2](Queries/0326.sql#L2), [3](Queries/0326.sql#L3)
- ~sq_cServ History Subform~sq_cengineerid — [2](Queries/0335.sql#L2), [3](Queries/0335.sql#L3)
- ~sq_cUsers Rights Add~sq_cModuleList — [1](Queries/0381.sql#L1), [2](Queries/0381.sql#L2), [3](Queries/0381.sql#L3), [4](Queries/0381.sql#L4)
- ~sq_cUsers Rights Add~sq_cModuleRList — [1](Queries/0382.sql#L1), [2](Queries/0382.sql#L2), [3](Queries/0382.sql#L3), [4](Queries/0382.sql#L4)
- ~sq_cUsers Rights~sq_cRightsList — [1](Queries/0383.sql#L1), [2](Queries/0383.sql#L2), [3](Queries/0383.sql#L3), [4](Queries/0383.sql#L4)
- ~sq_falbase_params — [1](Queries/0390.sql#L1), [2](Queries/0390.sql#L2), [3](Queries/0390.sql#L3), [4](Queries/0390.sql#L4)
- q Cross users - rights — [3](Queries/0555.sql#L3)

### Свойства форм

- albase_params — [27](Forms/0009.txt#L27), [28](Forms/0009.txt#L28), [29](Forms/0009.txt#L29), [30](Forms/0009.txt#L30), [215](Forms/0009.txt#L215)
- Bookkeeper menu — [2491](Forms/0031.txt#L2491), [2492](Forms/0031.txt#L2492), [2493](Forms/0031.txt#L2493), [2494](Forms/0031.txt#L2494), [2500](Forms/0031.txt#L2500), [2501](Forms/0031.txt#L2501), [2502](Forms/0031.txt#L2502), [2503](Forms/0031.txt#L2503), [2505](Forms/0031.txt#L2505)
- CSO Editor — [1836](Forms/0078.txt#L1836)
- Projects Menu — [1114](Forms/0218.txt#L1114), [1115](Forms/0218.txt#L1115), [1121](Forms/0218.txt#L1121), [1122](Forms/0218.txt#L1122)
- Serv Call Editor — [2095](Forms/0228.txt#L2095), [2096](Forms/0228.txt#L2096), [2102](Forms/0228.txt#L2102), [2103](Forms/0228.txt#L2103), [2104](Forms/0228.txt#L2104)
- Serv Calls Find — [4185](Forms/0232.txt#L4185), [4186](Forms/0232.txt#L4186), [4192](Forms/0232.txt#L4192), [4193](Forms/0232.txt#L4193), [4194](Forms/0232.txt#L4194)
- Serv Editor — [3327](Forms/0234.txt#L3327), [3328](Forms/0234.txt#L3328), [3335](Forms/0234.txt#L3335), [3336](Forms/0234.txt#L3336), [3337](Forms/0234.txt#L3337)
- Serv find — [819](Forms/0236.txt#L819), [820](Forms/0236.txt#L820), [826](Forms/0236.txt#L826), [827](Forms/0236.txt#L827), [828](Forms/0236.txt#L828), [877](Forms/0236.txt#L877), [878](Forms/0236.txt#L878), [884](Forms/0236.txt#L884), [885](Forms/0236.txt#L885), [886](Forms/0236.txt#L886)
- Serv History Subform — [753](Forms/0238.txt#L753), [754](Forms/0238.txt#L754), [759](Forms/0238.txt#L759), [760](Forms/0238.txt#L760), [761](Forms/0238.txt#L761)
- Users Rights — [209](Forms/0289.txt#L209), [210](Forms/0289.txt#L210), [211](Forms/0289.txt#L211), [212](Forms/0289.txt#L212), [213](Forms/0289.txt#L213)
- Users Rights Add — [580](Forms/0290.txt#L580), [581](Forms/0290.txt#L581), [615](Forms/0290.txt#L615), [616](Forms/0290.txt#L616)

### Отчёты

- Invoice Agilent — [417](Reports/002.cls#L417), [419](Reports/002.cls#L419)
- Invoice BALI eng — [417](Reports/008.cls#L417), [419](Reports/008.cls#L419)
- Invoice BALI rus — [394](Reports/009.cls#L394), [396](Reports/009.cls#L396)
- Invoice BALI ukr — [424](Reports/010.cls#L424), [426](Reports/010.cls#L426)
- Invoice NewLab ukr — [352](Reports/015.cls#L352), [354](Reports/015.cls#L354)
