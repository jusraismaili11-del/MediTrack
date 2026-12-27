# Code explanation

## Project structure

| Folder | Content |
|---|---|
| `Models` | The data classes, such as `Medicine` and `DoseRecord` |
| `Data` | Reading and writing files |
| `Services` | The rules and logic of the app |
| `Pages` | The five pages shown inside the main window |
| `Forms` | The main window and the two dialogs |
| `UI` | Theme, message boxes, dashboard card and bar chart |

## Main classes

| Class | Job |
|---|---|
| `Medicine` | One medicine. It works out its own status (`IsExpired`, `IsExpiringSoon`, `IsLowStock`) |
| `DoseRecord` | One dose taken, linked to a medicine by `MedicineId` |
| `AppData` | Everything that is saved: medicines, doses and the theme |
| `IDataStore`, `JsonDataStore` | Load and save `AppData` as JSON |
| `MedicineCsv` | Converts medicines to CSV and back |
| `MedicineService` | CRUD, search, doses, statistics, import and export |
| `MedicineValidator` | All validation rules in one place |
| `MainForm` | Holds the menu and shows one page at a time |
| `PageControl` | Base class of all pages |

## OOP in the project

- **Encapsulation:** the lists inside `MedicineService` are private. Screens can only change data through its methods.
- **Inheritance:** all pages inherit from `PageControl`, which contains the shared code for errors and waiting. `StatCard` and `BarChart` inherit from `Control`.
- **Polymorphism:** `MainForm` calls `RefreshPage()` without knowing which page is open. Each page overrides it.
- **Interface:** `MedicineService` works with `IDataStore`. A database could replace JSON without changing the service.

## Event-driven workflow

This is what happens when the user saves a new medicine:

1. The `Click` event of the Save button runs `saveButton_Click` in `MedicineEditForm`.
2. `MedicineValidator` checks the values. If one is wrong, an `ErrorProvider` icon and a message appear, and nothing is saved.
3. `MedicineService.AddAsync` checks the rules again, looks for duplicates and saves.
4. The service raises its own event, `DataChanged`.
5. `MainForm` handles `DataChanged` and refreshes the open page.

Other events in the project:

| Event | Used for |
|---|---|
| `Load` | Loading the saved data |
| `FormClosing` | Waiting for a running save before closing |
| `TextChanged`, `SelectedIndexChanged`, `CheckedChanged` | Search, filter and sort as the user types or chooses |
| `SelectionChanged` | Turning Edit, Delete and Take dose on or off |
| `CellFormatting` | Colouring the status column |
| `ColumnHeaderMouseClick` | Sorting by a column |

## How data stays safe

- **Copy first:** `ChangeAsync` makes each change on a copy. The copy becomes the current data only after it was saved. If the disk is full, the screen and the file still match.
- **Temporary file:** `JsonDataStore.SaveAsync` writes `data.json.tmp` and then swaps it with the real file, so the real file is never half written.
- **Backup:** the previous version is kept as `data.json.bak`. If `data.json` is damaged, the app keeps a copy of it, loads the backup and tells the user.
- **One save at a time:** a `SemaphoreSlim` makes the next change wait until the current save is finished.

## No freezing and no crashes

- File work uses `async` and `await`, so the window stays responsive.
- `PageControl.RunAsync` catches errors, shows a friendly message and ignores double clicks.
- `Program.cs` catches any unexpected error on the screen as a last safety net.
