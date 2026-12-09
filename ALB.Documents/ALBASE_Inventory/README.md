# Текстовый индекс VBA старой ALBASE

`codebase-memory` 0.12.1 пропускает `.bas` без явной привязки расширения. Для `.cls` он проверяет первые 4 КБ и пропускает файлы с признаками VB6/VBA, поскольку в этой версии язык не зарегистрирован. В выгрузке так пропущены 282 класса. Оставшиеся 25 файлов форм получили парсер Salesforce Apex и попали в граф с ошибками разбора. Для `.cls` проверка содержимого имеет приоритет над `extra_extensions`. [Классификатор `.cls`](https://github.com/DeusData/codebase-memory-mcp/blob/v0.12.1/src/discover/language.c#L1435) · [Порядок выбора парсера](https://github.com/DeusData/codebase-memory-mcp/blob/v0.12.1/src/discover/language.c#L1635)

Индекс `ALBASE-VBA-text` использует побайтные копии из `ALBASE_Inventory/VBA` с конечным суффиксом `.md`. `codebase-memory` принимает их как Markdown и позволяет искать объявления, имена и строки кода через `search_code`. Если в результате указан файл `0060.form.cls.md`, соответствующий оригинал — `VBA/0060.form.cls`. Номер строки совпадает. [Скрипт подготовки копий](../../ALBASE_Inventory/Tools/Update-VbaSearchSources.ps1)

В чатах проекта ALB выбор `ALBASE-VBA-text` для поиска по VBA задан в корневом `AGENTS.md`. [Порядок поиска в проекте](../../AGENTS.md#поиск-по-коду-и-документации)

## Обновление после выгрузки

Из корня ALB запустите скрипт. Он обновляет `ALBASE_Inventory/obj/VbaSearch` и удаляет из него копии экспортов, исчезнувших из `VBA`.

```powershell
.\ALBASE_Inventory\Tools\Update-VbaSearchSources.ps1
```

Затем вызовите инструмент `index_repository` с этими параметрами.

```json
{
  "repo_path": "E:\\ALB\\ALBASE_Inventory\\obj\\VbaSearch",
  "name": "ALBASE-VBA-text",
  "mode": "full",
  "doc_candidates": false,
  "persistence": false
}
```

## Проверка

В графе есть 337 файлов, включая 30 `.bas.md` и 307 `.cls.md`. SHA-256 каждой копии совпала с исходником. `search_code` нашёл `DecimalPoint`, `address_AfterUpdate` и `Property Get check` на строках исходных выгрузок. [Модуль](../../ALBASE_Inventory/VBA/0047.bas#L13) · [Код формы](../../ALBASE_Inventory/VBA/0060.form.cls#L10) · [Класс](../../ALBASE_Inventory/VBA/0019.cls#L29)

Для графа процедур и вызовов требуется выпуск с зарегистрированным парсером VBA. Когда он появится, нужно проверить прямую индексацию `ALBASE_Inventory/VBA` на тех же контрольных процедурах. [Поддержка VBA в разработке](https://github.com/DeusData/codebase-memory-mcp/pull/2564)
