## Agri-Energy Connect by Nikhile Reddy(ST10338305)
Github link: https://github.com/VCWVL/prog7311-part-2-ST10338305.git

Agri-Energy Connect is a progressive initiative aimed at bridging the gap between agriculture and sustainable green energy solutions in South Africa. Developed by Nikhile Reddy, this platform utilizes an MVC architecture to promote eco-conscious farming practices and provides a digital space for both farmers and green energy providers.
-----------------------------------------------------------------------------------------
## Table of Contents

1. Introduction
2. Functionality Requirements
3. Setup Instructions
4. Installation and Setup
5. Building and Running the Prototype
6. System Functionalities and User Roles
7. Roadmap
8. Images
9. Demo Video
10. Technology Stack
11. Coding Activity
12. Get Started
13. FAQ
14. Contributing and licensing
15. Reference List
-----------------------------------------------------------------------------------------
### 🟢 Introduction

Agri-Energy Connect responds to the increasing demand for sustainable farming by connecting the agricultural sector with renewable energy providers. The system offers a Green Energy Marketplace and a platform for farmers to list and sell their products online.

Green Energy Marketplace
- Offers green energy solutions customized for agriculture such as solar irrigation, wind power, and biogas systems.

Farmer Product Selling Platform
- Enables farmers to showcase and sell their produce directly to consumers or businesses.
-----------------------------------------------------------------------------------------
### AgriEnergy Web Application

AgriEnergy is a web-based system built using ASP.NET Core that supports farmers and employees in managing agricultural products and profiles. It offers user-role-based functionality and a simple product tracking system.

---

## 🟠 Functionality Requirements

1. **Database Development and Integration**
- A structured relational database is implemented using **Entity Framework Core**.
- The system manages entities such as **Farmers** and **Products**, with proper foreign key relationships.
- Sample seed data is included for demonstration purposes.

2. **User Role Definition and Authentication System**
- The system supports **two user types**:
  - 🧑‍🌾 **Farmer**: Can add and view **only their own** product entries.
  - 👨‍💼 **Employee**: Can **add farmers**, and **view/filter all products** submitted by farmers.
- Secure login system using session management with **role-based access** control logic in controllers.

3. **Functional Features for Users**
- **Farmers**:
  - Add new product details including:
    - Product Name
    - Category
    - Production Date
  - View a list of their submitted products.
- **Employees**:
  - Add new farmer profiles.
  - View and filter products by date, category, or farmer.

---------------------------------------------------------------------------------

🟢 Setup Instructions

### 1. **Required Tools**
Make sure the following tools are installed:

