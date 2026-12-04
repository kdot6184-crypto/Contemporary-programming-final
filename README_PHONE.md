# Student Favorites API — phone-friendly completion guide

This project contains the ASP.NET Core Web API source for the assignment. It uses .NET 10, Entity Framework Core Code First with SQLite, two controllers/tables, CRUD endpoints, and NSwag's OpenAPI/Swagger UI.

## Can you do the recording / submission step on your phone?
Yes, the *recording and embedding* part can be done on an iPhone. You will need the API running somewhere accessible first. If you don't have a working computer, use a cloud development environment such as GitHub Codespaces from Safari (availability/usage limits may depend on your GitHub account). Upload this ZIP to a new GitHub repository, then open the repository in Codespaces and run it there. A phone browser can use the Codespaces forwarded port and Swagger page to demonstrate CRUD. If Codespaces is unavailable on your account, ask your instructor whether a hosted coding environment is acceptable.

## Steps
1. Download and unzip this project.
2. Create a **public** GitHub repository and upload the project files (do not upload secrets or personal data).
3. Open the repository in GitHub Codespaces. In its terminal run:
   `dotnet restore`
   `dotnet run --urls http://0.0.0.0:5000`
4. Forward port 5000 as **Public** if your course requires the instructor to access the live app. Open the forwarded URL plus `/swagger` (NSwag UI).
5. In Swagger, demonstrate both controllers:
   - `GET` all; `POST` a record; `GET` by id; `PUT` edit it; `DELETE` it.
   - Repeat for the second controller.
   Example StudentProfiles POST JSON:
   ```json
   {
     "fullName": "Sample Student",
     "collegeProgram": "Information Technology",
     "yearInProgram": "Sophomore",
     "favoriteMajorCourse": "Database Systems",
     "favoriteElectiveCourse": "Web Design"
   }
   ```
   Example FavoriteChoices POST JSON:
   ```json
   {
     "favoriteHobby": "Reading",
     "favoriteBreakfast": "Pancakes",
     "favoriteTeam": "Chicago Bulls",
     "favoriteMusicGenre": "Hip-Hop",
     "favoriteMovie": "A sample movie"
   }
   ```
6. iPhone screen recording: open Control Center, tap the Screen Recording circle, wait for the 3-second countdown, perform the demo, then stop recording. Keep it within 5 minutes. Avoid showing private information.
7. Upload the video to your school's Kaltura Media area (or use the course's permitted screen-recording option). In the assignment editor, tap the media/embed icon shown in the instructions, choose Kaltura/My Media, select the video, and insert it. If the mobile editor hides the button, use Safari **Request Desktop Website** or ask the instructor for an alternate submission method.
8. Paste the public GitHub repository URL into the assignment and submit.

## Endpoint list
- `GET /api/StudentProfiles` — list all; `GET /api/StudentProfiles?id=1` — retrieve one.
- `POST /api/StudentProfiles` — create; `PUT /api/StudentProfiles/1` — update; `DELETE /api/StudentProfiles/1` — delete.
- Same CRUD pattern for `/api/FavoriteChoices`.

The GET `id` query parameter is nullable: omitted, null, or zero returns all rows; a positive ID returns that row (404 if absent).
