import {
  Bell,
  ChevronLeft,
  ChevronRight,
  ClipboardList,
  KanbanSquare,
  LayoutDashboard,
  LogOut,
  Rocket,
  Ticket,
  Users,
  Wrench,
} from "lucide-react";
import { NavLink } from "react-router-dom";
import { useQuery } from "@tanstack/react-query";
import { useAuth } from "@/features/auth/auth-context";
import { useProject } from "@/features/projects/project-context";
import { apiRequest } from "@/api/client";
import type { NotificationItem } from "@/api/types";
import { UserAvatar } from "@/components/task/user-avatar";
import { cn } from "@/lib/cn";

export function Sidebar({ collapsed, onToggle }: { collapsed: boolean; onToggle: () => void }) {
  const { user, logout } = useAuth();
  const { selectedProjectId } = useProject();
  const isAdmin = user?.role === "Admin";
  const base = selectedProjectId ? `/projects/${selectedProjectId}` : "/projects";

  const { data: unread = [] } = useQuery({
    queryKey: ["notifications", "unread"],
    queryFn: () => apiRequest<NotificationItem[]>("/api/v1/notifications?unreadOnly=true"),
    staleTime: 30_000,
  });

  const navItems = [
    { to: "/projects", label: "Spaces", icon: ClipboardList, end: true },
    { to: `${base}/tasks`, label: "Tasks", icon: Ticket },
    { to: `${base}/tasks?view=board`, label: "Board", icon: KanbanSquare },
    { to: `${base}/requirements`, label: "Requirements", icon: Rocket },
    { to: `${base}/sprints`, label: "Sprints", icon: LayoutDashboard },
    { to: "/notifications", label: "Inbox", icon: Bell, badge: unread.length },
  ];

  return (
    <aside
      className={cn(
        "flex h-screen flex-col border-r bg-sidebar transition-all duration-200",
        collapsed ? "w-14" : "w-56",
      )}
    >
      <div className="flex h-14 items-center justify-between border-b px-3">
        {!collapsed ? <span className="text-sm font-semibold text-primary">AI Sprint</span> : null}
        <button type="button" onClick={onToggle} className="rounded-md p-1.5 hover:bg-accent">
          {collapsed ? <ChevronRight className="h-4 w-4" /> : <ChevronLeft className="h-4 w-4" />}
        </button>
      </div>

      <nav className="flex-1 space-y-1 p-2">
        {navItems.map((item) => (
          <NavLink
            key={item.label}
            to={item.to}
            end={item.end}
            className={({ isActive }) =>
              cn(
                "relative flex items-center gap-2 rounded-md px-2 py-2 text-sm text-sidebar-foreground hover:bg-accent",
                isActive && "bg-accent font-medium text-accent-foreground before:absolute before:left-0 before:top-1 before:bottom-1 before:w-0.5 before:rounded-full before:bg-primary",
                collapsed && "justify-center px-0",
              )
            }
          >
            <item.icon className="h-4 w-4 shrink-0" />
            {!collapsed ? <span className="flex-1">{item.label}</span> : null}
            {!collapsed && item.badge ? (
              <span className="rounded-full bg-primary px-1.5 text-[10px] text-primary-foreground">{item.badge}</span>
            ) : null}
          </NavLink>
        ))}

        {isAdmin && !collapsed ? (
          <div className="pt-4">
            <p className="px-2 pb-1 text-[10px] font-semibold uppercase tracking-wider text-muted-foreground">Admin</p>
            <NavLink to="/users" className="flex items-center gap-2 rounded-md px-2 py-2 text-sm hover:bg-accent">
              <Users className="h-4 w-4" /> Users
            </NavLink>
            <NavLink to="/skills" className="flex items-center gap-2 rounded-md px-2 py-2 text-sm hover:bg-accent">
              <Wrench className="h-4 w-4" /> Skills
            </NavLink>
            <NavLink to="/dashboard" className="flex items-center gap-2 rounded-md px-2 py-2 text-sm hover:bg-accent">
              <LayoutDashboard className="h-4 w-4" /> Workload
            </NavLink>
          </div>
        ) : null}
      </nav>

      <div className="border-t p-2">
        <div className={cn("flex items-center gap-2 rounded-md p-2", collapsed && "justify-center")}>
          <UserAvatar name={user?.name} />
          {!collapsed ? (
            <div className="min-w-0 flex-1">
              <p className="truncate text-sm font-medium">{user?.name}</p>
              <p className="truncate text-xs text-muted-foreground">{user?.role}</p>
            </div>
          ) : null}
          {!collapsed ? (
            <button type="button" onClick={logout} className="rounded p-1 text-muted-foreground hover:text-destructive">
              <LogOut className="h-4 w-4" />
            </button>
          ) : null}
        </div>
      </div>
    </aside>
  );
}
