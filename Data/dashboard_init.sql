-- Create table for chart data
CREATE TABLE IF NOT EXISTS ChartData (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Category TEXT NOT NULL,
    Label TEXT NOT NULL,
    Value REAL NOT NULL
);

-- Create table for tickets
CREATE TABLE IF NOT EXISTS Tickets (
    Id INTEGER PRIMARY KEY,
    Title TEXT NOT NULL,
    Status TEXT NOT NULL,
    StatusClass TEXT NOT NULL,
    AssignedTo TEXT NOT NULL
);

-- Seed Chart Data
DELETE FROM ChartData;
INSERT INTO ChartData (Category, Label, Value) VALUES ('Sales', 'Completed', 15.0);
INSERT INTO ChartData (Category, Label, Value) VALUES ('Sales', 'In Progress', 22.0);
INSERT INTO ChartData (Category, Label, Value) VALUES ('Sales', 'Pending', 8.0);
INSERT INTO ChartData (Category, Label, Value) VALUES ('Finance', 'Revenue', 105.0);
INSERT INTO ChartData (Category, Label, Value) VALUES ('Finance', 'Expences', 85.0);

-- Seed Tickets
DELETE FROM Tickets;
INSERT INTO Tickets (Id, Title, Status, StatusClass, AssignedTo) VALUES (1, 'Real DB: Fix Header', 'Active', 'bg-primary', 'Alice');
INSERT INTO Tickets (Id, Title, Status, StatusClass, AssignedTo) VALUES (2, 'Real DB: Add Sidebar', 'Pending', 'bg-warning', 'Bob');
INSERT INTO Tickets (Id, Title, Status, StatusClass, AssignedTo) VALUES (3, 'Real DB: Deploy Prod', 'Completed', 'bg-success', 'Admin');
