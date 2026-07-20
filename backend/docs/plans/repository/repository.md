# Process

### 1. Create a Class Library
* Create a Class Library project named **Repository**.

### 2. Create the Data Models
* Create the models for entities and their attributes inside the Repository project.

### 3. Set up the Database Context
* Create a `Data` folder inside the **Repository** project.
* Create the `DbContext` class inside this folder to handle database communication.
* Register the `DbContext` as a service in the API's `Program.cs` file.

### 4. Database Connection & Encryption Configuration
* Add `.env` to the `.gitignore` file to ensure the connection string is not tracked by Git.
* Install the `DotNetEnv` package into the API project via the Package Manager Console or Terminal:
  ```bash
  dotnet add Home_Banking package DotNetEnv

### 5. Create and Apply Database Migrations
Run the following commands in the Package Manager Console to generate the initial schema and create the database:
Add-Migration InitialCreate -Project Repository -StartupProject Home_Banking
Update-Database -StartupProject Home_Banking

## Repository have no project dependencies, because Repository Can't view the other projects