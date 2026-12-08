# startnow-pebblo
A task management platform that empowers student procrastinators in Singapore to start their tasks.

## Project set-up

1. Clone the repo and open `startnow-pebblo.sln` in Visual Studio.
2. Set the admin password in user secrets. Use a development-only password that meets the Identity password rules:
   `dotnet user-secrets set "SeedAdmin:Password" "<your dev password>" --project "<path to startnow-pebblo.csproj>"`
3. In the Package Manager Console, run `update-database` to create the Pebblo database.
4. Run the app.

## Default admin account
- Email: `admin@localhost.com`
- Password: the one you set in step 2
