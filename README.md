# HotelBookingSystem2027

## Development authentication demo

Identity core services are registered with a placeholder user store whose operations throw until a persistent store is configured. No authentication scheme or token service is configured yet. In the Development environment only, `POST /api/Auth/Login` checks the dummy credentials `admin` / `admin123` or `user` / `user123`, and `GET /api/Auth/Get-User_Details` lists the dummy users. For example, send `{"userName":"admin","password":"admin123"}` as JSON to the login endpoint. A match does **not** create an authenticated session or issue a token. Dummy users and roles are not persisted or available outside Development. Registration returns 501 until it is implemented.
