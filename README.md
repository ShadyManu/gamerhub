# 🎮 GamerHub – Mobile App (Ionic + .NET 8)

> A cross-platform mobile application to discover Steam games, create and manage game rooms, and organize gaming sessions with friends.  
> Built with **Ionic (Angular 19)** for the frontend and **.NET 8** for the backend.

> Date of the project: March 2025.

---

# 🎨 Frontend

- **Ionic + Angular 19** – Hybrid mobile app framework;
- **Capacitor** – Native mobile deployment;
- **SignalR** - Websockets;
- **Swiper.js, ngrx signals** - Helper libraries.

# 🖥️ Backend

- **.NET 8**
- **Rate limiter** – For security reasons, we limit apis to 'n' requests per seconds;
- **Entity Framework** – SQL Server ORM;
- **Microst SQL server** - Relational database;
- **MongoDB.Driver** – NoSQL support for chat messages;
- **Azure Blob Storage SDK** – Image storage and conversion;
- **Carter** - Organize minimal APIs;
- **MediatR** – CQRS pattern (commands & queries);
- **Quartz .NET** – Scheduled background jobs;
- **Mapster** – Mapping between entities and DTOs;
- **SignalR** – Real-time chat and notifications;
- **Seq** – Structured logging;
- **xUnit, TestContainers, Moq** - Integration and Unit tests done with xUnit.

# 🔑 Authentication

- **Keycloak** – identity and access management (separate DB, custom realm auto-import)

---

## 🖼️ Screenshots

| Profile                                           |                                                     |                                                            |
| ------------------------------------------------- | --------------------------------------------------- | ---------------------------------------------------------- |
| ![Profile1](./docs/screenshots/profile/login.png) | ![Profile2](./docs/screenshots/profile/profile.png) | ![Profile3](./docs/screenshots/profile/manage_account.png) |
| Home                                              |                                                     |                                                            |
| ![Home1](./docs/screenshots/home/home.png)        | ![Home2](./docs/screenshots/home/description.png)   | ![Home3](./docs/screenshots/home/reviews.png)              |
| Hub                                               |                                                     |                                                            |
| ![Rooms1](./docs/screenshots/hub/rooms.png)       | ![Rooms2](./docs/screenshots/hub/sessions.png)      | ![Rooms3](./docs/screenshots/hub/session.png)              |

---

# App Overview

The app is divided into **three main tabs**:

# 1. 📱 Profile

- Login & registration via backend -> **Keycloak**;
- Manage your account: change **username, first name, last name, password** and app **language** (English, Spanish, Italian);
- Profile settings page with account options, help center, privacy policy, and logout.

# 2. 🏠 Home

- Search for **Steams games**.
- Game detail view with:
  - Description;
  - Online player count;
  - External official website link;
  - Steam reviews;
  - **Hub** for creating a gaming room.

# 3. 🕹️Hub

- Manage your gaming activity:
  - **Your rooms** (created by you);
  - **Joined rooms** (where you are a participant);
  - **Pending invites** (notifications to accept or decline);
- Inside a room:
  - Create or join **sessions**;
  - Session includes:
    - List of participants;
    - **Real-time chat** (SignalR + MongoDB);
    - **Gallery** of shared images;
    - **Polls** for interactive voting.

---

# 🏗️ Backend Architecture

The backend follows **Clean Architecture** with five main layers:

- **Domain** – Entities, enums, interfaces, base abstractions;
- **Application** – CQRS handlers, DTOs, validation, result pattern;
- **Infrastructure** – Data access (SQL Server, MongoDB, Blob Storage), Identity (Keycloak), Quartz jobs, WebSockets;
- **Presentation** – Minimal APIs;
- **Web** – Hosting & DI configuration.

## 🛡️ Authentication

- Handled by **Keycloak**, running in a dedicated container with its own database;
- On first startup:
  - The Keycloak DB is auto-created (backend/keycloak/scripts/00001_CreateKeycloakDatabase.sql will run);
  - A custom **realm** is imported with predefined settings (backend/keycloak/realms/gamerhub-realm-export.json which contain clients, secrets, etc.);
  - Backend loads secrets and clients ids via environment variables from Web/appsettings.Development.json.

