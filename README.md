====== SIDEGIG: CAMPUS GIG BOARD =============================================================================
SETUP INSTRUCTIONS FOR NEW MACHINES

This project uses SQLite. You do not need to install any external
database servers (like MySQL or PostgreSQL). All data is stored
locally in a single file within the project folder.

PREREQUISITES:

.NET 10 SDK installed on your computer.
STEPS TO RUN:

Open a terminal in the project folder.

Install the SQLite provider:
Run the following command to ensure the SQLite driver is available:
dotnet add package Microsoft.EntityFrameworkCore.Sqlite

Build and run the application:
Run the following command:
dotnet run

Access the application:
Open your web browser and navigate to the URL provided in the
terminal (https://localhost:5111)

Note: On the first run, the application will automatically create
the database file (SideGig.db) and set up all necessary tables
and the Moderator role.

MODERATOR CONFIGURATION

By default, all registered users are assigned the "Student" role.
To assign the "Moderator" role to a specific user for testing:

Register an account through the web interface.
In your terminal, set the moderator email using user-secrets: dotnet user-secrets set "Moderation:Email" "your-email@school.edu"
Restart the application (Ctrl+C, then 'dotnet run').
Log in with the account associated with that email.

=================================================================