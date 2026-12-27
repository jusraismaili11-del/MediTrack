# User guide

## 1. First start

The list is empty when you open MediTrack for the first time. Go to **Medicines** to add your own, or click **Add sample data** to try the app with examples.

![First start](images/first-start.png)

## 2. Dashboard

The cards show how many medicines you have and how many need attention. The table lists the most urgent ones first. Click a card to see the medicines behind the number.

![Dashboard](images/dashboard.png)

## 3. Add a medicine

1. Open **Medicines** and click **Add**.
2. Fill in the fields. Name and category are required.
3. In **Warn me at**, enter the quantity at which you want a low stock warning.
4. Click **Save**.

![Add a medicine](images/add-medicine.png)

If something is missing, a message explains what to correct:

![Validation message](images/validation.png)

## 4. Edit or delete a medicine

- **Edit:** select a row and click **Edit**, or double-click the row.
- **Delete:** select a row and click **Delete**, or press the Delete key. The app asks you to confirm.

![Medicines](images/medicines.png)

## 5. Search, filter and sort

- Type in **Search** to look through names, strengths and notes.
- Choose a category or a status to filter the list.
- Choose a field in **Sort by**, or click a column title. Click the title again to turn the order around.
- Click **Clear filters** to see everything again.

![Filtered list](images/filter.png)

## 6. Record a dose

1. Select a medicine and click **Take dose**.
2. Enter the amount and click **Record**.

The stock goes down and the dose appears in the history. The button is not available for medicines that have expired or are out of stock.

![Take dose](images/take-dose.png)

## 7. Dose history

Search by medicine name or choose a date range.

![Dose history](images/history.png)

## 8. Reports

The charts show the medicines per category and the doses of the last 7 days. Click **Save report as text file** to keep or print a report.

![Reports](images/reports.png)

## 9. Import and export

- **Export CSV** saves the medicines you currently see, so you can filter first.
- **Import CSV** adds medicines from a file. Medicines that are already in the list are not added twice, and rows with invalid values are skipped and counted.

The first line of the file must be:

```
Name,Category,Strength,Quantity,MinimumQuantity,ExpiryDate,Notes
```

Dates are written as year-month-day, for example `2027-05-31`.

## 10. Dark theme

Click **Dark theme** at the bottom of the menu.

![Dark theme](images/dark-theme.png)

## Where is my data?

Every change is saved automatically. To make your own backup, copy this folder: `%LocalAppData%\MediTrack`
