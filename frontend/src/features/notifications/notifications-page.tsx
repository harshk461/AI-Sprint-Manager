import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { format, isToday, isYesterday, parseISO } from "date-fns";
import { Bell } from "lucide-react";
import { apiRequest } from "@/api/client";
import type { NotificationItem } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { Skeleton } from "@/components/ui/skeleton";
import { cn } from "@/lib/cn";

export function NotificationsPage() {
  const queryClient = useQueryClient();
  const { data: notifications = [], isLoading } = useQuery({
    queryKey: ["notifications", "all"],
    queryFn: () => apiRequest<NotificationItem[]>("/api/v1/notifications"),
  });

  const markRead = useMutation({
    mutationFn: (id: string) => apiRequest(`/api/v1/notifications/${id}/read`, { method: "POST" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["notifications"] }),
  });

  const markAllRead = useMutation({
    mutationFn: () => apiRequest("/api/v1/notifications/read-all", { method: "POST" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["notifications"] }),
  });

  const grouped = groupByDate(notifications);

  return (
    <div>
      <PageHeader
        title="Inbox"
        subtitle="Notifications for assignments and status changes."
        actions={
          <Button variant="secondary" size="sm" onClick={() => markAllRead.mutate()}>
            Mark all read
          </Button>
        }
      />

      {isLoading ? (
        <div className="space-y-2">
          {Array.from({ length: 5 }).map((_, i) => (
            <Skeleton key={i} className="h-16 w-full" />
          ))}
        </div>
      ) : notifications.length === 0 ? (
        <EmptyState icon={<Bell className="h-8 w-8" />} title="All caught up" description="You have no notifications right now." />
      ) : (
        <div className="space-y-6">
          {Object.entries(grouped).map(([label, items]) => (
            <section key={label}>
              <h2 className="mb-2 text-xs font-semibold uppercase tracking-wide text-muted-foreground">{label}</h2>
              <ul className="divide-y overflow-hidden rounded-lg border bg-card shadow-card">
                {items.map((n) => (
                  <li key={n.id} className="flex items-center justify-between gap-4 p-4 text-sm">
                    <div className="flex items-start gap-3">
                      {!n.isRead ? <span className="mt-1.5 h-2 w-2 shrink-0 rounded-full bg-primary" /> : <span className="w-2" />}
                      <div>
                        <p className={cn(!n.isRead && "font-medium text-foreground")}>{n.message}</p>
                        <p className="text-xs text-muted-foreground">{n.type}</p>
                      </div>
                    </div>
                    {!n.isRead ? (
                      <Button size="sm" variant="ghost" onClick={() => markRead.mutate(n.id)}>
                        Mark read
                      </Button>
                    ) : null}
                  </li>
                ))}
              </ul>
            </section>
          ))}
        </div>
      )}
    </div>
  );
}

function groupByDate(notifications: NotificationItem[]) {
  const groups: Record<string, NotificationItem[]> = {};
  for (const n of notifications) {
    const date = parseISO(n.createdAt);
    let label = format(date, "MMM d, yyyy");
    if (isToday(date)) label = "Today";
    else if (isYesterday(date)) label = "Yesterday";
    groups[label] ??= [];
    groups[label].push(n);
  }
  return groups;
}