- ✅ [Visual Studio Code](https://code.visualstudio.com/)
- ✅ [.NET 6 SDK or later](https://dotnet.microsoft.com/download)
- ✅ [SQL Server](https://www.microsoft.com/en-us/sql-server)
- ✅ [Entity Framework Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

### 2. **Getting Started**

#### 📦 Clone the Repository
Clone the GitHub repository:


---bash git clone https://github.com/VCWVL/prog7311-part-2-ST10338305.git
cd prog7311-part-2-ST10338305
code .
---bash
-----------------------------------------------------------------------------------------
## System Functionalities and User Roles
# Farmers:
-->Log in with their credentials.

-->Submit new product entries by filling out a form.

-->View a list of their submitted products on a dedicated dashboard.

# Employees:
-->Log in with elevated privileges.

-->Add new farmers through a registration or email invite page.

-->Access a dashboard showing all farmers' product submissions.

-->Use filters to narrow results by:

-->Date range (production dates)

-->Product category/type

-->Farmer ID or name

-----------------------------------------------------------------------------------------

## 🟢 Roadmap

Completed:
- Database integration.
- Authentication and roles.
- Product CRUD operations.
- Green Energy Marketplace.
- Search and filter features.

In Progress:
- Payment gateway integration.

Planned:
- UI enhancements.
- Weather API integration.
- Analytics dashboard.

-----------------------------------------------------------------------------------------

## Contributing and licensing

This project was done by Nikhile Reddy of Varsity College Westville(ST10338305)

MIT License

Copyright (c) 2025 Nikhile R

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell    
copies of the Software, and to permit persons to whom the Software is        
furnished to do so, subject to the following conditions:                     

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.                          

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR    
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,     
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE  
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER       
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING      
FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS 
IN THE SOFTWARE.

-----------------------------------------------------------------------------------------

## Demo Video

Included in the submission here's a link aswell: https://drive.google.com/file/d/1kT08Mw0hwRR3HiLCbxxEoOEd4o_6xSFq/view?usp=drive_link
-----------------------------------------------------------------------------------------
## ❓ FAQ (Frequently Asked Questions)
Q1: What is Agri-Energy Connect?
A: Agri-Energy Connect is a web-based platform designed to bridge agricultural producers and energy stakeholders. It facilitates product ordering, claim submissions, document uploads, and administrative oversight.

Q2: Who can use the system?
A:

Lecturers (or Contractors): Submit monthly claims and supporting documents.

Admins: Manage products, orders, and approve/reject claims.

Q3: What technologies are used in this system?
A:

ASP.NET Core MVC (backend & UI logic)

Entity Framework Core (data access)

SQL Server (database)

Firebase

HTML/CSS/Bootstrap (UI design)

Q4: How do I log in as an Admin?
A: Use the admin email specified during seeding (e.g., admin@agro.com, Password-Admin@123). If not seeded, you can manually register as admin or modify the DB directly.

Q5: I forgot my password. How do I reset it?
A: Currently, the system does not support automated password recovery. Contact the system administrator for manual reset.

Q6: Why can't I access the Products Page?
A: Only logged-in users can access these pages. Make sure you are signed in using a valid account.

Q7: Can this project be extended for mobile use?
A: Yes. The backend APIs can be reused for a mobile frontend. Technologies like Xamarin or MAUI can help build mobile versions of the app.
-----------------------------------------------------------------------------------------
Technology Stack

- Firebase
- Android Studio
- Kotlin
- Figma
- Google Tools
-----------------------------------------------------------------------------------------
## References
Microsoft Docs – Entity Framework Core Overview
Microsoft Learn. (n.d.). Retrieved from: https://learn.microsoft.com/en-us/ef/core/

Useful for understanding ORM, database migrations, and LINQ usage in .NET applications.

ASP.NET Core Documentation – Authentication and Authorization
Microsoft Learn. (n.d.). Retrieved from: https://learn.microsoft.com/en-us/aspnet/core/security/?view=aspnetcore-6.0

Covers how to set up role-based access control, identity, and secure login systems.

W3Schools – SQL Database Design Basics
W3Schools. (n.d.). Retrieved from: https://www.w3schools.com/sql/sql_intro.asp

A reference for database normalization, entity relationships, and sample SQL queries.

OWASP Foundation – Secure Authentication Practices
OWASP. (n.d.). Retrieved from: https://owasp.org/www-project-top-ten/

Offers best practices for secure login implementations and mitigating common web vulnerabilities.

Stack Overflow Developer Survey – Web Development Trends
Stack Overflow. (2023). Retrieved from: https://survey.stackoverflow.co/2023/

Provides insights into commonly used tools and frameworks, including .NET and Visual Studio, which help justify tool choices.

 <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/animate.css/4.1.1/animate.min.css"/>
 <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
<link href="https://stackpath.bootstrapcdn.com/bootstrap/5.1.3/css/bootstrap.min.css" rel = "stylesheet" >
 <script src="https://stackpath.bootstrapcdn.com/bootstrap/5.1.3/js/bootstrap.bundle.min.js" ></script>

Links to images used:
https://graphicsfamily.com/wp-content/uploads/edd/2021/08/Free-Farm-Logo-Vector-Agriculture-Logo-Template-PNG-Transparent.png
https://images.unsplash.com/photo-1471193945509-9ad0617afabf?q=80&w=1770&auto=format&fit=crop&ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D
https://images.unsplash.com/photo-1532601224476-15c79f2f7a51?q=80&w=1770&auto=format&fit=crop&ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D
https://images.unsplash.com/photo-1596733430284-f7437764b1a9?q=80&w=1770&auto=format&fit=crop&ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D
https://media0.giphy.com/media/4mTO1D0c9KInVphkSy/giphy.gif?cid=6c09b952q77oxc03f17fyxrebjr5jtz78jp9mrhmlg2buwou&ep=v1_internal_gif_by_id&rid=giphy.gif&ct=s
https://wallpaperaccess.com/full/803470.jpg
https://media.tenor.com/K2Wh1nPzugsAAAAj/stickman-dance.gif
https://images.unsplash.com/photo-1485841890310-6a055c88698a?q=80&w=1770&auto=format&fit=crop&ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D
https://wallpapers.com/images/hd/handsome-giga-chad-hmsvijj0ji4dhedr.jpg
https://th.bing.com/th/id/OIP.F6V_4Q0E2AJH03hlRQxT-wHaEK?cb=iwc2&rs=1&pid=ImgDetMain
https://th.bing.com/th/id/OIP.1iiMUT8WOI3j6wwbSwyzTAHaHa?cb=iwc2&w=1024&h=1024&rs=1&pid=ImgDetMain

---------------------------------------------------------------------------------------------
## Note for ease of use:
The registration works with a email invite, if you want to bypass this, simply navigate to /Auth/Registration
Admins(Employees were seeded--> an example is admin@agro.com, Admin@123) See the SQL script for the seeded Admin as well as DB structure.

Developed by Nikhile Reddy
