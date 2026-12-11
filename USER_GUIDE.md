# Personal Task Manager — User Guide

Welcome to the **Personal Task Manager**, a full-stack web application built with **.NET 10 Blazor**, **ASP.NET Core Identity**, and **Neon (PostgreSQL)**. This guide explains how to create an account, manage your daily tasks, and organize your workflow.

---

## 1. Getting Started

### Creating an Account
1. Open the application in your web browser.
2. Click **Register** in the navigation menu.
3. Enter your **Email Address** and choose a strong **Password** (must meet standard complexity requirements: uppercase, lowercase, number, and special character).
4. Click **Register** to create your personal workspace. Your tasks are strictly private and tied only to your account.

### Logging In and Out
* **Log In:** Click **Log in** in the navigation bar and enter your registered email and password.
* **Log Out:** Click **Logout** in the navigation bar at any time to end your session securely.

---

## 2. Managing Tasks on the Dashboard

Once logged in, navigate to **Dashboard** (`/dashboard`) to view and manage your tasks.

### Adding a New Task
1. Locate the **Add a New Task** card at the top of the Dashboard.
2. Fill in the task details:
   * **Title (Required):** A short summary of what needs to be done.
   * **Category (Optional):** Group tasks by context (e.g., *School*, *Work*, *Personal*). Defaults to `General` if left blank.
   * **Priority:** Select **Low**, **Medium**, or **High**.
   * **Deadline (Optional):** Choose a due date from the calendar picker.
   * **Description (Optional):** Add extra notes, links, or assignment instructions.
3. Click **Add Task**. Your task is saved immediately to the cloud database.

### Viewing & Sorting
* Your dashboard automatically sorts incomplete tasks to the top, ordered by **Priority** (High → Low) and then by **Earliest Deadline**.
* Overdue tasks are highlighted in bold red text so you can spot urgent responsibilities immediately.
* The badge in the top-right corner displays a live count of your **Pending** vs. **Total** tasks.

### Completing Tasks
* Click the checkbox in the **Done** column next to any task to mark it as completed.
* Completed tasks move to the bottom of the list with strikethrough styling. Uncheck the box at any time to reopen a task.

### Editing a Task Inline
1. Click the **Edit** button on the right side of the task row.
2. Modify the **Title**, **Description**, **Category**, **Priority**, **Deadline**, or **Completion** status directly inside the highlighted row.
3. Click **Save** to apply your changes, or **Cancel** to discard them.

### Deleting a Task
* Click the **Delete** button next to a task to permanently remove it from your dashboard.

---

## 3. Filtering Tasks
Use the two filter dropdowns above the task table to narrow down your view:
* **Category Filter:** View tasks belonging to a specific category (e.g., *School*) or select **All Categories**.
* **Status Filter:** Switch between **All Tasks**, **Pending Only**, and **Completed Only**.

---

## 4. Accessibility & Device Support
* **Responsive Design:** The interface adapts automatically to desktop monitors, tablets, and smartphones.
* **Keyboard & Screen Reader Friendly:** All form controls, filters, and action buttons support full keyboard navigation (`Tab` / `Enter` / `Space`) and descriptive screen-reader labels compliant with **WCAG 2.2 Level AA** standards.
