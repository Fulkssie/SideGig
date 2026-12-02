====== SIDEGIG: CAMPUS GIG BOARD =================================
SETUP INSTRUCTIONS FOR NEW PCS

This project uses SQLite. All data is stored
locally in a single file within the project folder.

PREREQUISITES:

.NET 10 SDK installed.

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
and the Moderator role may take a few seconds. 

=================================================================

user test for live demo! 

make first user account, 
basicaccount
Password123

useraccount
Password123

moderator account
betsill@etsu.edu
Password123


=================================================================

MODERATOR CONFIGURATION

All registered users are assigned the Student role be default. 
To assign the Moderator role to a specific user for testing:

Register an account through the web interface.
Setting the moderator email using user-secrets: 

dotnet user-secrets set "Moderation:Email" "your-email@school.edu"

Restart the application ctrl+c, dotnet run, needs to be fresh.

Log in with the account associated with that email.


=================================================================