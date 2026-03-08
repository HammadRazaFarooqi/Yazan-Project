# Intellectus_LMS_Backend

### In order to start the application locally these steps has to be taken.
- create a appsettings.json file in the root directory of the project.
- copy the content of appsettings.json.example and paste it in the newly created file.
- this application is setup to use sql server database, but can easily be changed to use any other database.
- run the migrations.
```js
dotnet tool install --global dotnet-ef
dotnet-ef database update "IdentityAdded" -p Data/ -s Presentation.WebAPI/
```
- uncomment the role creation code in the presentation.webapi/program.cs file.
- optional: create an admin account upon application startup by uncommenting the code in the presentation.webapi/program.cs file.
- run the application.

### appsettings.json example:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "SERVER ADDRESS HERE"
  },
  "JwtSettings": {
    "SecretKey": "SECRET KEY HERE",
    "Issuer": "Intellectus_LMS_Backend",
    "Audience": "Intellectus_LMS_Frontend",
    "ExpirationMinutes": "5"
  }
}
```