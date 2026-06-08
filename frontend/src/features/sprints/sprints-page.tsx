import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { Sprint, SprintBoard, TicketSummary } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { StatusBadge } from "@/components/task/status-badge";
import { TaskCard } from "@/components/task/task-card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Skeleton } from "@/components/ui/skeleton";
import { useProject } from "@/features/projects/project-context";
import { cn } from "@/lib/cn";

export function SprintsPage() {
  const { projectId } = useParams();
  const { setSelectedProjectId } = useProject();
  const queryClient = useQueryClient();
  const [name, setName] = useState("");
  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");
  const [selectedSprintId, setSelectedSprintId] = useState<string | null>(null);
  const [ticketIdToAdd, setTicketIdToAdd] = useState("");

  useEffect(() => {
    if (projectId) setSelectedProjectId(projectId);
  }, [projectId, setSelectedProjectId]);

  const { data: sprints = [], isLoading } = useQuery({
    queryKey: ["sprints"],
    queryFn: () => apiRequest<Sprint[]>("/api/v1/sprints"),
  });

  const { data: tickets = [] } = useQuery({
    queryKey: ["tickets", projectId],
    enabled: Boolean(projectId),
    queryFn: () => apiRequest<TicketSummary[]>(`/api/v1/tickets?projectId=${projectId}`),
  });

  const { data: board, isLoading: boardLoading } = useQuery({
    queryKey: ["sprint-board", selectedSprintId],
    enabled: Boolean(selectedSprintId),
    queryFn: () => apiRequest<SprintBoard>(`/api/v1/sprints/${selectedSprintId}/board`),
  });

  const createSprint = useMutation({
    mutationFn: () =>
      apiRequest<{ id: string }>("/api/v1/sprints", { method: "POST", body: JSON.stringify({ name, startDate, endDate }) }),
    onSuccess: () => {
      setName("");
      setStartDate("");
      setEndDate("");
      queryClient.invalidateQueries({ queryKey: ["sprints"] });
    },
  });

  const startSprint = useMutation({
    mutationFn: (id: string) => apiRequest(`/api/v1/sprints/${id}/start`, { method: "POST" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["sprints"] }),
  });

  const completeSprint = useMutation({
    mutationFn: (id: string) => apiRequest(`/api/v1/sprints/${id}/complete`, { method: "POST" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["sprints"] }),
  });

  const addTicket = useMutation({
    mutationFn: ({ sprintId, ticketId }: { sprintId: string; ticketId: string }) =>
      apiRequest(`/api/v1/sprints/${sprintId}/tickets`, { method: "POST", body: JSON.stringify({ ticketId }) }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ["sprint-board", selectedSprintId] });
      queryClient.invalidateQueries({ queryKey: ["sprints"] });
      setTicketIdToAdd("");
    },
  });

  return (
    <div>
      <PageHeader title="Sprints" subtitle="Plan, start, and track sprint progress." />

      <div className="mb-6 rounded-lg border bg-card p-4 shadow-card">
        <h2 className="mb-3 text-sm font-medium">Create sprint</h2>
        <div className="grid grid-cols-1 gap-2 md:grid-cols-3">
          <Input placeholder="Sprint name" value={name} onChange={(e) => setName(e.target.value)} />
          <Input type="date" value={startDate} onChange={(e) => setStartDate(e.target.value)} />
          <Input type="date" value={endDate} onChange={(e) => setEndDate(e.target.value)} />
        </div>
        <Button className="mt-3" onClick={() => createSprint.mutate()}>
          Create sprint
        </Button>
      </div>

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-5">
        <div className="rounded-lg border bg-card p-4 shadow-card lg:col-span-2">
          <h2 className="mb-3 text-sm font-semibold">Sprint list</h2>
          {isLoading ? (
            <div className="space-y-2">
              {Array.from({ length: 3 }).map((_, i) => (
                <Skeleton key={i} className="h-16 w-full" />
              ))}
            </div>
          ) : (
            <ul className="space-y-2">
              {sprints.map((s) => (
                <li
                  key={s.id}
                  className={cn(
                    "rounded-lg border p-3 transition",
                    selectedSprintId === s.id && "border-primary bg-accent/30",
                  )}
                >
                  <div className="flex items-start justify-between gap-2">
                    <button type="button" className="text-left" onClick={() => setSelectedSprintId(s.id)}>
                      <p className="font-medium text-foreground">{s.name}</p>
                      <p className="text-xs text-muted-foreground">
                        {s.status} · {s.completedStoryPoints}/{s.totalStoryPoints} SP
                      </p>
                      <div className="mt-2 h-1.5 w-full overflow-hidden rounded-full bg-muted">
                        <div
                          className="h-full rounded-full bg-primary transition-all"
                          style={{
                            width: s.totalStoryPoints ? `${(s.completedStoryPoints / s.totalStoryPoints) * 100}%` : "0%",
                          }}
                        />
                      </div>
                    </button>
                    <div className="flex shrink-0 flex-col gap-1">
                      <Button size="sm" variant="outline" onClick={() => startSprint.mutate(s.id)}>
                        Start
                      </Button>
                      <Button size="sm" variant="secondary" onClick={() => completeSprint.mutate(s.id)}>
                        Complete
                      </Button>
                    </div>
                  </div>
                </li>
              ))}
            </ul>
          )}
        </div>

        <div className="rounded-lg border bg-card p-4 shadow-card lg:col-span-3">
          <h2 className="mb-3 text-sm font-semibold">Sprint board</h2>
          {boardLoading ? (
            <Skeleton className="h-48 w-full" />
          ) : board ? (
            <div className="space-y-4">
              <div className="flex items-center justify-between text-sm">
                <span className="text-muted-foreground">
                  {board.progress.completedStoryPoints}/{board.progress.totalStoryPoints} SP completed
                </span>
                <span className="font-medium text-primary">{board.progress.completionPercentage}%</span>
              </div>
              <div className="h-2 overflow-hidden rounded-full bg-muted">
                <div
                  className="h-full rounded-full bg-primary"
                  style={{ width: `${board.progress.completionPercentage}%` }}
                />
              </div>
              <div className="flex gap-2">
                <select
                  value={ticketIdToAdd}
                  onChange={(e) => setTicketIdToAdd(e.target.value)}
                  className="flex-1 rounded-md border bg-background px-2 py-1.5 text-sm"
                >
                  <option value="">Add ticket to sprint</option>
                  {tickets.map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.title}
                    </option>
                  ))}
                </select>
                <Button onClick={() => addTicket.mutate({ sprintId: board.id, ticketId: ticketIdToAdd })} disabled={!ticketIdToAdd}>
                  Add
                </Button>
              </div>
              <div className="flex gap-3 overflow-x-auto">
                {board.columns.map((col) => (
                  <div key={col.status} className="w-64 shrink-0 rounded-lg border bg-muted/30 p-2">
                    <div className="mb-2 flex items-center justify-between px-1">
                      <StatusBadge status={col.status} />
                      <span className="text-xs text-muted-foreground">{col.tickets.length}</span>
                    </div>
                    <div className="space-y-2">
                      {col.tickets.map((t) => (
                        <TaskCard key={t.id} ticket={t} />
                      ))}
                    </div>
                  </div>
                ))}
              </div>
            </div>
          ) : (
            <p className="text-sm text-muted-foreground">Select a sprint to view its board.</p>
          )}
        </div>
      </div>
    </div>
  );
}
