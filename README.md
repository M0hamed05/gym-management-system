# VIP Gym Management System

ASP.NET Core MVC gym management platform with a Tailwind CSS v4 + React (islands) front end. It includes role-based dashboards, side-drawer workflows, dark/light theme support, and a static GitHub Pages demo that mirrors the main flows.

## Key Features

- **Role-based access**: GymManager (Admin), Receptionist, Trainer, and Member.
- **Members**: create/edit members (barcode supported; a manual barcode is validated for duplicates like email, or auto-generated when left blank). Receptionist can edit member data; Admin can deactivate/remove a member from active operations.
- **Memberships & subscriptions**: plans, subscriptions, and front-desk subscription management.
- **Desk requests (freeze / discount)**: members can request a subscription freeze from the portal; receptionists can submit freeze/discount requests from Subscriptions. Requests appear in a Requests table with status (Pending/Approved/Rejected). **Only Admin (GymManager) can approve/reject**; reception/member see status (no approval action for reception). An approved freeze applies the subscription freeze.
- **Attendance**: check-in/check-out with a default "Inside Now (today)" view, day/status filters, and automatic close-out of previous-day open sessions (marked done/auto-closed).
- **Store & inventory**: products, categories, and inventory/stock movements.
- **Product Q&A**: per-product questions & answers as a simple usage guide for members. Admins and Trainers can add/edit/delete Q&As; all signed-in roles can view.
- **Operations**: financials/POS/expenses/employees plus member InBody & injury records.
- **Injuries visibility**: injuries/health notes are visible to Admin (Operations), Trainer (dashboard, for assigned members), and the Member (portal).
- **Trainer tools**: trainer dashboard, assigned members, and training notes.
- **Member portal**: profile/barcode, plan/session status, freeze-request submission/status, attendance, injuries, and trainer notes.
- **Audit & admin**: staff accounts and audit logs (Admin).

## Live GitHub Pages Demo (`main` -> `/docs`)

- **Live Demo:** `https://<username>.github.io/GymManagementSystem/` *(Enable GitHub Pages: Settings -> Pages -> Deploy from branch `main` / `/docs`)*
- Runs fully client-side with pre-seeded `localStorage` data (`docs/js/demo-store.js`) for offline demo CRUD/role views.
- Use the footer **Reset Demo Data** button to restore the seeded demo state.

## Demo Accounts

| Role | Email | Password | Access Scope |
| :--- | :--- | :--- | :--- |
| **Admin (`GymManager`)** | `admin@vipgym.com` | `Admin@123` | Full access: Dashboard, Members, Plans, Subscriptions, Attendance, Store & Inventory, Product Q&A, Requests (approve/reject), Operations, Trainers, Staff Accounts, Audit Logs |
| **Staff / Receptionist** | `reception@vipgym.com` | `Staff@123` | Front desk: Dashboard, Members (view/edit), Plans, Subscriptions (submit freeze/discount requests), Attendance, Store & Inventory, Product Q&A (view), Requests (view status), Operations (desk functions) |
| **Trainer** | `trainer@vipgym.com` | `Trainer@123` | Trainer Dashboard (assigned members + injuries), Training Notes, Product Q&A (manage) |
| **Member** | `member@vipgym.com` | `Member@123` | Member Portal (plan/sessions/barcode, request freeze + see status, attendance, injuries, trainer notes), Product Q&A (view) |

> **Tip:** On the demo login screen, use **Quick Demo Accounts** to auto-fill credentials.

## Keyboard Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `/` | Focus the search bar on table pages |
| `Alt + N` | Open the primary `+ Add / Create` right-side drawer |
| `Alt + S` | Submit the active form inside the side drawer |
| `Esc` | Close the open side drawer or navbar dropdown |

## Run Locally (original app)

Prerequisites: .NET 8 SDK (and Node.js if you rebuild the Vite client assets).

```bash
dotnet restore
dotnet build GymManagementSystem.sln -c Debug
dotnet run --project GymManagementSystem.Web
```

- The app applies EF Core migrations automatically on startup (`Database.MigrateAsync()`), including the Product Q&A / desk-request schema updates.
- To apply migrations manually:

```bash
dotnet ef database update -p GymManagementSystem.Infrastructure -s GymManagementSystem.Web
```

## Project Structure

- `GymManagementSystem.Web/` - ASP.NET Core MVC web app (controllers, views, React islands in `ClientApp/`, built assets in `wwwroot/dist/`).
- `GymManagementSystem.Application/` - DTOs and service interfaces.
- `GymManagementSystem.Infrastructure/` - EF Core DbContext, services, migrations.
- `GymManagementSystem.Domain/` - entities and enums.
- `docs/` - static GitHub Pages demo (client-side mirror of the main flows).

## Keeping `docs/` in Sync

`docs/assets/app.css` is mirrored from `GymManagementSystem.Web/wwwroot/dist/app.css`, and `docs/images/background.jpg` from `GymManagementSystem.Web/wwwroot/images/background.jpg`. UI/behavior changes made in `Views/` or `ClientApp/` should be mirrored into `docs/` (`docs/js/demo-app.js`, `docs/js/demo-views-extra.js`, `docs/js/demo-store.js`).
