# Three-Layer WinForms (lite sample)

This is the companion sample for the article *Keep SQL Out of Your Forms: A Three-Layer Rule for WinForms Apps* (https://purupurusystems.com/winforms-three-layer/). It shows the rule with one screen and one data module.

```
Screens  ──►  Data  ──►  Common
(forms)       (SQL)      (helpers)
```

References point one way only. SQL is written only in `Data`, and `Common` has no SQL and no UI.

## Run it (no database needed)

1. Open `ThreeLayerLite.sln` in Visual Studio 2019/2022, or run `dotnet build` in this folder.
2. Start `Screens`. `app.ini` defaults to `Provider=Fake`, so the list is filled from memory.

## Run it against SQL Server

LocalDB is installed with Visual Studio and starts on demand, so you don't need a SQL Server service running.

1. Run `db\schema.sql` in SSMS (or `sqlcmd -S "(localdb)\MSSQLLocalDB" -i db\schema.sql`).
2. In the output folder, edit `app.ini`: `Provider=SqlServer` and your connection string.
3. Start `Screens` again. The same screen now shows the rows from the database.

## Layout

| Project | May contain | Must not contain |
|---|---|---|
| `src/Common` | INI reader, settings, small helpers | SQL, `System.Data.SqlClient`, WinForms |
| `src/Data` | `DataModuleBase`, data modules with SQL, interfaces, fakes | anything from Screens |
| `src/Screens` | forms, event handlers, calls to data module interfaces | SQL text, connections, readers |

Requirements: .NET Framework 4.8 developer pack (included with Visual Studio 2019/2022). No NuGet packages.

## License and support

MIT License, see `LICENSE`. Copyright (c) 2026 Purupuru Systems.

This repository is a reduced sample, provided as-is. There is no support, and issues and discussions are disabled. Questions and requests are welcome at the contact on the About page of the Purupuru Systems site, but an answer isn't promised. Serious errors get fixed.
