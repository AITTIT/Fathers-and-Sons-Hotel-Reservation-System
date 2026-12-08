# Hotel Reservation System: User Manual and Final Project Report

**Group: Fathers and Sons**

**Group members:**
- Tuomas Yli-Korpela e2402259
- Arttu Tikkamäki e2402594
- Teemu Perkiö e2402257
- Tony Thesslund e2101348

## Submission information

- **Project repository: https://github.com/AITTIT/Fathers-and-Sons-Hotel-Reservation-System**
- **Docker Hub image: aittit/hotel-reservation-api**

## 1. Project specification

### Idea and purpose

The Fathers and Sons Hotel Reservation System is a VAMK DevOps course project.
Its intended purpose is to let customers find and reserve hotel rooms, while
hotel staff manage reservations and administrators maintain the system's data
and users. The application separates the user interface, the API, and the
database.

The current solution is an early prototype rather than a complete reservation
system. It supports accounts, room browsing, and parts of administration, but
it cannot create or manage reservations or process payments.

### Intended users

- **Guest:** browses rooms and can register or sign in.
- **Customer:** has a registered account and can browse rooms. Creating and
  managing reservations is intended but not yet available.
- **Staff / receptionist:** is intended to manage customer reservations. The
  current API also permits staff to manage rooms and list customer accounts, but
  the corresponding staff screens are placeholders.
- **Administrator:** manages users and hotel and room information. Some
  operations are currently available only through the API.

### Requirements and implementation status

| Requirement | Current status |
| --- | --- |
| Register and sign in | Implemented in the MAUI client and API. Registration creates a Customer account. |
| Restrict actions by role | Implemented by the API for Customer, Staff, and Admin roles; the client displays role-specific navigation. |
| Browse and search rooms | Implemented for guests and customers by city and guest capacity. Search dates do not filter availability. |
| Add, view, update, and delete rooms | Implemented in the API for Staff and Admin. The Admin client can list, add, and remove rooms, but cannot edit them. The Staff rooms screen is a placeholder. |
| Manage hotels | The API supports listing hotels and Admin creation, editing, and deletion. The Admin client can list and add hotels, but cannot edit or delete them. |
| Manage users | Admins can search and filter users, create staff accounts, change other users' roles, reset their passwords, and remove them in the client. The API also supports additional profile and account operations. |
| Make and manage reservations | Not implemented: there are no reservation screens with working actions, API endpoints, or database tables. |
| Receptionist reservation management | Not implemented. The staff dashboard displays static example data and its reservation screen is a placeholder. |
| Persist application data | User, hotel, room, and authentication-token data are stored in the database. Reservations and payments are not stored. |
| Payments and booking notifications | Not implemented. |

### Other requirements and limitations

The API validates input, hashes passwords, uses token-based authentication, and
checks roles for protected operations. The current Docker Compose configuration
is for local development and uses development credentials and HTTP. Production
deployment, HTTPS, backup and recovery procedures, and operational monitoring
remain work to be completed; the project does not claim production readiness,
verified uptime, or compliance certification.

## 2. Using the current application

The steps below describe the MAUI client with the API running. For setup and
platform-specific instructions, see the [frontend README](../frontend/README.md)
and [backend README](../backend/README.md).

### Register and sign in

1. Select **Sign in or register** in the navigation menu.
2. To register, select **Create an account**, enter your name, email address,
   password, and optional phone number, and submit the form. New registrations
   are Customer accounts.
3. To sign in to an existing account, enter its email address and password and
   select **Sign in**.
4. Select **Sign out** in the menu when finished. The client keeps its session
   tokens in memory, so closing the application also signs the user out.

### Find rooms

1. As a guest or Customer, open **Find rooms**.
2. Enter a city, select check-in and check-out dates and the number of guests,
   then select **Search rooms**.
3. Review the matching room cards, including their capacity and price. Select
   **Change search** to adjust the criteria.

Only active rooms in the selected city with sufficient capacity are returned.
Dates are displayed and used to calculate the displayed stay total, but they
are **not** used to check availability. A result is not a confirmed available
room or a reservation, and no booking can be made from it.

### Administrator actions

After signing in as an Admin:

- Open **Users** to search by name or email, filter by role, create a staff
  account, change another user's role, reset a password, or remove a user.
  An administrator cannot change their own role or remove their own account.
- Open **Hotels and rooms** to view hotels and their rooms, add a hotel, add a
  room to a hotel, or remove a room.

Editing rooms and editing or deleting hotels are supported by the API but not
by these client screens. The API's interactive documentation is described in
the [backend README](../backend/README.md).

### Staff / receptionist actions

After signing in as Staff, the dashboard displays example data. The
**Reservations**, **Rooms**, and **Customers** pages are not implemented.
Staff room management and customer listing are available through the API, not
through these MAUI screens. Reservation management is not available in either.

## 3. Technology and architecture

- **Client:** .NET 9 MAUI, C#, XAML, and CommunityToolkit.Mvvm using the MVVM
  pattern.
- **Backend:** ASP.NET Core Web API on .NET 9. The client communicates with the
  API over HTTP; business logic and database access belong to the backend.
- **Database:** Entity Framework Core with PostgreSQL as the default. The API
  also supports MySQL and MariaDB.
- **Authentication:** JWT access tokens and refresh tokens with role-based
  authorization.
- **Local deployment:** Docker Compose runs the API and PostgreSQL; an optional
  MariaDB profile is also provided. The browser test client exists in the
  repository but is not served by Compose.
- **Testing:** the repository includes client tests and backend integration
  tests; the backend integration tests use an isolated PostgreSQL container.

## 4. Final project plan

This plan summarizes the delivered state, not a claim that all original
objectives have been completed.

| Area | Delivered |
| --- | --- |
| Architecture and persistence | Separate MAUI client, API, and database; database migrations and local Docker setup. |
| Accounts and roles | Registration, sign-in, role checks, and administration of users. |
| Hotels and rooms | API management and client browsing; Admin client can add hotels and add/remove rooms. |
| Reservations | Search form and room results provide an initial browsing flow. |
| Payments and notifications | Identified as future product capabilities. |
| Quality and operations | Client and API tests and development API documentation. |

The next essential milestone is a complete reservation flow, including
availability checks and safe handling of simultaneous bookings. Only after that
can room search reliably indicate availability and customers and receptionists
manage real reservations.

## 5. Related documentation

- [Project README](../README.md): overview and quick start.
- [Frontend README](../frontend/README.md): MAUI client setup and platform
  instructions.
- [Backend README](../backend/README.md): API, database, configuration, and
  testing details.
- [Software specification](SoftwareSpec.md): original requirements and
  intended future functionality. This manual distinguishes those goals from
  the current implementation.
