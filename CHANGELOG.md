# Improvements in version 1.1

- Numbered player, game and gameplay selections remove the need to copy GUIDs for ordinary actions. Full-ID selections and immutable IDs remain supported.
- Grouped menu, current record counts, colored feedback, readable tables and explicit selection confirmation improve navigation. Redirected output stays plain text.
- Input and presentation responsibilities are separated into ConsoleInput and ConsoleView.
- Empty record lists stop early with a useful message; whitespace around Exit works.
- Long displayed text is shortened visibly without splitting Unicode text elements. CSV retains complete values.
- Run.cmd, Run-Demo.cmd and Test.cmd provide Windows launch options. Demo storage stays separate and existing demo data is preserved. Windows script execution remains to be checked on the target machine.
- 63 executed passing cases now cover numbered selections, cancellation, EOF, correction via the menu and Unicode formatting in addition to the original domain/persistence tests.
- README, report drafts, traceability and demonstration instructions are updated. Required target-machine screenshots, hosted account evidence and actual MP4 remain outstanding.