## 🗃️ Logs

Handled by **Seq**, which is a centralized structured logs, to captures the detailed events inside the application. It has been containerized in the docker-compose.yml. When it will run for the first time, it will create a new user with these credentials:

- **admin**
- **ChangeMe123!**

and you can access it locally at this url:

- http://host.docker.internal:80/

At first login, it will ask you to update the password.

## ✨ Features

- **CQRS with MediatR** – Clear separation of commands and queries;
- **Result Pattern** – Consistent error/success handling;
- **Validation Behavior** – Custom command/query validation pipeline;
- **Repositories + Mapster** – Repository pattern + mapping between entities and DTOs;
- **Logging with Seq** – Centralized structured logging;
- **Docker & Docker Compose** – Full local orchestration (backend, Keycloak, SQL Server, Mongo, Azurite for Blob Storage).

---

## 📡APIs

APIs are built with **Carter** (modular minimal APIs).

## 📍Available Endpoints

- `AuthEndpoints` – Authentication, login, token handling;
- `ChatEndpoints` – Real-time messaging;
- `FeedbackEndpoints` - App feedback inside the profile section;
- `GameEndpoints` – Steam game search & details;
- `PollEndpoints` – Polls inside sessions;
- `RoomEndpoints` – Create, edit, join and delete rooms;
- `SessionEndpoints` – Manage gaming sessions;
- `SteamEndpoints` – Integration with Steam API.

---

## ⏰ Background Jobs

Scheduled with **Quartz.NET**:

- `PopulateGamesFromSteamApiJob` – Fetch and insert/update games from Steam API. This will run daily, and it will fetch all the existing games inside steam databases (using their public endpoints), then check from our databases games which we already uploaded (app.Games and app.EmptyGames tables), then will go one by one which is missing from our end and fetch its details, and load it inside the database. This is crucial to make the 'Home' section to work, because there we search for Steams games but from our database. When you first start the app, database will be empty, and when this job will run for thew first time, it will take days/weeks to fetch one by one all steams games (there is a delay on every fetch to avoid the 429 code "Too many requests" from steam servers). If you need that, you can contact me, I have a copy of both of these Games and EmptyGames tables on my computer. If you pre-load these datas, this background job will be pretty light, running just once per day and ensuring to bring all the new games released to the platform;
- `CleanUnusedPicturesJob` – Delete unused and outdated uploaded images from blob storage using Azure blob apis;
- `RemoveExpiredSessionsJob` – Cleanup of expired sessions from our database;
- `RemoveOutdatedSteamGamesJob` – Cleanup of old Steam games, because some old games might be deleted from steam servers, so we fetch all their existing games, then we check our Games table, and check if we got some app ids (games) which are no more included in their server: if that's the case, we remove these games from our database.

Jobs use **SQL Server persistent store** and run in UTC with cron scheduling.

---

## ⚙️ Infrastracture

- **Keycloak SQL Server** – Authentication & identity management;
- **App SQL Server** – Main relational data (users, games, rooms, sessions, polls, etc.);
- **MongoDB** – session chat storage;
- **Blob Storage (Azure / Azurite local)** – User profile pictures & session images.

---

# 🧪 Testing

The solution includes:

- **Unit tests** -
  Made with xUnit and with Moq to mock all the dependencies;
  We test all the CQRS inside Application.Features, validating the inputs (when needed), covering all the possible paths, and enforce consistent result patterns.
  All external dependencies are mocked to keep tests purely unit-level.
- **Integration tests** -
  Made with xUnit and with Testcontainers to have a real working database.
  For Integration test, we use real dependencies, and not mocked. Infact, we launch TestContainer with PostgreSQL, and for every test we do a small seeding of the database, just what's enough for testing purposes. For every test, we call the endpoint with an http client, read the answer, and ensure that everything worked fine end-to-end.

---

# ▶️ Run locally

```bash
# Start backend, Keycloak, SQL, Mongo, Azurite
docker-compose up -d
```

```bash
# Start frontend
npm start
```

## After run:

