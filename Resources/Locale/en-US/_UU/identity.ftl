ent-PhotoCamera = photo camera
    .desc = A simple camera for passport photos on work IDs.

ent-WorkPhoto = photograph
    .desc = A portrait photograph. It can be attached to a work ID.

photo-camera-no-target = You can only photograph people.
photo-camera-taken = The photo is ready.
photo-camera-taken-floor = The photo is ready, but it fell on the floor.
work-photo-name = photograph — {$name}

ent-PositionScanner = position scanner
    .desc = Reads a work ID and records the position, tag and name in the state registry.

ent-WorkRegistryConsole = positions console
    .desc = The registry of the state's positions and tags. Positions are revoked through it: the card stays, but its tag no longer applies.

ent-WorkRegistryStamp = state registry seal
    .desc = Pressed onto a fully signed work ID. Without the seal the position scanner will not read the card.

# --- work ID ---
work-card-issued-name = work ID: {$holder}
work-card-issued-desc = A plastic card with a position, signatures and the holder's photograph.
work-card-window-title = Work ID
work-card-holder = Holder:
work-card-position = Position:
work-card-employer = Employer:
work-card-workplace = Workplace:
work-card-tag = Work tag:
work-card-date = Date:
work-card-signatures = Signatures:
work-card-signature = Signature:
work-card-signatures-state = signed on behalf of the state
work-card-photo = Photo
work-card-unknown = not specified
work-card-no-tag = none
work-card-unsigned = unsigned
work-card-no-photo = no photograph
work-card-revoked = TAG REVOKED
work-card-photo-attached = The photograph is attached to the work ID.
work-card-no-photo-to-attach = Hold a photograph in your other hand.
work-card-footer = A work ID is issued from a signed contract. The tag applies until it is revoked from the positions console.
work-card-stamp = Registry seal:
work-card-stamped = {$name}
work-card-no-stamp = no seal
registry-stamp-applied = The registry seal is pressed on: {$name}.
registry-stamp-no-state = no state
registry-stamp-already = The card already bears the registry seal.
registry-stamp-not-signed = The seal goes only on a fully signed work ID.
work-id-examine-stamped = [color=gold]Registry seal:[/color] {$name}
work-id-examine-no-stamp = [color=#ff5555]No registry seal.[/color]
work-id-verb-open = Open work ID
work-id-examine-revoked = [color=#ff5555]The tag was revoked by the state.[/color]

# --- positions console ---
work-registry-title = Positions console
work-registry-unbound = Bind it to a state first.
work-registry-unbound-short = Not bound to a state
work-registry-faction = State: {$name}
work-registry-summary = Entries: {$count}, tags: {$tags}
work-registry-empty = The registry is empty. Scan a work ID with the position scanner.
work-registry-entry-details = tag: {$tag} · appointed by: {$employer} · {$date}
work-registry-fire = Dismiss
work-registry-restore = Restore
work-registry-fired = {$name} has been dismissed: the tag no longer applies.
work-registry-restored = {$name} has been restored: the tag applies again.
work-registry-entry-missing = Entry not found.
work-registry-access-button = Configure access
work-registry-access-title = Console access
work-registry-access-use = Can use
work-registry-access-edit = Can edit
work-registry-access-no-tags = No tags yet: scan the first work ID.
work-registry-access-footer = An empty list on the left lets everyone in. Tags come from scanned work IDs.
work-registry-access-saved = Access lists updated.
work-registry-no-power = The console has no power.
work-registry-no-access = You do not have access to the console.
work-registry-save = Save
work-registry-cancel = Cancel
work-registry-close = Close
work-registry-footer = Dismissal does not damage the card: the tag simply stops applying on consoles and work stations.

position-scanner-unbound = Bind the scanner to a state first.
position-scanner-no-card = Hold a work ID in your other hand.
position-scanner-empty = The work ID has no name or position.
position-scanner-no-stamp = The work ID bears no registry seal.
position-scanner-scanned = {$name} — position "{$position}" recorded in the registry.

uu-construction-step-paper = a sheet of paper

ent-TypewriterKit = typewriter parts box
    .desc = Parts to assemble a typewriter. Open the box to get the materials.

kit-box-unpacked = You pry the box open and shake out its contents.

position-scanner-wrong-state = The registry stamp belongs to another state.
registry-stamp-wrong-state = The card is signed on behalf of another state.

faction-bound-verb = Bind to a state
faction-bound-done = Bound to the state "{$name}".
faction-bound-already = Already bound to a state.
faction-bound-no-state = You need a state to bind it.

position-scanner-revoked = The tag is revoked: this card no longer applies.
work-card-revoked-by = TAG REVOKED: {$state}, {$date}

# Passport
ent-PassportBlank = blank passport
    .desc = An empty passport form. The passport office fills it in and certifies it.
ent-WorkIdCardBlank = blank work certificate
    .desc = An empty plastic card. It is filled from a signed employment contract.
ent-PassportDesk = passport office
    .desc = Fills blank passports: name, photo, age, species and citizenship.
ent-DocumentFabricator = document fabricator
    .desc = Prints blank document forms from paper.

passport-window-title = Passport
passport-no-photo = no photo
passport-unknown = —
passport-blank = blank form
passport-blank-hint = The form is not filled. Visit the passport office.
passport-no-citizenship = no citizenship
passport-label-name = Name: {$value}
passport-label-species = Species: {$value}
passport-label-age = Age: {$value}
passport-label-citizenship = Citizenship: {$value}
passport-label-id = Passport ID: {$value}
passport-issued-name = passport: {$id}
passport-issued-line = Issued: {$who}, {$date}
passport-voided = PASSPORT VOIDED
passport-footer = The first page is citizenship: whose passport this is. The four-character ID is used to find it in the registry.
passport-examine-blank = A blank passport form.
passport-examine-id = [color=gold]Passport ID:[/color] {$id}
passport-examine-holder = [color=gold]Name:[/color] {$name}
passport-examine-citizenship = [color=gold]Citizenship:[/color] {$state}
passport-examine-voided = [color=red]This passport is voided.[/color]

passport-desk-title = Passport office
passport-desk-issue = Certify and issue
passport-desk-footer = Put a blank passport and a photograph into the desk slots. Press "Pick target" and aim at a person — name, species and age fill in automatically; the ID is assigned on certification.
passport-desk-needs-blank = There is no blank passport in the desk slot.
passport-desk-issued = Passport issued. ID: {$id}
passport-desk-bound = State: {$state}
passport-desk-unbound = This desk is not bound to a state.
passport-desk-no-passport = Blank: none
passport-desk-has-passport = Blank: on the desk
passport-desk-no-photo = Photograph: none
passport-desk-has-photo = Photograph: on the desk
passport-desk-pick-target = Pick target
passport-desk-target-selected = Target selected: {$name}
passport-desk-needs-target = Pick a target with the crosshair first.
passport-desk-bad-target = That is not a person or it is too far away.


# Passport registry
ent-PassportRegistryConsole = passport registry console
    .desc = Searches issued passports by ID or name and voids them.
passport-registry-title = Passport registry
passport-registry-faction = State: {$state}
passport-registry-faction-none = All passports (console is not bound)
passport-registry-search = Search by ID or name:
passport-registry-search-placeholder = e.g. A7K2
passport-registry-empty = No passports yet.
passport-registry-entry-main = {$id} · {$name} · {$species}
passport-registry-entry-details = Citizenship: {$state} · issued {$date} · {$who}
passport-registry-void = Void
passport-registry-restore = Restore
passport-registry-voided-label = VOIDED
passport-registry-voided = Passport {$id} voided.
passport-registry-restored = Passport {$id} restored.
passport-registry-entry-missing = There is no such passport in the registry.
passport-registry-close = Close
passport-registry-footer = A voided passport stays in the registry but is marked invalid.
