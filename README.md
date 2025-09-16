# ValueBlue Backend Engineer Case Assignment

## Overview
This project is the implementation of the technical case for the Backend Engineer position at **ValueBlue**.  
It provides a .NET API that integrates with **The Open Movie Database (OMDb API)** and persists request metadata in **MongoDB**.  
The API consists of:
- **Public search endpoint** – fetches movie data from OMDb.
- **Admin endpoints** – secured with an API Key and used to query stored requests.

The solution is designed with **performance, flexibility, and extensibility** in mind.


## Time Tracking
- Original Estimate: **16 hours**

  Reasoning: The assignment has several requirements including search, persistence and authentication. I also included time for writing tests in the estimate.
- Actual time tracked: **14 hours** (spanning across 2 days with breaks in between), I used https://pomofocus.io/ for timetraking (took 28 focus times).
    
    It took additional **1.5 hours** for writing the readme, and implementing the bonus point for caching.


## Architecture
I chose to implement the project using **Onion Architecture** with a **Domain-Driven Design (DDD)** focus.  
This allows:
- Clear separation of concerns between **domain logic** and **infrastructure/persistence**.
- Easy extension when adding new data providers, authentication methods, or other integrations.
- Testable core logic without depending on external systems.


## Assumptions & Decisions
- **Movie title** and **year** are always required (other fields are nullable).
- **Processing time** stored as integer in milliseconds.
- **MongoDB** runs via Docker, with **mongo-express** for data visualization.
- **Timestamps** are stored in UTC and always include **timezone offsets**.


## Running the Project Locally
1. Start the required services (MongoDB + mongo-express): `docker-compose up -d`
2. Run the API locally from IDE or CLI.
4. You can use swagger (or any client) to try the endpoints, the API key for authenticating the admin endpoints can be found in [appsettings](./src/Movies.Api/appsettings.json)
3. Visualize stored data in **Mongo Express**: [http://localhost:8081/](http://localhost:8081/)


## Bonus Points Implemented
- Added **Unit Tests** and **Integration Tests**
- Aded **caching** for Movies API for better performance


## Potential Improvements
- Query multiple movie providers **in parallel** instead of sequentially.
- Add **retry/resilience policy** when calling external APIs.
- Improve **logging coverage**.
- Extract a **shared test project** for reusable helpers/libraries.
- Add **health check**.
- Capture **Mongo-specific exceptions** and translate them into domain-specific errors.
- Recheck **GDPR compliance** for storing IP addresses.
- Write to MongoDB via **event-driven approach** instead of direct calls.
- Add **timezone support** to daily usage reporting.
- Create **custom AutoMoq attribute** to generate valid processing times.
- Increase **processing time accuracy**.
- Improve overall **test coverage** (current focus was on most critical flows).
