# Price List в ALB.DataModel

9 декабря 2026 года действующий каталог перенесён из локальной PostgreSQL `albase` в `Alb`. Для истории выбран отдельный SQLite на NVMe и сжатый файл каждого снимка на независимом носителе. Основание для разделения — решение Р20. Снимок хранит базовую и специальную цены и дату цены. Для восстановления описаний, состава комплекта и прочих полей карточки нужна копия рабочей PostgreSQL. [Р20](../Migration_Decisions.md#р20) · [Состав прайса ALBASE](../../ALBASE_Inventory/Price_List_Analysis.md) · [Замеры архива](../Price_History_SQLite_PostgreSQL_Benchmark.md)

## Действующий прайс

| Данные ALBASE | Таблицы в `Alb.public` | Загружено |
| --- | --- | ---: |
| `price_list` | `PriceProducts` | 353 263 товара |
| Русские и украинские описания из `price_list` | `PriceProductTranslations` | 629 378 переводов |
| `pl_groups` | `PriceGroups` | 708 групп |
| `price_list_bundles` | `PriceBundleComponents` | 711 строк состава |
| `price_weights` | `PriceWeights` | 1 145 записей веса |
| `price_list_brokers` | `PriceBrokerAssignments` | 8 назначений |
| `suppliers` | `PriceSuppliers`, `PriceSupplierTranslations` | 166 поставщиков, 243 перевода |
| `units` | `PriceUnits`, `PriceUnitTranslations` | 11 единиц, 22 перевода |
| `tax_codes`, `curr_names` | `PriceTaxCodes`, `PriceCurrencies` | 560 таможенных кодов, 4 валюты |

В число переводов входят 314 938 русских и 314 440 украинских записей. Строка перевода создаётся, если в источнике задано хотя бы одно из полей текста или автор правки. Сюда входят и явно сохранённые пустые строки.

Ключ карточки `Id` сохраняет старый `prodid`. Каталожный номер `Code` (`productid`) и внутренний артикул `Article` (`articul`) уникальны по всему каталогу. Связи состава и переводов используют числовой ключ. Текущие, специальные, предыдущие, CIP и NET цены перенесены в исходной точности `double precision`. Сохранены даты, флаги, скидки, ручные и поставщицкие описания, страна, пошлина и исходные ID последних редакторов. Переводы привязаны к справочнику языков. Пустая строка и SQL NULL сохраняют исходные значения. [Модель](../../ALB.DataModel/PriceModels/PriceProduct.cs) · [Связи и индексы](../../ALB.DataModel/Data/PriceListConfiguration.cs)

Проверка подтвердила 113 687 закрытых карточек, 319 комплектов и 4 505 карточек с признаком проверки брокером. Одно назначение брокера общее для всех поставщиков. Оно представлено пустым `SupplierId`. Все восемь назначений связаны с сотрудниками `Alb`. Сборка очереди по будильникам и права брокера относятся к следующему этапу. [Исходная очередь и права](../../ALBASE_Inventory/Price_List_Analysis.md#4-права-доступа-и-проверка-брокером)

Сверка выявила 22 товара с ненайденным ненулевым кодом пошлины, 21 группу с отсутствующим родителем, одну строку комплекта с отсутствующим компонентом и 39 записей веса для отсутствующих товаров. Исходные идентификаторы хранятся рядом с пустой ссылкой. Ещё у 809 товаров единица измерения пуста в самой ALBASE. Открытый вопрос для владельца справочников — какие из этих связей восстанавливать. [Проекции при загрузке](../../ALB.DataModel/DevData/LoadLegacyPriceList.sql)

## Миграция и начальное заполнение

Миграция `20261209163556_PriceListCatalog` создаёт 12 таблиц, ключи и индексы. Начальная загрузка данных запускается отдельно. Скрипт проверяет имя целевой базы, читает источник через `postgres_fdw` в едином снимке только для чтения и сверяет все проецируемые поля перед фиксацией. Если ранее загруженная строка расходится с источником, весь запуск откатывается. Повторный запуск на локальной `Alb` сверил все 12 таблиц и дал ноль вставок. Новые рабочие строки с другими ключами сохраняются. [Миграция](../../ALB.DataModel/Migrations/20261209163556_PriceListCatalog.cs) · [Загрузчик](../../ALB.DataModel/DevData/LoadLegacyPriceList.sql)

Команды для локального стенда выполняются из корня репозитория в PowerShell. База назначения должна содержать предыдущие миграции `AlbDbContext`, языки и перенесённые справочники стран и сотрудников. Команда EF использует настроенное подключение ALB. Для развёртывания через SQL применяется порядок из инструкции пилота. [Настройка EF и применение SQL](Directory_Pilot.md)

~~~powershell
dotnet ef database update --project ALB.DataModel --startup-project ALB --context AlbDbContext
if ($LASTEXITCODE -ne 0) { throw 'EF migration failed' }

$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
Get-Content -Raw -Encoding utf8 ALB.DataModel/DevData/LoadLegacyPriceList.sql |
    docker exec -i alb-postgres psql -X -qw -U postgres -d Alb -v target_db=Alb -v source_db=albase -f -
if ($LASTEXITCODE -ne 0) { throw 'Price List load failed' }
~~~

## Архив снимков

В SQLite загружены **237 снимков 14 поставщиков и 26 799 264 строки цен**. Словарь содержит 315 004 пары «поставщик, код товара». Сохранены пять пустых снимков и восемь сочетаний поставщика и дня с повторными снимками. Исходный диапазон дат — с 4 января 2011 года по 1 января 2200 года. Последняя дата перенесена буквально и требует проверки в ALBASE.

На этой машине поисковый файл расположен в `%LOCALAPPDATA%\ALB\PriceHistory\prices.sqlite3` на NVMe `C:`. Файлы восстановления находятся на независимом физическом диске в `D:\ALB-Backups\PriceHistory\<backupid>.price.tsv.gz`. Для переноса на другую машину оба пути передаются параметрами. В архив входят повторные копии одного дня, пустые снимки, исторические артикулы и исходная дата цены. Таблицы рабочей PostgreSQL перечислены выше. [Схема SQLite](../../ALB.DataModel/DevData/PriceHistory.sql) · [Требования к архиву](../Migration_Functional_Matrix.md#архив-цен-по-товару)

Экспортёр берёт шапки и строки в одной транзакции PostgreSQL `REPEATABLE READ READ ONLY`. Файл содержит версию формата, ID снимка, поставщика, дату, автора, число строк, исходные ID строк, коды товаров, обе цены и дату цены. Артикул в файле кодируется в hex от UTF-8, числовые цены записываются с точностью обратного преобразования PostgreSQL. SHA-256 покрывает шапку и строки в порядке `priceid`. Файл публикуется по ID без перезаписи. Совпадение ID с другим содержимым останавливает повторный перенос. Для публикации нужен том с поддержкой жёстких ссылок, например NTFS. [Экспорт и восстановление](../../ALB.DataModel/DevData/price_history.py)

Загрузчик проверяет число строк и SHA-256. В одной транзакции SQLite публикует шапку, новые артикулы поставщика и строки истории. Читатели видят завершённый снимок. Ключ истории сохраняет поставщика, ID артикула, дату и ID снимка и исходный ID строки. Это различает повторные снимки за день и позиции с одинаковой ценой. Режим WAL поддерживает одновременное чтение. Восстановление на чистой машине требует файлов снимков и команды `load`. [Схема поиска](../../ALB.DataModel/DevData/PriceHistory.sql)

~~~powershell
$priceCopies = 'D:\ALB-Backups\PriceHistory'
$priceIndex = Join-Path $env:LOCALAPPDATA 'ALB\PriceHistory\prices.sqlite3'
$runtime = Get-AppxPackage -Name 'OpenAI.CodexPrimaryRuntime*' | Sort-Object Version -Descending | Select-Object -First 1
$pricePython = Join-Path $runtime.InstallLocation 'dependencies\python\python.exe'
& $pricePython ALB.DataModel/DevData/price_history.py export $priceCopies --database albase --container alb-postgres
if ($LASTEXITCODE -ne 0) { throw 'Snapshot export failed' }
& $pricePython ALB.DataModel/DevData/price_history.py load $priceCopies $priceIndex
if ($LASTEXITCODE -ne 0) { throw 'Archive load failed' }
~~~

Пример использует установленный на этом компьютере Python из Codex. На другом стенде в `$pricePython` достаточно указать Python 3.9 или новее со стандартным модулем `sqlite3`. Для источника с локальным `psql` можно опустить `--container` и передать настройки подключения через переменные PostgreSQL. Пакеты хранятся в каталоге для одного источника ALBASE.

Цена на дату определяется по последнему снимку поставщика. При равной дате выбирается наибольший ID снимка. Если товара в выбранной копии нет, запрос возвращает пустой результат. Параметры запроса — ID поставщика, календарная дата в формате ISO и точный каталожный номер. [Правило выбора](../Migration_Functional_Matrix.md#архив-цен-по-товару)

~~~sql
WITH chosen AS (
    SELECT supplier_id, snapshot_date, snapshot_id
    FROM snapshots WHERE supplier_id = :supplier AND snapshot_date <= :day
    ORDER BY snapshot_date DESC, snapshot_id DESC LIMIT 1
)
SELECT h.snapshot_date, h.snapshot_id, h.source_row_id, h.price_date, h.base_price, h.special_price
FROM chosen c
JOIN articles a ON a.supplier_id = c.supplier_id AND a.product_code = :code
JOIN history h ON h.supplier_id = c.supplier_id AND h.article_id = a.article_id
    AND h.snapshot_date = c.snapshot_date AND h.snapshot_id = c.snapshot_id
ORDER BY h.source_row_id;
~~~

## Проверка переноса

- Решение `ALB.sln` собрано в Release. Проверка `dotnet ef migrations has-pending-model-changes` для `AlbDbContext` подтвердила соответствие модели снимку миграции.
- В PostgreSQL после повторной загрузки все исходные строки прошли сверку. В системном каталоге базы `Alb` отсутствуют обе старые таблицы снимков `price_backups` и `price_backups_prices`.
- Повторная выгрузка из ALBASE проверила SHA-256 всех 237 файлов и 26 799 264 строк. Повторная загрузка в SQLite проверила все 237 снимков и опубликовала ноль новых. Размер сжатых файлов на резервном диске составил 393 035 739 байт.
- В SQLite сверены шапка и фактическое количество строк истории каждого снимка с PostgreSQL. `PRAGMA quick_check` вернула `ok`, `PRAGMA foreign_key_check` вернула ноль нарушений. После закрытия писателя файл SQLite занял 1 366 048 768 байт.
- Все 202 строки истории товара `00000001600L` поставщика 6 совпали с ALBASE. Запрос на 1 декабря 2026 года выбрал снимок 388, исходную строку 49468651, базовую цену 392 и специальную 0. Исходная дата цены — 2 ноября 2026 года. План SQLite использовал индекс снимков и первичные ключи словаря и истории.
- На пустом тестовом индексе восстановлены снимок 214 с четырьмя строками и пустой снимок 244. Повторный запуск опубликовал ноль снимков. Загрузчик отклонил файл с подменённой контрольной суммой, обе ранее проверенные копии остались доступны.

## Данные ручного редактора

Миграция `20261210115409_PriceSupplierDirectory` связывает `PriceChanges.SupplierId` с `PriceSuppliers.Id` в `Alb.public`. Карточка использует системную версию `xmin`. Названия и адреса сохраняются через `PriceSupplierTranslations`, а журнал создаётся в той же транзакции. На отдельной базе подтверждены записи журнала для создания и правки и отказ при конкурирующем обновлении. После применения в локальной `Alb` сверены 166 поставщиков, 708 групп и ноль тестовых поставщиков. [Миграция](../../ALB.DataModel/Migrations/20261210115409_PriceSupplierDirectory.cs)

Миграция `20261209172106_PriceListOperations` добавляет в `Alb.public` журнал `PriceChanges` и задания `PriceReviewAlarms`, которые создаёт редактор. Для проверки конкурирующих правок товаров и групп используется системная версия строки PostgreSQL `xmin`. Группа и её цены пересчитываются одной транзакцией. Отдельная SQLite открывается карточкой только для чтения. [Миграция](../../ALB.DataModel/Migrations/20261209172106_PriceListOperations.cs) · [Проверка из браузера](../ALB/Price_List.md#развёртывание-и-проверка)

Загрузчик каталога держит проекции сверки в `pg_temp`. Внешние таблицы `price_source`, сервер FDW и сопоставление пользователя создаются внутри транзакции и удаляются до фиксации. Проверка системного каталога после загрузки подтвердила отсутствие этих объектов. Браузерные сценарии записи выполняются в отдельной базе. В рабочей `Alb.public` хранятся карточки, справочники и операции приложения. [Скрипт загрузки](../../ALB.DataModel/DevData/LoadLegacyPriceList.sql)
