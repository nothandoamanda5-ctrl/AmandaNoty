# AmandaNoty

This repository contains a starter ASP.NET Core 8 web API for police case registration, docket/document management, and per-officer assessment tracking.

Getting started (development):

1. Install .NET 8 SDK: https://dotnet.microsoft.com/en-us/download
2. Update the connection string in appsettings.json if needed (default uses localdb).
3. From the project root run:
   dotnet tool install --global dotnet-ef --version 8.0.0
   dotnet ef migrations add Initial
   dotnet ef database update
4. Run the app:
   dotnet run

The API includes endpoints for uploading documents and adding assessments. Swagger is available in Development.

Security: Identity is configured but no seed users are created. Create users via the Identity APIs or add seeding.

Notes:
- Uploaded files are stored under the `uploads` folder inside the app content root; do not use this for production.
- Customize RequiredDocumentType and validation logic to reflect your business rules.
