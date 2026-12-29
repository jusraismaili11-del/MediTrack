# Project overview

**Author:** Jusra Ismaili  
**Course:** Visual Programming

## Purpose

Many homes have a box of medicines that nobody checks. Some have expired, and others run out when they are needed. MediTrack keeps the list in one place and shows what needs attention. It does not give medical advice.

## Main features

| Tab | What it does |
|---|---|
| Dashboard | Shows totals and the medicines that need attention |
| Medicines | Add, view, edit, delete, search, filter, take one, export to CSV |
| Dose history | Shows which medicines were taken and when |
| Reports | Chart of medicines per category |
| About | Short help and information |

## When does the app warn?

- **Expired:** the expiry date is before today.
- **Expiring soon:** the expiry date is within the next 30 days.
- **Low stock:** the quantity is at or below the minimum set for that medicine.

## System description

The code is separated into classes with one job each. The forms show the data, `MedicineService` contains the logic, and `DataStore` loads and saves the file.

The data is saved in `%LocalAppData%\MediTrackShort\data.json`.
