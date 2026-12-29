# Code explanation

All code is in `MediTrack/MediTrack.cs`, in six parts.

| Part | Class | Job |
|---|---|---|
| 1 | `Program` | Starts the app |
| 2 | `Medicine`, `Dose`, `AppData` | Describe the data |
| 3 | `DataStore` | Loads and saves the JSON file |
| 4 | `MedicineService` | The logic: search, add, edit, delete, take a dose, export |
| 5 | `MedicineForm` | The window for adding and editing |
| 6 | `MainForm` | The main window with five tabs and the button events |

## What happens when a medicine is added

1. The `Click` event of the Add button runs `AddButton_Click`, which opens `MedicineForm`.
2. When the user clicks Save, `SaveButton_Click` reads the values and calls `Validate`. If something is wrong, a message appears and the window stays open.
3. `MedicineService.AddAsync` adds the medicine and saves the data.
4. `RefreshAll` shows the new data in every tab.

## Data handling

- Each change is made on a copy and saved first. If saving fails, the old data stays.
- `DataStore` writes a temporary file before it replaces the real one.
- If the file is damaged, the app keeps a copy of it and starts with an empty list.

## Events

| Event | Used for |
|---|---|
| `Load` | Loading the saved data |
| `Click` | All buttons |
| `TextChanged`, `SelectedIndexChanged` | Search and filters |
| `Paint` | Drawing the chart |

## No freezing and no crashes

File work uses `async` and `await`, so the window stays responsive. `RunAsync` catches errors and shows them as a message.
