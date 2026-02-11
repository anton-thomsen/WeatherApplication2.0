# Weather Console App

A console application built to practice **API integration, Database management (EF Core), and Asynchronous programming**.

## 📄 Description

This project was created as a school assignment to learn the fundamentals of **C# and .NET 10**. The goal was to build a program that **fetches real-time weather data from the OpenWeatherMap API, saves it to a remote MariaDB database, and allows users to compare temperatures across different cities.**

It demonstrates how to handle JSON data, manage database connections securely, and perform CRUD operations (Create, Read, Delete) within a console environment.

## 🛠 Features

* **Real-Time Data:** Integrates with the OpenWeatherMap API to get current temperatures.
* **Database Integration:** Uses **Entity Framework Core** to save and retrieve city data from a remote MariaDB server.
* **Smart Sorting:** Allows users to sort their saved cities by "Hottest" or "Coldest" using **LINQ**.
* **Robust Input Handling:** Safe removal of cities using unique IDs to prevent errors with similar city names.
* **JSON Handling:** Deserializes complex JSON responses into usable C# objects.

## 💻 Tech Stack

* C#
* .NET 10.0
* Console App
* **Entity Framework Core** (Pomelo.EntityFrameworkCore.MySql)
* **MariaDB** (SQL Database)
* **OpenWeatherMap API**

### 📖 Additional Resources

* **Microsoft Documentation** (learn.microsoft.com)
* **Stack OverFlow**
* **Suvnet** for help with connecting to Database(https://klassrum.suvnet.se/)

## 🎯 What I Learned

By building this project, I practiced:

* Fetching data from the web using `HttpClient` and `async/await`.
* Setting up a **DbContext** and connecting to a remote SQL server.
* Using **LINQ** to query and sort data (`OrderByDescending`).
* The importance of keeping API keys and passwords secure (using a `Secrets.cs` file).
* Translating JSON data to C# classes (Deserialization).

## 🚀 How to Run

1. Clone the repo:

    ```bash
    git clone https://github.com/anton-thomsen/WeatherApplication2.0.git    
   ```
   

2. **Configure Secrets:**
    * Create a file named `Secrets.cs` in the project folder.
    * Add your API Key and Database Connection string (see `Secrets.Example.cs` for the format).

3. Run with dotnet:

    ```bash
    dotnet run
    ```

---
*Created by Anton Thomsen*
