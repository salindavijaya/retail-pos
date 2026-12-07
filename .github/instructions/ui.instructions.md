---
name: 'WPF screens'
description: 'Thin, touch-friendly, bilingual screens'
applyTo: 'src/Pos.UI/**'
---
# User interface code

- Screens are thin: no business rules, no SQL, no direct hardware calls. They call application services.
- All user-visible text comes from resource files in English and Sinhala; no hard-coded strings. Use the bundled Sinhala font.
- Every action works by touch, mouse and keyboard. Touch targets at least 48 px. No hover-only, double-tap or press-and-hold behaviour. Use the app's own numeric keypad in quantity, payment and PIN dialogs.
- Locked actions show a lock icon and use the one shared PIN dialog, which names what is being authorized.
- Disable action buttons while a command runs, so a double tap cannot submit twice.
- Messages say what happened, what the app did and what the operator can do next. Warnings use icon, colour and text together.
- Follow the checkout layout and shortcuts in `ARCHITECTURE.md` section 5.
