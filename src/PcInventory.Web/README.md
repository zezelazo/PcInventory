# PC Inventory Web

Frontend React application for PC Inventory management system.

## Tech Stack

- **React 18** + TypeScript
- **Vite** - Build tool
- **PrimeReact** - UI Components
- **PrimeFlex** - CSS Utilities
- **Axios** - HTTP Client
- **React Router v6** - Navigation
- **jwt-decode** - JWT Token handling

## Getting Started

### Prerequisites

- Node.js 18+
- npm or yarn
- Backend API running on `http://localhost:5000`

### Installation

```bash
# Install dependencies
npm install

# Start development server
npm run dev
```

The app will be available at `http://localhost:5173`

### Environment Variables

Create a `.env` file in the root directory:

```env
VITE_API_URL=http://localhost:5000/api
```

## Project Structure

```
src/
??? api/                 # API clients
?   ??? axiosClient.ts   # Axios instance with interceptors
?   ??? authApi.ts       # Authentication endpoints
?   ??? computersApi.ts  # Computers CRUD
?   ??? catalogsApi.ts   # Catalogs CRUD
?   ??? lookupsApi.ts    # Dropdown data
??? components/
?   ??? common/          # Shared components
?   ?   ??? CatalogPage.tsx
?   ?   ??? ProtectedRoute.tsx
?   ??? layout/
?       ??? AppLayout.tsx
?       ??? Navbar.tsx
??? contexts/
?   ??? AuthContext.tsx  # Authentication state
??? hooks/
?   ??? useToast.ts      # Toast notifications
??? pages/
?   ??? auth/
?   ?   ??? LoginPage.tsx
?   ?   ??? RegisterPage.tsx
?   ??? computers/
?   ?   ??? ComputersPage.tsx
?   ??? catalogs/
?       ??? RamsPage.tsx
?       ??? GpusPage.tsx
?       ??? ProcessorsPage.tsx
?       ??? StoragesPage.tsx
?       ??? PsusPage.tsx
?       ??? MainBoardsPage.tsx
??? routes/
?   ??? AppRoutes.tsx    # Route configuration
??? types/               # TypeScript interfaces
    ??? auth.ts
    ??? computer.ts
    ??? catalogs.ts
```

## Features

- **Authentication**: Login/Register with JWT tokens
- **Computers Management**: Grid with pagination, sorting, and CRUD dialog
- **Catalogs Management** (Admin only):
  - RAMs
  - GPUs
  - Processors
  - Storages
  - PSUs
  - MainBoards
- **Protected Routes**: Role-based access control
- **Toast Notifications**: Success/Error feedback

## Available Scripts

```bash
npm run dev      # Start development server
npm run build    # Build for production
npm run preview  # Preview production build
npm run lint     # Run ESLint
```

## Backend Configuration

Ensure the backend has CORS configured for `http://localhost:5173` in `appsettings.Development.json`:

```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173"],
    "AllowedMethods": ["GET", "POST", "PUT", "DELETE", "OPTIONS"],
    "AllowedHeaders": ["*"],
    "AllowCredentials": true
  }
}
