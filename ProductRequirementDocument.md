# Learning Management System
	- Mini learning Management System for Teachers and Students
	- .NET 10, Winforms, CRUD, MVC with no controllers (No DB or Server Requests)
	- Custom Data Types: User, Teacher, Student, Months, Address

## Solution Structure
```b
- Dependencies
- Models
	-> User
	-> Teacher
	-> Student
- Components
	-> Months
	-> Address
	-> MockData
-Views
	-> MainView
	-> AddView
	-> EditDelView
	-> LogInView
- README.md
- Program.cs
```

## Workflow
```b
- User start at MainView with all buttons and data not visible
- Only option available is "Log In"
- Log In implementation will decide if user is a Student or Teacher
- From there, data and options become visible accordingly
```

### Planned Development: 4 Hours w/ mock data

