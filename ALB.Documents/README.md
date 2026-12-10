# Документация проекта ALB

В этой папке фиксируются согласованные правила новой системы, изменения при переносе и открытые вопросы. При дальнейшем обсуждении решения записываются под своим номером в реестре Р01–Р26. Проверенное поведение старой ALBASE и ссылки на Access, VBA и PostgreSQL хранятся отдельно. [Инвентаризация ALBASE](../ALBASE_Inventory/Database_Inventory.md) · [Функциональная матрица старой ALBASE](../ALBASE_Inventory/Functional_Matrix.md)

- [Решения и открытые вопросы миграции](Migration_Decisions.md)
- [Согласованные правила и границы переноса](Migration_Scope.md)
- [Проектная функциональная матрица](Migration_Functional_Matrix.md)
- [Проектные заметки по модулям](Module_Design_Notes.md)
- [Проектная адресная матрица](Address_Migration_Matrix.md) и [сопоставление адресных данных](Address_Data_Mapping.md)

## Документация по проектам

Документация реализации размещается в `ALB.Documents/<имя проекта>/`. При изменениях обновляем описание модели или сценария, причины решений, порядок проверки и открытые вопросы. Причины, важные непосредственно при чтении реализации, поясняем рядом с кодом. Согласованные бизнес-правила продолжаем вести в общем реестре решений.

- [ALB](ALB/README.md) · [Структура Razor-компонентов](ALB/README.md#структура-razor-компонентов) · [Улицы, клиенты и контакты](ALB/Address_Clients_and_Contacts.md) · [Projects](ALB/Projects.md) · [Поиск проектов](ALB/Projects.md#поиск-и-фильтры) · [Администрирование](ALB/Admin.md) · [Журнал замечаний](ALB/Directory_Review_Notes.md) · [Прокрутка контактов](ALB/Directory_Review_Notes.md#11-задержка-при-прокрутке-списка-контактов) · [Первое открытие контактов](ALB/Directory_Review_Notes.md#12-задержка-при-первом-открытии-контактов) · [Локальный PostgreSQL](ALB/README.md#подключение-к-локальному-postgresql) · [Навигация через codebase-memory](ALB/README.md#навигация-через-codebase-memory)
- [ALB.AppModel](ALB.AppModel/README.md) · [Каталог сервисов](ALB.AppModel/Services.md) · [Клиенты и контакты](ALB.AppModel/Client_Directory_Service.md) · [Сервис Projects](ALB.AppModel/Services.md#projects) · [Виртуализация списков](ALB.AppModel/Virtual_Grids.md)
- [ALB.CommonLibrary](ALB.CommonLibrary/README.md)
- [Прайс-лист в меню ALB и ручное редактирование](ALB/Price_List.md) · [Группы и справочник поставщиков](ALB/Price_List.md#группы-и-справочник-поставщиков)
- [ALB.DataModel](ALB.DataModel/README.md) · [Схемы и временные данные](ALB.DataModel/README.md#схемы-и-временные-данные) · [Перенос связанных данных и контрольные суммы](ALB.DataModel/Client_Workspace.md) · [Перенос проектов и архива ALBASE](ALB.DataModel/Project_Import.md) · [Price List и архив цен](ALB.DataModel/Price_List.md)
- [ALB.IdentityModel](ALB.IdentityModel/README.md)
- [ALB.Resources](ALB.Resources/README.md)
- [ALBASE_Inventory — текстовый индекс VBA](ALBASE_Inventory/README.md)
