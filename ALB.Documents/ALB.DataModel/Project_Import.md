# Перенос проектов и архива ALBASE

## Проекты в public

`Alb.public."Projects"` хранит перенесённые проекты и черновики ALB. Реестр, карточки и история клиента или контакта читают эту таблицу. Для каждой строки из `albase.public.projects` сохранены значения всех 43 колонок. Исходный `projectid` записан в уникальный `"LegacyId"`. У черновиков `"LegacyId"` пуст, а прежний GUID сохранён для адресов карточек, аудита и уведомлений. [Миграция NativeProjects](../../ALB.DataModel/Migrations/20261209165401_NativeProjects.cs) · [Маршруты карточек](../ALB/Projects.md)

Связи с автором, владельцем, организацией и контактом сопоставляются по старым ключам справочников. Родитель проекта сопоставляется по `parent_projectid`. Записаны все 10 родительских связей и все авторы и владельцы. У 24 проектов в источнике отсутствует организация, у 201 выбран контакт с ключом 0, ещё у 22 указан ключ отсутствующего контакта. Исходные ключи сохранены и для таких записей. У одного проекта организация проекта расходится с организацией его контакта в ALBASE. Сохранены обе исходные ссылки. [Модель](../../ALB.DataModel/ProjectModels/Project.cs) · [Загрузка проектов](../../ALB.DataModel/DevData/SyncLegacyProjects.sql)

### Конфигурации для поиска

`ProjectSearch` добавляет к `public."Projects"` массив `"EquipmentConfigurations"` в `jsonb`. В нём хранятся строка конфигурации и четыре пары из исходного ключа уровня и его названия. Скрипт берёт все версии предложения из `v_offers_eq_types_by_projectid`, которое объединяет `offer` и `offer2`. Названия разрешаются через `insteq_types`. Полные совпадения внутри проекта сворачиваются, поскольку для поиска достаточно одной подходящей конфигурации. Это оставляет все сочетания уровней в границах одного предложения. [Миграция](../../ALB.DataModel/Migrations/20261209192941_ProjectSearch.cs) · [Представление ALBASE](../../albase_schema.backup#L16069) · [Фильтры](../ALB/Projects.md#поиск-и-фильтры)

## Архив в deleted

В `Alb.deleted` восстановлены исходные таблицы `albase.deleted` с прежними именами, типами, ключами и данными. Это `alarms`, `city`, `client_eq`, `client_interests`, `clients`, `contacts`, `contacts_eq`, `contacts_facts`, `contacts_inst_eq`, `contacts_installed` и `contacts_interests`. При завершении переноса скрипт сравнивает набор таблиц и все строки с архивом источника.

`albase_directory_t0` хранила начальный снимок сверки справочников. Его строки и типы колонок сохраняются в `temp."LegacyDirectoryLoad"`. Служебные таблицы доставки клиентских данных из `albase_workspace` также находятся в `temp`. После сверки удаляются прежние вспомогательные схемы, дублирующая таблица проектов и строки вида `Project` из `DirectoryBusinessReferences`. [Схемы и временные данные](README.md#схемы-и-временные-данные) · [Сверка справочников](Directory_Sync.md) · [Доставка клиентских данных](Client_Workspace.md) · [Завершение переноса](../../ALB.DataModel/DevData/FinalizeLegacyLayout.sql)

## Порядок переноса

1. Создать полную резервную копию целевой базы. Применить миграции `NativeProjects` и `ProjectSearch`. Первая переносит черновики со всеми прежними GUID, вторая готовит массив конфигураций. Целевые справочники и пользователи ALBASE загружаются перед сопоставлением ссылок проектов.
2. Снять схему `deleted` из `albase` через `pg_dump` и восстановить её в целевую базу через `pg_restore --single-transaction`. Восстановление рассчитано на первое создание архива в целевой базе.
3. Выполнить `SyncLegacyProjects.sql` и `FinalizeLegacyLayout.sql` в целевой базе, передав `-v source_db=albase -v target_db=Alb`. Оба скрипта читают источник через временные таблицы FDW в режиме чтения. Загрузка сравнивает поля по каждому `projectid` перед фиксацией. Повторный запуск с тем же источником пропускает совпадающие строки.

```powershell
docker exec alb-postgres pg_dump -w -U postgres -d albase --schema=deleted --format=custom --file=/tmp/albase-deleted.backup
docker exec alb-postgres pg_restore -w -U postgres -d Alb --no-owner --no-acl --single-transaction /tmp/albase-deleted.backup
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
Get-Content -Raw -Encoding utf8 -LiteralPath 'ALB.DataModel/DevData/SyncLegacyProjects.sql' |
    docker exec -i alb-postgres psql -X -w -U postgres -d Alb -v source_db=albase -v target_db=Alb -f -
Get-Content -Raw -Encoding utf8 -LiteralPath 'ALB.DataModel/DevData/FinalizeLegacyLayout.sql' |
    docker exec -i alb-postgres psql -X -w -U postgres -d Alb -v source_db=albase -v target_db=Alb -f -
```

## Сверка

В `albase` запрос `SELECT count(*) FROM public.projects;` вернул 23 977. В `Alb` то же количество должны дать строки `public."Projects"` с заполненным `"LegacyId"`. Все проектные записи прежнего реестра удаляются после обнаружения их исходных ключей в новой таблице.

```sql
SELECT count(*) FROM public."Projects" WHERE "LegacyId" IS NOT NULL;
SELECT count(*) FROM public."DirectoryBusinessReferences" WHERE "Kind" = 1;
SELECT nspname
FROM pg_namespace
WHERE nspname <> 'information_schema' AND nspname !~ '^pg_'
ORDER BY nspname;
```

В рабочей `Alb` подтверждены 23 977 исходных ключей, 10 родительских связей и 11 архивных таблиц с первичными ключами. Сверка архива прошла по всем строкам. Повторная загрузка изменила 0 проектов. На копии отдельно проверено сохранение GUID черновика. Сверка исходного снимка справочников дала 0 расхождений. Повторная синхронизация справочников в режиме снимков и обновление клиентских данных дали 0 изменений.

На отдельных копиях также проверена доставка одного изменения через журнал справочников. Первый проход записал событие, повтор подтвердил его источнику без повторного пакета. [Регламент синхронизации](Directory_Sync.md)

Для обновления ранее загруженной базы после применения `ProjectSearch` достаточно повторно выполнить `SyncLegacyProjects.sql`. На копии и в рабочей `Alb` записана 32 881 уникальная конфигурация сопоставленных предложений у 23 826 проектов. Повторный запуск на копии занёс 0 изменений. До фиксации рабочей транзакции совпали контрольные суммы всех остальных полей проектов.
