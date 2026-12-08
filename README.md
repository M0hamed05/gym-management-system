# VIP Gym Management System

A system built to handle core CRUD operations in a gym management system for both members and products, while automating time-consuming manual tasks like freeze requests and admin operations. Built after full documentation throughout the term under the System Analysis and Design course with a great team: [Mohamed Gamal](https://github.com/m9ham3djamal2006pc-png) and [Mohamed Rafiq](https://github.com/morafiq456a-cyber).

---

## Live Demo

- **Live Demo:** [https://m0hamed05.github.io/gym-management-system/](https://m0hamed05.github.io/gym-management-system/)
- Runs fully client-side with pre-seeded `localStorage` data (`docs/js/demo-store.js`) so you can test all roles and CRUD workflows directly in the browser.

---

## Role Walkthrough Videos

### 1. Admin (`GymManager`)
- **Flows Covered:** Dashboard analytics, approving/rejecting freeze & discount requests, financials/POS, trainers, staff accounts, and audit logs.
- **Video:**

https://github.com/user-attachments/assets/c85d915a-b41a-46b1-8d7b-66606dd49ae6

### 2. Staff / Receptionist
- **Flows Covered:** Member registration/barcode, subscriptions, submitting freeze/discount requests, live check-in/out attendance, and store & inventory.
- **Video:**




https://github.com/user-attachments/assets/9bac2b6e-70f1-4c0b-9145-fa79c26d0d5b






### 3. Trainer
- **Flows Covered:** Assigned members dashboard, injury alerts, dated training notes, and managing Product Q&A.
- **Video:**
  
https://github.com/user-attachments/assets/8cd7d224-84e2-49f8-a731-d1d74be7cfb9

### 4. Member
- **Flows Covered:** Personal barcode, active plan/sessions, submitting freeze requests & tracking status, InBody/injuries, trainer notes, and Product Q&A.
- **Video:**
  
https://github.com/user-attachments/assets/aa6720da-c704-4e29-8f68-76a9ad283c55


---

## Demo Accounts

| Role | Email | Password | Access Scope |
| :--- | :--- | :--- | :--- |
| **Admin (`GymManager`)** | `admin@vipgym.com` | `Admin@123` | Full access: Dashboard, Members, Plans, Subscriptions, Attendance, Store & Inventory, Product Q&A, Requests (approve/reject), Operations, Trainers, Staff Accounts, Audit Logs |
| **Staff / Receptionist** | `reception@vipgym.com` | `Staff@123` | Front desk: Dashboard, Members (view/edit), Plans, Subscriptions (submit freeze/discount requests), Attendance, Store & Inventory, Product Q&A (view), Requests (view status), Operations (desk functions) |
| **Trainer** | `trainer@vipgym.com` | `Trainer@123` | Trainer Dashboard (assigned members + injuries), Training Notes, Product Q&A (manage) |
| **Member** | `member@vipgym.com` | `Member@123` | Member Portal (plan/sessions/barcode, request freeze + see status, attendance, injuries, trainer notes), Product Q&A (view) |

> **Tip:** On the demo login screen, use **Quick Demo Accounts** to auto-fill credentials.

---

## Key Features

- **Role-Based Access:** Dedicated experiences for `GymManager` (Admin), `Receptionist`, `Trainer`, and `Member`.
- **Members Management:** Create/edit members with barcode support (manual barcodes are validated for duplicates like email, or auto-generated when left blank). Receptionists can edit member data; Admins can deactivate/remove members from active operations.
- **Memberships & Subscriptions:** Manage plans, active subscriptions, and front-desk renewals.
- **Desk Requests (Freeze / Discount):** Members can request a subscription freeze from their portal; receptionists can submit freeze or discount requests from Subscriptions. All requests appear in a Requests table (`Pending` / `Approved` / `Rejected`). **Only Admin (`GymManager`) can approve or reject**; receptionists and members can track status. Approved freezes automatically apply to the subscription.
- **Attendance Tracking:** Barcode/name check-in and check-out featuring a default **"Inside Now (Today)"** view, day/status filters, and automatic close-out of previous-day open sessions (marked done/auto-closed).
- **Store & Inventory:** Manage products, categories, and stock movements.
- **Product Q&A:** Per-product usage guides and FAQs for members. Admins and Trainers can add/edit/delete Q&As; all signed-in roles can view them.
- **Operations & Financials:** Financials, POS sales, expenses, employees, plus member InBody and injury records.
- **Injuries Visibility:** Injuries and health notes are surfaced to Admin (Operations), Trainer (Dashboard for assigned members), and the Member (Portal).
- **Trainer Tools:** Assigned members overview, injury alerts, and dated training notes.
- **Member Portal:** Personal profile and barcode, plan/session status, freeze request submission and status tracking, attendance history, injuries, and trainer notes.
- **Audit & Administration:** Staff account management and system-wide audit logs for Admins.

---

## Keyboard Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `/` | Focus the search bar on table pages |
| `Alt + N` | Open the primary `+ Add / Create` right-side drawer |
| `Alt + S` | Submit the active form inside the side drawer |
| `Esc` | Close the open side drawer or navbar dropdown |

---

## Project Structure

- `GymManagementSystem.Web/` — ASP.NET Core MVC web app (controllers, views, React islands in `ClientApp/`, built assets in `wwwroot/dist/`).
- `GymManagementSystem.Application/` — DTOs and service interfaces.
- `GymManagementSystem.Infrastructure/` — EF Core `DbContext`, services, and migrations.
- `GymManagementSystem.Domain/` — Core entities and enums.
- `docs/` — Static GitHub Pages demo (client-side mirror of the main flows).
dotnet restore
dotnet build GymManagementSystem.sln -c Debug
dotnet run --project GymManagementSystem.Web
