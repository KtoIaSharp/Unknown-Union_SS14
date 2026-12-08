ent-PhotoCamera = фотоаппарат
    .desc = Простой фотоаппарат для паспортных снимков на удостоверение.

ent-WorkPhoto = фотография
    .desc = Портретная фотография. Её можно приложить к удостоверению о работе.

photo-camera-no-target = Снимать можно только людей.
photo-camera-taken = Снимок готов.
photo-camera-taken-floor = Снимок готов, но фотография выпала на пол.
work-photo-name = фотография — {$name}

ent-PositionScanner = сканер должности
    .desc = Считывает удостоверение и заносит должность, тег и имя в реестр государства.

ent-WorkRegistryConsole = консоль управления должностями
    .desc = Реестр должностей и тегов государства. Через неё увольняют с должности: карта остаётся, но её тег больше не действует.

ent-WorkRegistryStamp = государственная печать реестра
    .desc = Ставится на подписанное удостоверение о работе. Без печати сканер должности карту не читает.

# --- удостоверение ---
work-card-issued-name = удостоверение: {$holder}
work-card-issued-desc = Пластиковая карта с должностью, подписями и фотографией владельца.
work-card-window-title = Удостоверение о работе
work-card-holder = Владелец:
work-card-position = Должность:
work-card-employer = Работодатель:
work-card-workplace = Место работы:
work-card-tag = Рабочий тег:
work-card-date = Дата:
work-card-signatures = Подписи:
work-card-signature = Подпись:
work-card-signatures-state = подписано от имени государства
work-card-photo = Фото
work-card-unknown = не указано
work-card-no-tag = нет
work-card-unsigned = не подписано
work-card-no-photo = нет фотографии
work-card-revoked = ТЕГ ОТОЗВАН
work-card-photo-attached = Фотография приложена к удостоверению.
work-card-no-photo-to-attach = Возьмите фотографию во вторую руку.
work-card-footer = Удостоверение оформляется по подписанному договору. Тег действует, пока его не отозвали из консоли должностей.
work-card-stamp = Печать реестра:
work-card-stamped = {$name}
work-card-no-stamp = нет печати
registry-stamp-applied = Печать реестра поставлена: {$name}.
registry-stamp-no-state = без государства
registry-stamp-already = На карте уже стоит печать реестра.
registry-stamp-not-signed = Печать ставят только на полностью подписанное удостоверение.
work-id-examine-stamped = [color=gold]Печать реестра:[/color] {$name}
work-id-examine-no-stamp = [color=#ff5555]Печати реестра нет.[/color]
work-id-verb-open = Открыть удостоверение
work-id-examine-revoked = [color=#ff5555]Тег отозван государством.[/color]

# --- консоль управления должностями ---
work-registry-title = Консоль управления должностями
work-registry-unbound = Сначала закрепите за государством.
work-registry-unbound-short = Не закреплена за государством
work-registry-faction = Государство: {$name}
work-registry-summary = Записей: {$count}, тегов: {$tags}
work-registry-empty = Реестр пуст. Отсканируйте удостоверение сканером должности.
work-registry-entry-details = тег: {$tag} · назначил: {$employer} · {$date}
work-registry-fire = Уволить
work-registry-restore = Восстановить
work-registry-fired = {$name} уволен(а) с должности: тег больше не действует.
work-registry-restored = {$name} восстановлен(а): тег снова действует.
work-registry-entry-missing = Запись не найдена.
work-registry-access-button = Настроить доступ
work-registry-access-title = Доступ к консоли
work-registry-access-use = Может пользоваться
work-registry-access-edit = Может редактировать
work-registry-access-no-tags = Тегов пока нет: отсканируйте первое удостоверение.
work-registry-access-footer = Пустой список слева пускает всех. Теги берутся из отсканированных удостоверений.
work-registry-access-saved = Списки доступа обновлены.
work-registry-no-power = Консоль обесточена.
work-registry-no-access = У вас нет доступа к консоли.
work-registry-save = Сохранить
work-registry-cancel = Отмена
work-registry-close = Закрыть
work-registry-footer = Увольнение не портит карту: тег просто перестаёт действовать на консолях и рабочих станциях.

position-scanner-unbound = Сначала закрепите сканер за государством.
position-scanner-no-card = Возьмите удостоверение во вторую руку.
position-scanner-empty = В удостоверении нет имени и должности.
position-scanner-no-stamp = На удостоверении нет печати реестра.
position-scanner-scanned = {$name} — должность «{$position}» внесена в реестр.

uu-construction-step-paper = лист бумаги

ent-TypewriterKit = коробка с деталями печатной машинки
    .desc = Детали для сборки печатной машинки. Вскройте коробку, чтобы получить материалы.

kit-box-unpacked = Вы вскрыли коробку и вытряхнули содержимое.

position-scanner-wrong-state = Печать реестра принадлежит другому государству.
registry-stamp-wrong-state = Карта подписана от имени другого государства.

faction-bound-verb = Закрепить за государством
faction-bound-done = Закреплено за государством «{$name}».
faction-bound-already = Уже закреплено за государством.
faction-bound-no-state = Нужно государство, чтобы закрепить.

position-scanner-revoked = Тег отозван: карта больше не применяется.
work-card-revoked-by = ТЕГ ОТОЗВАН: {$state}, {$date}

# Паспорт
ent-PassportBlank = бланк паспорта
    .desc = Пустая форма паспорта. Паспортный стол заполняет её и заверяет.
ent-WorkIdCardBlank = пустой бланк удостоверения
    .desc = Пустая пластиковая карта. Оформляется по подписанному договору о трудоустройстве.
ent-PassportDesk = паспортный стол
    .desc = Заполняет бланки паспортов: имя, фото, возраст, раса и гражданство.
ent-DocumentFabricator = станок документов
    .desc = Печатает пустые бланки документов из бумаги.

passport-window-title = Паспорт
passport-no-photo = нет фотографии
passport-unknown = —
passport-blank = пустой бланк
passport-blank-hint = Бланк не заполнен. Обратитесь в паспортный стол.
passport-no-citizenship = без гражданства
passport-label-name = Имя: {$value}
passport-label-species = Раса: {$value}
passport-label-age = Возраст: {$value}
passport-label-citizenship = Гражданство: {$value}
passport-label-id = ИД паспорта: {$value}
passport-issued-name = паспорт: {$id}
passport-issued-line = Выдан: {$who}, {$date}
passport-voided = ПАСПОРТ АННУЛИРОВАН
passport-footer = Первая страница — гражданство: чей это паспорт. ИД из четырёх символов нужен для поиска в реестре.
passport-examine-blank = Пустой бланк паспорта.
passport-examine-id = [color=gold]ИД паспорта:[/color] {$id}
passport-examine-holder = [color=gold]Имя:[/color] {$name}
passport-examine-citizenship = [color=gold]Гражданство:[/color] {$state}
passport-examine-voided = [color=red]Паспорт аннулирован.[/color]

passport-desk-title = Паспортный стол
passport-desk-issue = Заверить и выдать
passport-desk-footer = Положите бланк паспорта и фотографию в слоты стола. Нажмите «Выбрать цель» и укажите человека прицелом — имя, раса и возраст подставятся сами, ИД присваивается при заверении.
passport-desk-needs-blank = В слоте стола нет пустого бланка паспорта.
passport-desk-issued = Паспорт выдан. ИД: {$id}
passport-desk-bound = Государство: {$state}
passport-desk-unbound = Стол не закреплён за государством.
passport-desk-no-passport = Бланк: нет
passport-desk-has-passport = Бланк: лежит на столе
passport-desk-no-photo = Фотография: нет
passport-desk-has-photo = Фотография: лежит на столе
passport-desk-pick-target = Выбрать цель
passport-desk-target-selected = Цель выбрана: {$name}
passport-desk-needs-target = Сначала выберите цель прицелом.
passport-desk-bad-target = Это не человек или он слишком далеко.


# Паспортный реестр
ent-PassportRegistryConsole = консоль паспортного реестра
    .desc = Ищет выданные паспорта по ИД или имени и аннулирует их.
passport-registry-title = Паспортный реестр
passport-registry-faction = Государство: {$state}
passport-registry-faction-none = Все паспорта (консоль не закреплена)
passport-registry-search = Поиск по ИД или имени:
passport-registry-search-placeholder = например A7K2
passport-registry-empty = Паспортов нет.
passport-registry-entry-main = {$id} · {$name} · {$species}
passport-registry-entry-details = Гражданство: {$state} · выдан {$date} · {$who}
passport-registry-void = Аннулировать
passport-registry-restore = Восстановить
passport-registry-voided-label = АННУЛИРОВАН
passport-registry-voided = Паспорт {$id} аннулирован.
passport-registry-restored = Паспорт {$id} восстановлен.
passport-registry-entry-missing = Такого паспорта нет в реестре.
passport-registry-close = Закрыть
passport-registry-footer = Аннулированный паспорт остаётся в реестре, но помечается как недействительный.
