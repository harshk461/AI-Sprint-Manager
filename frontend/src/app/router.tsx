import { Navigate, Outlet, Route, Routes } from "react-router-dom";
import { AppLayout } from "@/components/layout/app-layout";
import {
  LegacyKanbanRedirect,
  LegacyRequirementsRedirect,
  LegacySprintsRedirect,
  LegacyTicketsRedirect,
  TicketDeepLinkRedirect,
} from "@/app/legacy-redirects";
import { useAuth } from "@/features/auth/auth-context";
import { LoginPage } from "@/features/auth/login-page";
import { ProjectsPage } from "@/features/projects/projects-page";
import { RequirementsPage } from "@/features/requirements/requirements-page";
import { TasksHubPage } from "@/features/tickets/tasks-hub-page";
import { SprintsPage } from "@/features/sprints/sprints-page";
import { NotificationsPage } from "@/features/notifications/notifications-page";
import { DashboardPage } from "@/features/dashboard/dashboard-page";
import { UsersPage } from "@/features/admin/users-page";
import { SkillsPage } from "@/features/admin/skills-page";

function ProtectedRoutes() {
  const { isAuthenticated } = useAuth();
  if (!isAuthenticated) return <Navigate to="/login" replace />;
  return <Outlet />;
}

function AdminRoutes() {
  const { user } = useAuth();
  if (user?.role !== "Admin") return <Navigate to="/projects" replace />;
  return <Outlet />;
}

export function AppRouter() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />
      <Route element={<ProtectedRoutes />}>
        <Route element={<AppLayout />}>
          <Route path="/" element={<Navigate to="/projects" replace />} />
          <Route path="/projects" element={<ProjectsPage />} />
          <Route path="/projects/:projectId/tasks" element={<TasksHubPage />} />
          <Route path="/projects/:projectId/requirements" element={<RequirementsPage />} />
          <Route path="/projects/:projectId/sprints" element={<SprintsPage />} />
          <Route path="/notifications" element={<NotificationsPage />} />

          <Route path="/tickets" element={<LegacyTicketsRedirect />} />
          <Route path="/tickets/:id" element={<TicketDeepLinkRedirect />} />
          <Route path="/kanban" element={<LegacyKanbanRedirect />} />
          <Route path="/requirements" element={<LegacyRequirementsRedirect />} />
          <Route path="/sprints" element={<LegacySprintsRedirect />} />

          <Route element={<AdminRoutes />}>
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/users" element={<UsersPage />} />
            <Route path="/skills" element={<SkillsPage />} />
          </Route>
        </Route>
      </Route>
      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  );
}
