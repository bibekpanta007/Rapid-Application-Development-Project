<p align="center">
  <img src="FinalProject/Assets/logo.png" width="120" alt="Servora logo">
</p>

<h1 align="center">Servora</h1>
<p align="center"><b>Restaurant order & kitchen system</b></p>
<p align="center">SODV2101 Rapid Application Development · Bow Valley College · Fall 2026</p>

---

## About

Servora is a desktop app that helps restaurant staff take orders and keep the dining room and the kitchen in sync.

Servers take orders at the table, the kitchen sees them right away on a live board, and the manager can see sales and manage the restaurant. Servora is made as a product that any restaurant can use, so each restaurant sets its own name and tax rate in the settings. The sample data uses a restaurant called **Demo Restaurant**.

The app is used by staff only (servers, cooks and managers), not by customers.

## Features

### Login
- Each user logs in and goes to the screen for their role (server, cook or manager)
- Passwords are saved as SHA-256 hashes, not plain text
- Full screen login with "show password"

### Server
- All tables on one screen, colored by status (available, occupied, reserved)
- Each table shows its open order, how long ago it was ordered, and a **READY TO SERVE** banner when the kitchen is done
- Take an order: menu by category, cart with + / − / remove, notes for the kitchen
- Total with tax (the tax rate comes from settings)
- Cancel an order before the kitchen starts it
- Serve, take another order (drinks, dessert), show the receipt, and clear the table when guests leave
- Updates by itself every 5 seconds

### Kitchen
- Live board with a card for every open order, oldest first
- Start preparing → Mark ready
- Cards turn red when an order is waiting more than 15 minutes
- Bell sound for new orders (can be turned on or off)
- Handles 10+ orders at once (lunch rush), updates every 3 seconds

### Manager
- **Dashboard:** sales today (vs yesterday), orders, average order, last 30 days, sales line chart, table status chart, top items
- **Sales history:** pick dates, see every completed order, double-click for the receipt, export to CSV
- **Menu:** add, edit and remove items, mark items as sold out
- **Staff:** add, edit and remove users and their roles
- **Tables:** add, edit and remove tables
- **Settings:** restaurant name, tax rate and tax name, and a button to reset the demo data

### Receipt
- Shows every order the table had since the guests sat down, on one bill
- Print preview, can print or save as PDF

## Built with

- C# and Windows Forms (.NET 10)
- SQLite (`Microsoft.Data.Sqlite`)
- Visual Studio 2026

## How to run

1. Install **Visual Studio 2026** with the **.NET desktop development** workload.
2. Clone this repo, or in Visual Studio choose **Clone a repository** and paste the repo link.
3. Open `FinalProject.slnx` and press **F5**.

The database is created automatically the first time the app runs, with sample data in it. Nothing else needs to be installed.

### Demo logins

All passwords are `1234`.

| Role | Username |
|---|---|
| Manager | `manager` |
| Server | `server1` to `server5` |
| Cook | `cook1` to `cook5` |

### Tip: see the live sync

Open the app two times (run `FinalProject.exe` from `bin\Debug\net10.0-windows` twice). Log in as a server in one window and a cook in the other, and put them side by side. When the server sends an order, it shows up in the kitchen within a few seconds.

## Sample data

The database starts with:
- 20 tables
- 50 menu items in 8 categories
- 11 staff (1 manager, 5 servers, 5 cooks)
- About 2,400 past orders over 60 days (for the dashboard and sales history)
- 12 orders in progress (so the kitchen looks busy)

Dates are made relative to when the database is created, so the data always looks current. The manager can put the sample data back with **Settings → Reset demo data**.

The database file is saved in `%LOCALAPPDATA%\Servora\restaurant.db`.

## Project structure

```
FinalProject/
├── Assets/      logo, app icon, bell sound
├── Database/    schema.sql (tables) and seed.sql (sample data)
├── Data/        classes that talk to the database (UserRepo, OrderRepo, MenuRepo, ...)
├── UI/          reusable parts: theme, header bar, table cards, order cards, charts
└── *Form.cs     the screens: Login, Server, Order, Kitchen, Manager, Receipt
```

The forms don't write SQL themselves. They call the classes in `Data/`, so all the database code is in one place.

## Database

Tables: `Users`, `Categories`, `MenuItems`, `DiningTables`, `Orders`, `OrderItems`, `Settings`

Some design choices:
- **Removing doesn't delete.** Removed menu items, staff and tables are only hidden (`IsActive = 0`), so old orders still work and they can be restored.
- **Prices and tax are saved with each order.** If the manager changes a price or the tax rate later, old orders still show what the customer paid.
- **Order status flow:** NotStarted → Preparing → Ready → Completed (or Cancelled). A finished or cancelled order can't be changed again.
- **OccupiedSince** on each table remembers when the guests sat down, so the receipt can show all their orders together.

## Course concepts used

- **Event-driven programming:** button clicks, timers, resize events, custom events on our own controls
- **User interfaces:** Windows Forms Designer, plus custom-drawn controls (table cards, order cards, charts)
- **Data connections:** SQLite with parameterized queries and transactions
- **Asynchronous programming:** the dashboard and sales history load with `async` / `await` so the screen doesn't freeze, and the kitchen bell uses `Task.Delay`
- **Concurrency:** several windows share one database; status updates are protected so two people changing the same order at once can't break it

## Team

- Bibek Panta
- Billy Sangalang
- Yaa Adarkwaa

Instructor: Michael Dorsey

## Use of AI

This project was built with help from Claude (Anthropic), a generative AI tool, from November 3 to December 15, 2026.

Claude was used to:
- Plan the features and the database design (schema and sample data)
- Write a large part of the C# code (data classes, screens, dashboard, charts, receipt)
- Find and fix bugs found during testing
- Create the Servora logo and the kitchen bell sound
- Write this README and help plan the presentation

We tested the app, made design decisions, added screens in the Visual Studio Designer, and fixed issues during development.

**Reference:**
Anthropic. (2026, December 15). *Building Servora: restaurant order and kitchen system for SODV2101* [Generative AI chat]. Claude (Opus 5.5). https://claude.ai/share/e18434d3-2064-4a0b-adfb-5b71358af324