# 🎓 Online Quiz Management System

A robust, full-stack web application built with **C#** and **ASP.NET Core MVC**. This system allows educational institutions to manage online exams with role-based access for Teachers and Students. It features automated grading, secure authentication, and complex database management using **Entity Framework Core**.

## 🚀 Key Features

### 👨‍🏫 For Teachers (Admin)
* **Quiz Management:** Create, update, and delete quizzes with multiple-choice questions.
* **Student Management:** View enrolled students and track their performance.
* **Result Analysis:** View detailed score reports for all students.

### 👨‍🎓 For Students
* **Secure Exam Portal:** Take timed quizzes in a secure environment.
* **Instant Results:** Automated grading provides immediate feedback upon submission.
* **History:** View past quiz attempts and scores.

### ⚙️ Technical Highlights
* **Role-Based Authentication:** Secure login system separating Teacher and Student capabilities.
* **Data Integrity:** Uses **Entity Framework Core** to manage complex relationships (One-to-Many, Many-to-Many) between Quizzes, Questions, and Options.
* **MVC Architecture:** Follows the Model-View-Controller design pattern for clean code separation.

## 🛠 Tech Stack

* **Backend:** C#, ASP.NET Core MVC
* **Database:** Microsoft SQL Server
* **ORM:** Entity Framework Core (Code-First approach)
* **Frontend:** HTML5, CSS3, Bootstrap
* **Tools:** Visual Studio, SQL Server Management Studio (SSMS)

## 📦 How to Run Locally

Since this project uses a SQL database, please follow these steps to set it up:

1.  **Clone the repository:**
    ```bash
    git clone [https://github.com/Raufu221/Online-Quiz.git](https://github.com/Raufu221/Online-Quiz.git)
    ```
2.  **Open the project:**
    Open the `.sln` solution file in **Visual Studio 2022**.

3.  **Configure Database:**
    * Open `appsettings.json`.
    * Update the `DefaultConnection` string to match your local SQL Server instance:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=QuizDB;Trusted_Connection=True;MultipleActiveResultSets=true"
    }
    ```

4.  **Run Migrations (Create Database):**
    * Open the **Package Manager Console** (Tools > NuGet Package Manager > Package Manager Console).
    * Run the following command to generate the database:
    ```bash
    Update-Database
    ```

5.  **Run the App:**
    Press `F5` or click the **Run** button in Visual Studio.
## 📸 Screenshots
<img width="916" height="402" alt="image" src="https://github.com/user-attachments/assets/8f1ad0f6-23d0-4511-aa7c-6a6309b18e87" />
<img width="598" height="327" alt="image" src="https://github.com/user-attachments/assets/eba0c057-f34d-43b9-a825-8dd1c6cba0fe" />
<img width="1007" height="519" alt="image" src="https://github.com/user-attachments/assets/4b0190e8-4ce9-4ce8-9089-83a1d8c97764" />
<img width="1137" height="668" alt="image" src="https://github.com/user-attachments/assets/57a336fd-9c27-4169-9a6f-bf3b22a8dde3" />
<img width="870" height="775" alt="image" src="https://github.com/user-attachments/assets/ce74566b-a9ee-41be-9fe2-a6f6bbfb073a" />
<img width="757" height="801" alt="image" src="https://github.com/user-attachments/assets/02d87bd3-b2f6-4f9f-b1fe-d8540d6a640d" />
<img width="686" height="744" alt="image" src="https://github.com/user-attachments/assets/d407bbea-e39d-4fb4-8c10-d706488c2abb" />

## 📸 Screenshots

*(You can drag and drop screenshots of your Dashboard here later!)*
