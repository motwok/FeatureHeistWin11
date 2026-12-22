# Accessibility

Feature Heist consists of an MSI installer with dialogs and PowerShell scripts. Everything the installer
does can also be done without its dialogs.

## Using it

- **Installer:** dialogs in 38 languages. To install without any dialog, use `msiexec` with `/qn` and the
  properties shown in the [README](README.md#msi).
- **Scripts:** plain text without color. `Install-All.ps1` asks one question if LBFO cannot be installed;
  unattended it skips LBFO.

## Known limitations

- **Installer with a screen reader:** on the page for the Windows Server medium, the field for the ISO is
  announced as "WixUI_Bmp_Banner" and the field for the folder without a name. Both buttons next to them are
  announced only as "Browse". The order is: ISO, its button, folder, its button. Workaround: the installation
  without dialogs.
- **Installer with a dark contrast theme:** the headings of all pages and the text of the first and last page
  are white on a white picture and cannot be read. The buttons, lists and other text are readable. Workaround:
  a light theme, or the installation without dialogs.
- **`LbfoAdmin.exe`:** the window for NIC teaming is a Microsoft program from Windows Server. Barriers in it
  cannot be fixed here.
- **Translations:** English and German are written by hand, all other languages are machine-translated.
- **Diagrams:** the documentation contains Mermaid diagrams, which screen readers may not read in a useful
  way. The text around each diagram says the same; if something is missing there, please report it.
- **Language:** the documentation is in English only.

## Reporting a barrier

If something in Feature Heist or its documentation is hard or impossible for you to use, please open a
[bug report](https://github.com/motwok/FeatureHeistWin11/issues/new?template=bug_report.yml). You do not need to
tell anything about a disability. Helpful, as far as you can:

- what you wanted to do and what happened instead
- the version of Feature Heist and your operating system
- the assistive technology you use, if any, and its version

Screenshots and recordings are optional. If a required field of the form does not fit, write "n/a".

Reports get the
[`accessibility`](https://github.com/motwok/FeatureHeistWin11/issues?q=is%3Aissue+label%3Aaccessibility)
label. If there is a workaround, it is posted in the issue. This is a single-maintainer project, so there is
no promised time for a fix.

## Tested environments

Tested on 2026-12-22 with the screen reader NVDA 2026.3.3 on Windows 11, using the text it speaks and
sends to a braille display:

- First two dialogs of the installer on a computer where Feature Heist is already installed, and the cancel
  dialog: all controls are reachable with Tab and announced with name and type.
- Dialogs of a first installation up to the button "Install", the cancel dialog and the page after a failed
  installation: all controls are reachable with Tab, with the limitation named above.
- Installer with the contrast theme "High Contrast Black": usable with the limitation named above. With 200 %
  scaling: all text is complete and readable.

A successful installation was not tested. No other screen reader and no physical braille display has been
tested, and no conformance with a standard such as WCAG is claimed. Reports about what works and
what does not are welcome.

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md). For changes to output or documentation:

- Output stays readable as plain text, line by line, without color, animation or redrawing.
- Everything the installer dialogs offer is also available as a property for `/qn`.
- Images get an alternative text (an empty one if they are only decoration), and a diagram is also
  explained in the text.

## Maintenance

The maintainer ([@motwok](https://github.com/motwok)) keeps this page up to date. If something here is
wrong or missing, please open an issue.
