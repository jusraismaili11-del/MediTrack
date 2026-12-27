# Project overview

**Author:** Jusra Ismaili  
**Course:** Visual Programming

## Purpose

Many homes have a box of medicines that nobody checks. Some have expired, and others run out when they are needed. MediTrack keeps the list in one place and shows what needs attention.

MediTrack only keeps a list. It does not give medical advice.

## Main features

| Feature | What it does |
|---|---|
| Dashboard | Shows totals for all, expired, expiring and low medicines, and lists the urgent ones |
| Medicines | Add, view, edit, delete, search, filter and sort |
| Take dose | Records a dose and lowers the stock. Expired medicines are refused |
| Dose history | Shows past doses, with search and a date range |
| Reports | Two charts and a text report |
| Import and export | Reads and writes CSV files that work with Excel |
| Themes | Light and dark. The choice is remembered |
| Help and about | Short instructions inside the app |

## When does the app warn?

- **Expired:** the expiry date is before today.
- **Expiring soon:** the expiry date is within the next 30 days.
- **Low stock:** the quantity is at or below the minimum the user set for that medicine.

## System description

The app has three layers. Each layer only talks to the one below it.

```mermaid
flowchart TD
    A["Screens (Forms, Pages, UI)"] --> B["Logic (Services)"]
    B --> C["Data (JSON and CSV)"]
    C --> D[("data.json")]
```

The data is saved on the user's computer in `%LocalAppData%\MediTrack\data.json`.