In your local environment, you need to manually create two blob containers ('users' and 'sessions', both lowercase) while using azurite docker image. You can use the app 'Microsoft Azure Storage Explorer' to do that, otherwise all the features of uploading images will fail because blob storage api will not find the containers.
After creating them, you need to right click on the container -> Set Public Access Level -> Public read access for blobs only.
At first, the 'Home' page will be empty, even if we start searching. This is because the 'Games' table in our database is empty, and it's needed a seeding. To understand more how this works, check the
**Background Jobs -> PopulateGamesFromSteamApiJob**
section, which explain how this table gets automatically populated, and eventually you can contact me for a first seeding (becuase otherwise it will take weeks to fetch all Steam games).

---

# 📖 API Documentation

A ready-to-use **Postman collection** is included:  
`GamerHub.postman_collection.json`.
You can find some example flows going inside the collection, then reading ad its description.
There are environment variables, and after we trigger some endpoints, there are some post scripts which are going to save the result inside these variabled. For example, when you login, the JWT will be stored as env variable inside Postman.

This collection covers:

- Authentication flow
- Game endpoints
- Room and session management
- Polls and feedback
- Steam integration

## 🗂️ Database Schema

Database schema available in `DatabaseSchema.drawio`.
This is an overview of the schema:
![DatabaseSchema](./docs/db_schema.png)

---

# 📐 Frontend architecture

- **Angular 19** – (standalone components, signals);
- **Ionic 8** – UI components;
- **Capacitor 7** – (Android/iOS);
- **@ngx-translate** – for i18n (EN/ES/IT);
- **@microsoft/signalr** – for realtime (chat);
- **RxJS 7**
- **ESLint 9**, **Prettier 3** – Linting/formatting.

## 🧭 Routing

The app uses a **tabs-first routing structure**, where navigation is divided into three main areas: **Profile**, **Home**, and **Hub**.  
Each tab is implemented as a lazy-loaded route to improve performance.  
Access to the **Hub** (rooms, sessions, chat) and to the **Profile** is protected by an authentication guard.

## 📦 State Management

State within the app is managed using **NGRX Signals Store**.  
Each major feature (Home, Hub, Profile) has its own dedicated store to isolate state.  
Signals are combined with `computed` values for derived data, and UI state is handled reactively.

## 📝 Forms & Validation

All forms use **Angular Reactive Forms**.  
The login/register form includes:

- Dynamic enabling/disabling of controls based on loading state;
- Live validation feedback with error/success borders.

## 💬 Realtime Features

The app integrates **SignalR** for realtime communication.

- Users join a chat group when entering a session.
- Messages are pushed in real time to all participants.

## 🔧 Services

Dedicated Angular services handle API communication for each domain (Games, Rooms, Sessions, Polls, Chat).  
Each service:

- Encapsulates REST calls to the backend;
- Returns typed responses (DTOs/interfaces);
- Implements cancellation logic to avoid stale requests.

## 🌍 Internationalization (i18n)

The app supports **English, Spanish, and Italian**.  
Translations are managed with **ngx-translate** and stored in JSON files under `assets/i18n`.  
The preferred language can be selected in the **Profile tab**.

## 🎨 UI & Theming

The UI uses the **Ionic 8 component library** with a **dark theme** as default.
Carousels and sliders are implemented using **Swiper**.  
Global theming variables are defined in `theme/variables.scss`.

## ⚡Performance

- Route-level providers to limit dependency injection scope;
- Lazy loading of components to reduce bundle size;
- Infinite scrolling and incremental data loading for game search;
- Request cancellation to avoid race conditions.

## 🚪 Guards & Interceptors

- An **authentication guard** ensures that only logged-in users can access the Hub.
- Optional HTTP interceptors attach the bearer token to requests and handle 401/403 responses.

## 🚀 Build & Deployment

- `npm start` runs the app in development mode
- `npm run build` generates a production build
- Capacitor is used for mobile deployment:
  - `npx cap sync` to sync web build with native projects
  - `npx cap open android` / `npx cap open ios` to run on devices or emulators

---

# 👨‍💻 Author

Developed by **Manuel Raso** – [LinkedIn](https://www.linkedin.com/in/manuel-raso/)
Software Engineer – .NET, Angular (Web/Ionic mobile), React (Web/Native), SQL, Cloud Architectures.
