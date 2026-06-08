import { useQuery } from "@tanstack/react-query";
import { Navigate, useParams } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { TicketDetail } from "@/api/types";
import { useProject } from "@/features/projects/project-context";
import { Skeleton } from "@/components/ui/skeleton";

export function LegacyTicketsRedirect() {
  const { selectedProjectId } = useProject();
  if (!selectedProjectId) return <Navigate to="/projects" replace />;
  return <Navigate to={`/projects/${selectedProjectId}/tasks`} replace />;
}

export function LegacyKanbanRedirect() {
  const { selectedProjectId } = useProject();
  if (!selectedProjectId) return <Navigate to="/projects" replace />;
  return <Navigate to={`/projects/${selectedProjectId}/tasks?view=board`} replace />;
}

export function TicketDeepLinkRedirect() {
  const { id } = useParams();
  const { selectedProjectId } = useProject();

  const { data: ticket, isLoading } = useQuery({
    queryKey: ["ticket", id, "deeplink"],
    enabled: Boolean(id),
    queryFn: () => apiRequest<TicketDetail>(`/api/v1/tickets/${id}`),
  });

  if (isLoading) {
    return (
      <div className="space-y-2">
        <Skeleton className="h-8 w-48" />
        <Skeleton className="h-32 w-full" />
      </div>
    );
  }

  const projectId = ticket?.projectId ?? selectedProjectId;
  if (!projectId || !id) return <Navigate to="/projects" replace />;

  return <Navigate to={`/projects/${projectId}/tasks?task=${id}`} replace />;
}

export function LegacyRequirementsRedirect() {
  const { selectedProjectId } = useProject();
  if (!selectedProjectId) return <Navigate to="/projects" replace />;
  return <Navigate to={`/projects/${selectedProjectId}/requirements`} replace />;
}

export function LegacySprintsRedirect() {
  const { selectedProjectId } = useProject();
  if (!selectedProjectId) return <Navigate to="/projects" replace />;
  return <Navigate to={`/projects/${selectedProjectId}/sprints`} replace />;
}
