# StudyBookingTool
## About the Project
StudyBookingTool is a web-based study room booking system developed by a team of five students, including myself, as part of the ITPE3200 Web Applications course at OsloMet. 

The purpose of the project is to make it easier for students to find and reserve available study rooms. Students can search for rooms based on different criteria, check room availability, make reservations and manage their existing bookings. Administrators have additional permissions to manage study rooms, reservations and room attributes. 

The project was developed using two different approaches: ASP.NET Core MVC and a RESTful Web API combined with a React Single Page Application (SPA).
## Project Structure
The project consists of two separate applications:
### SubApp1 - ASP.NET Core MVC
The first application was developed using ASP.NET CORE MVC. It follows the traditional Model-View-Controller architecture, where the server handles application logic and renders the views. 

Key features: 
- Search and filter available study rooms.
- Create, update and cancel reservations.
- Manage study rooms and their attributes.
- User authentication and authorization.
- Separate permissions for students and administrators.
### SubApp2 - Web API + React SPA
The second application provides similar functionality but uses a different architecture. The backend was developed using ASP.NET Core Web API, while the frontend was built with React. 

Key features: 
- RESTful API for handling application data.
- React-based user interface. 
## How to Run
### SubApp1
Open a terminal and run:
```
cd SubApp1
dotnet build
dotnet run
```   
### SubApp 2
**Step 1 - Start the API**

Open a terminal and run: 
```
cd SubApp2/api
dotnet watch
```
**Step 2 - Install frontend dependencies (first time only)**

Open a second terminal and run: 
```
cd SubApp2/vite/SubApp2
npm install
```
**Step 3 - Start the React frontend**

In the same terminal, run: 
```
npm run dev
```
The React application should now be available at the local URL displayed in the terminal. 

***Note:*** If PowerShell blocks npm due to execution policies, use npm.cmd instead: 
```
npm.cmd install
npm.cmd run dev
```
## Login Credentials 
The following test accounts are available:

**Administrator**
- Email: admin@studybookingtool.no
- Password: Admin123!Test

**Student**
- Email: student@studybookingtool.no
- Password: Student123!Test

## Account Registration 
Users can create their own accounts through the registration page. 
- ***Students:*** Anyone can register as a student.
- ***Administrator:*** To register as an administrator, users must provide a valid Admin Code during registration. The Admin Code can be found in the appsettings.json file. It is required to prevent unauthorized users from creating administrator accounts. 


