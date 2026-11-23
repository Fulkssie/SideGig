=================================================================
                     SIDEGIG: CAMPUS GIG BOARD
=================================================================

SideGig is a web application for campus communities to post 
gigs and find local help.

-----------------------------------------------------------------
QUICK START (How to run the project)


This project uses SQLite, meaning you do NOT need to install 
any database servers (like MySQL or PostgreSQL). Everything is 
contained within the project folder.

PREREQUISITES:
* .NET 10 SDK installed on your computer.
* ^ 10 NOT 11, 11 dev branches are weird for this project.

STEPS TO RUN:
1. Open a terminal in the project folder.
2. Run the following commands in order:

   dotnet ef database update

   dotnet run

3. Once the terminal shows the app is running, open your 
   browser and go to the URL provided (usually: https://localhost:5111)

-----------------------------------------------------------------
🔑 TESTING THE MODERATOR ROLE

By default, all registered users are "Students." To test 
Moderator features (like managing Universities or Reports):

1. Register a new account via the website.
2. In your terminal, run this command (replace with your email):
   
   dotnet user-secrets set "Moderation:Email" "your-email@example.com"

3. Restart the app (Ctrl+C in terminal, then 'dotnet run' again).
4. Log in with that email. You now have Moderator access!

-----------------------------------------------------------------
🧪 RECOMMENDED TEST SCENARIOS


1. THE STUDENT FLOW:
   - Register a user.
   - Browse gigs and place a bid.
   - Check the "Activity" page to see your bids.

2. THE MODERATOR FLOW:
   - Log in as Moderator.
   - Go to the Universities page to create a new campus.
   - Test the "Safe Delete": Try to delete a university that 
     has students assigned to it. It should block you!

3. THE DATA INTEGRITY TEST:
   - Create a University with domain "school.edu".
   - Register a user with "school.edu".
   - Try to delete the university. The app should prevent 
     this to protect the student's account data.

-----------------------------------------------------------------
📂 PROJECT STRUCTURE
-----------------------------------------------------------------
* Sidegig.db             -> The local SQLite database file.
* Controllers/           -> Handles user requests and logic.
* Data/                 -> Database context and relationships.
* Models/               -> The data structures (User, Gig, etc.).
* Views/                -> The HTML/Razor templates.
* wwwroot/              -> CSS, JavaScript, and Images.

=================================================================
