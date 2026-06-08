import { Bell, ChevronDown, Plus } from "lucide-react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { apiRequest } from "@/api/client";
import type { NotificationItem } from "@/api/types";
import { Button } from "@/components/ui/button";
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { useProject } from "@/features/projects/project-context";

export function TopBar() {
  const { projects, selectedProject, selectedProjectId, setSelectedProjectId } = useProject();
  const location = useLocation();
  const navigate = useNavigate();

  const { data: unread = [] } = useQuery({
    queryKey: ["notifications", "unread"],
    queryFn: () => apiRequest<NotificationItem[]>("/api/v1/notifications?unreadOnly=true"),
    staleTime: 30_000,
  });

  const crumbs = buildBreadcrumbs(location.pathname, selectedProject?.name);

  return (
    <header className="flex h-14 items-center justify-between border-b bg-card px-4">
      <div className="flex min-w-0 items-center gap-3">
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button variant="outline" size="sm" className="max-w-[200px] justify-between gap-2">
              <span className="truncate">{selectedProject?.name ?? "Select project"}</span>
              <ChevronDown className="h-4 w-4 shrink-0 opacity-60" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="start" className="w-56">
            {projects.map((p) => (
              <DropdownMenuItem
                key={p.id}
                onClick={() => {
                  setSelectedProjectId(p.id);
                  navigate(`/projects/${p.id}/tasks`);
                }}
              >
                {p.name}
              </DropdownMenuItem>
            ))}
          </DropdownMenuContent>
        </DropdownMenu>

        <nav className="hidden items-center gap-1 text-sm text-muted-foreground md:flex">
          {crumbs.map((c, i) => (
            <span key={c} className="flex items-center gap-1">
              {i > 0 ? <span>/</span> : null}
              <span className={i === crumbs.length - 1 ? "font-medium text-foreground" : ""}>{c}</span>
            </span>
          ))}
        </nav>
      </div>

      <div className="flex items-center gap-2">
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button size="sm">
              <Plus className="h-4 w-4" />
              Create
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end">
            {selectedProjectId ? (
              <>
                <DropdownMenuItem onClick={() => navigate(`/projects/${selectedProjectId}/requirements`)}>
                  Requirement
                </DropdownMenuItem>
                <DropdownMenuItem onClick={() => navigate(`/projects/${selectedProjectId}/sprints`)}>
                  Sprint
                </DropdownMenuItem>
              </>
            ) : null}
            <DropdownMenuItem onClick={() => navigate("/projects")}>Project</DropdownMenuItem>
          </DropdownMenuContent>
        </DropdownMenu>

        <Button variant="ghost" size="icon" asChild>
          <Link to="/notifications" className="relative">
            <Bell className="h-4 w-4" />
            {unread.length > 0 ? (
              <span className="absolute -right-0.5 -top-0.5 flex h-4 w-4 items-center justify-center rounded-full bg-primary text-[10px] text-primary-foreground">
                {unread.length}
              </span>
            ) : null}
          </Link>
        </Button>
      </div>
    </header>
  );
}

function buildBreadcrumbs(path: string, projectName?: string) {
  const parts: string[] = [];
  if (projectName) parts.push(projectName);
  if (path.includes("/tasks")) parts.push("Tasks");
  if (path.includes("/requirements")) parts.push("Requirements");
  if (path.includes("/sprints")) parts.push("Sprints");
  if (path === "/projects") parts.push("Spaces");
  if (path === "/notifications") parts.push("Inbox");
  if (path === "/dashboard") parts.push("Workload");
  if (path === "/users") parts.push("Users");
  if (path === "/skills") parts.push("Skills");
  return parts.length ? parts : ["Home"];
}
