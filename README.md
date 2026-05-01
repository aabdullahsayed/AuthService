```
TodoList.Api/
│
├── Controllers/
│   ├── AuthController.cs       # Optional: For an explicit login endpoint if needed
│   └── TodoController.cs       # Secure endpoints to manage tasks
│
├── Middleware/
│   └── BasicAuthMiddleware.cs  # Your custom authentication logic
│
├── Models/
│   ├── User.cs                 # User entity
│   └── TodoItem.cs             # Todo entity
│
├── Repositories/
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   └── ITodoRepository.cs
│   ├── UserRepository.cs       # ADO.NET logic for users
│   └── TodoRepository.cs       # ADO.NET logic for todos
│
├── appsettings.json            # Store your SQL connection string here
└── Program.cs                  # Dependency injection and middleware pipeline

```