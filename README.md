# DiscussionBoard
DiscussionBoard is a web application using ASP.NET Core that gives users a place to have online discussions, utilizing Docker for containerizing and NGINX as a reverse proxy.

# Features
User Profile Creation - Users make their accounts and can edit their profile with features such as usernames and avatars.
Discussions - Threads and posts can be created by users to talk with one another. Other users can reply to these threads and posts.
Administrative Account Configurations - Administrator credentials can be configured using environment variables.
Persistent Storage - Data is preserved using Docker volumes and logs.

# Dependencies
C#/ASP.NET Core - Application framework
.NET - Runtime/development platform
Docker - containerization
Docker Compose - container creation
NGINX - reverse proxy
Alpine Linux - volume initialization
HtmlSanitizer (Ganss.Xss) - HTML input sanitization
Other NuGet dependencies are listed in the project's .csproj file.

# Prerequisites
Running this application requires the installation of:
-Docker Desktop
-Docker Compose (included with modern installations of Docker Desktop)
-Git

# Configuration
Environment variables are used to create the administrative account.
Create a .env file in the root directory (the same one as docker-compose.yml).
Lay it out like so:

AdminAccount__Email=admin@example.com
AdminAccount__Password=ReplaceWithAStrongPassword

The variables are passed through to the application. The .env file should never be committed. Make sure it's included in .gitignore.

# Running within Docker

1. Clone the repository
To clone the repository, run the following command:
git clone https://github.com/lfranci2/DiscussionBoard.git

2. Configure environment variables
Create the .env file as stated in Configuration.

3. Build and start the container
To build and start the container, run the following command:
docker compose up -d --build

4. Access the application
Open your browser and enter the following link:
http://localhost
This will load the application into your web browser.

5. Stop the application
To stop the application, enter the following command:
docker compose down

# Database Configuration and Migrations
The application uses EF Core as its database provider and migration system.

To view all migrations, run this command:
dotnet ef migrations list

To apply pending migrations, run this command:
dotnet ef database update

To create a new migration, run this command:
dotnet ef migrations add MigrationName

# Deployment
This application is run using Docker Compose. The deployment is done in the following steps:

1. Building the ASP.NET application image
2. Initializing the volume permissions
3. Starting the application container
4. Starting NGINX to run as the reverse proxy
5. Routing incoming HTTP traffic towards the application