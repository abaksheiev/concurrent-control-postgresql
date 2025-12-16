# PostgreSQL Optimistic Concurrency with `xmin` (EF Core)

This project demonstrates how to use **PostgreSQL system column `xmin`** as an
**optimistic concurrency token** in **Entity Framework Core** to safely update
product stock **without pessimistic locks**.

The example simulates a typical **e-commerce stock decrement** scenario and
shows how EF Core detects concurrent updates automatically.

---

## 🧠 What This Project Demonstrates

- PostgreSQL MVCC (`xmin`) as a row version
- Optimistic concurrency control in EF Core
- Lock-free stock updates
- Automatic conflict detection via `DbUpdateConcurrencyException`
- Logging of all generated SQL statements

---

## 🏗️ Project Structure

```
CCP/
├── Program.cs # Application entry point
├── Models/
│ └── Product.cs # Domain entity (no DB-specific fields)
├── DBContext/
│ └── AppDbContext.cs # EF Core configuration & xmin mapping
└── README.md
```

---

## 📦 Database Schema

PostgreSQL table (created automatically):

```sql
CREATE TABLE products (
    id    BIGSERIAL PRIMARY KEY,
    name  TEXT NOT NULL,
    stock INT NOT NULL DEFAULT 3
);
