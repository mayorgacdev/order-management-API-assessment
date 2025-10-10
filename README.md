# Assessment 2: RESt API Code Refactoring using SQLite database connection and Dapper ORM

### 📋 Overview
You are presented with a poorly written Order Management API that has important code quality issues. Your task is to refactor the code following best practices and completed the Unit Test for the CreateOrder endpoint of the OrdersController

### 🎯 Objectives (30 minutes)
Your task is to:

1. **Refactor ProductsController and Startup class if needed using good coding practices**
   - Identify code smells and issues
   - Refactor appropriately
   - Feel free to create classes, interfaces, methods, or anything you need to make it possible.

2. **Write a Unit Test for the CreateOrder method of OrdersController**
   - Mock data access (the test should not call the database when executed)
   - Mock email notification service (the test should not call the notification service)
   - Setup needed methods in mocks
   - Call the method to test
   - Add assertions

### 📚 What's Already Provided
- ✅ A working but poorly written API project
- ✅ SQLite database connection string (using orders.db, db will be created when running the project)
- ✅ Order model
- ✅ Database initialization script
- ✅ Basic working controller with GetAll, GetById and Create endpoints
- ✅ SQL queries executed using Dapper ORM 
- ✅ An Email notification service that pretends to send a order confirmation email.

📝 Notes
   - If you are not familiarized with using Dapper ORM feel free to read its documentation or use EF Core or ADO.NET
   - Take into consideration that this might have an impact on the 30 minutes timeframe you are given.
   - It's okay if you don't finish everything
   - To test the API endpoints locally, build and run the OrderManagementApi project and add /swagger to the open URL
     For example: if your local server runs on https://localhost:50750 you should use https://localhost:50750/swagger
   
Good luck! 🎯
