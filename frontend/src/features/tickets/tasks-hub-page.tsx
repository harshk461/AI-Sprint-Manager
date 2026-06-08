import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { DndContext, type DragEndEvent, useDraggable, useDroppable } from "@dnd-kit/core";
import { CSS } from "@dnd-kit/utilities";
import { useEffect, useMemo, useState } from "react";
import { useNavigate, useParams, useSearchParams } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { TicketSummary } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { PageToolbar } from "@/components/layout/page-toolbar";
import { PriorityBadge } from "@/components/task/priority-badge";
import { StatusBadge } from "@/components/task/status-badge";
import { StoryPointsChip } from "@/components/task/story-points-chip";
import { TaskCard } from "@/components/task/task-card";
import { UserAvatar } from "@/components/task/user-avatar";
import { ViewSwitcher } from "@/components/task/view-switcher";
import { Button } from "@/components/ui/button";
import {
  DataTable,
  DataTableBody,
  DataTableCell,
  DataTableHead,
  DataTableHeaderCell,
  DataTableRow,
} from "@/components/ui/data-table";
import { EmptyState } from "@/components/ui/empty-state";
import { Skeleton } from "@/components/ui/skeleton";
import { TaskDetailSheet } from "@/features/tickets/task-detail-sheet";
import { useProject } from "@/features/projects/project-context";
import { TICKET_STATUSES } from "@/lib/ticket-styles";
import { cn } from "@/lib/cn";
import { Ticket } from "lucide-react";

const COLUMNS = TICKET_STATUSES;

export function TasksHubPage() {
  const { projectId } = useParams();
  const { setSelectedProjectId } = useProject();
  const [searchParams, setSearchParams] = useSearchParams();
  const navigate = useNavigate();
  const queryClient = useQueryClient();

  const view = searchParams.get("view") === "board" ? "board" : "list";
  const selectedTaskId = searchParams.get("task");

  const [status, setStatus] = useState("");
  const [assignee, setAssignee] = useState("");
  const [sprint, setSprint] = useState("");

  useEffect(() => {
    if (projectId) setSelectedProjectId(projectId);
  }, [projectId, setSelectedProjectId]);

  const { data: tickets = [], isLoading } = useQuery({
    queryKey: ["tickets", projectId, status, assignee, sprint],
    enabled: Boolean(projectId),
    queryFn: () => {
      const params = new URLSearchParams();
      if (projectId) params.set("projectId", projectId);
      if (status) params.set("status", status);
      if (assignee) params.set("assignedTo", assignee);
      if (sprint) params.set("sprintId", sprint);
      return apiRequest<TicketSummary[]>(`/api/v1/tickets?${params.toString()}`);
    },
  });

  const assignees = useMemo(
    () => Array.from(new Map(tickets.filter((t) => t.assignedTo).map((t) => [t.assignedTo!, t.assigneeName])).entries()),
    [tickets],
  );
  const sprints = useMemo(
    () => Array.from(new Map(tickets.filter((t) => t.sprintId).map((t) => [t.sprintId!, t.sprintId!])).keys()),
    [tickets],
  );

  const updateStatus = useMutation({
    mutationFn: ({ id, status: next }: { id: string; status: string }) =>
      apiRequest(`/api/v1/tickets/${id}/status`, { method: "PATCH", body: JSON.stringify({ status: next }) }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["tickets"] }),
  });

  function setView(next: "list" | "board") {
    const params = new URLSearchParams(searchParams);
    if (next === "board") params.set("view", "board");
    else params.delete("view");
    setSearchParams(params, { replace: true });
  }

  function openTask(id: string) {
    const params = new URLSearchParams(searchParams);
    params.set("task", id);
    setSearchParams(params);
  }

  function closeTask() {
    const params = new URLSearchParams(searchParams);
    params.delete("task");
    setSearchParams(params, { replace: true });
    if (window.location.pathname.startsWith("/tickets/")) {
      navigate(`/projects/${projectId}/tasks${view === "board" ? "?view=board" : ""}`, { replace: true });
    }
  }

  function onDragEnd(event: DragEndEvent) {
    const ticketId = event.active.id.toString();
    const nextStatus = event.over?.id.toString();
    if (!nextStatus || !COLUMNS.includes(nextStatus as (typeof COLUMNS)[number])) return;
    updateStatus.mutate({ id: ticketId, status: nextStatus });
  }

  return (
    <div>
      <PageHeader title="Tasks" subtitle="Manage work items in list or board view." />

      <PageToolbar>
        <ViewSwitcher value={view} onChange={setView} />
        <div className="flex flex-wrap items-center gap-2">
          <select value={status} onChange={(e) => setStatus(e.target.value)} className="rounded-md border bg-card px-3 py-1.5 text-sm">
            <option value="">All statuses</option>
            {COLUMNS.map((s) => (
              <option key={s} value={s}>
                {s}
              </option>
            ))}
          </select>
          <select value={assignee} onChange={(e) => setAssignee(e.target.value)} className="rounded-md border bg-card px-3 py-1.5 text-sm">
            <option value="">All assignees</option>
            {assignees.map(([id, name]) => (
              <option key={id} value={id}>
                {name}
              </option>
            ))}
          </select>
          <select value={sprint} onChange={(e) => setSprint(e.target.value)} className="rounded-md border bg-card px-3 py-1.5 text-sm">
            <option value="">All sprints</option>
            {sprints.map((id) => (
              <option key={id} value={id}>
                {id.slice(0, 8)}
              </option>
            ))}
          </select>
          <Button
            variant="outline"
            size="sm"
            onClick={() => {
              setStatus("");
              setAssignee("");
              setSprint("");
            }}
          >
            Clear
          </Button>
        </div>
      </PageToolbar>

      {view === "list" ? (
        isLoading ? (
          <div className="space-y-2">
            {Array.from({ length: 6 }).map((_, i) => (
              <Skeleton key={i} className="h-10 w-full" />
            ))}
          </div>
        ) : tickets.length === 0 ? (
          <EmptyState icon={<Ticket className="h-8 w-8" />} title="No tasks yet" description="Tasks appear here when requirements are generated or tickets are created." />
        ) : (
          <DataTable>
            <DataTableHead>
              <tr>
                <DataTableHeaderCell>Title</DataTableHeaderCell>
                <DataTableHeaderCell>Assignee</DataTableHeaderCell>
                <DataTableHeaderCell>Status</DataTableHeaderCell>
                <DataTableHeaderCell>Priority</DataTableHeaderCell>
                <DataTableHeaderCell>SP</DataTableHeaderCell>
                <DataTableHeaderCell>Sprint</DataTableHeaderCell>
              </tr>
            </DataTableHead>
            <DataTableBody>
              {tickets.map((ticket) => (
                <DataTableRow key={ticket.id} onClick={() => openTask(ticket.id)}>
                  <DataTableCell>
                    <span className="font-medium text-foreground">{ticket.title}</span>
                  </DataTableCell>
                  <DataTableCell>
                    <UserAvatar name={ticket.assigneeName} className="h-7 w-7" />
                  </DataTableCell>
                  <DataTableCell>
                    <StatusBadge status={ticket.status} />
                  </DataTableCell>
                  <DataTableCell>
                    <PriorityBadge priority={ticket.priority} />
                  </DataTableCell>
                  <DataTableCell>
                    <StoryPointsChip points={ticket.storyPoints} />
                  </DataTableCell>
                  <DataTableCell className="text-muted-foreground">{ticket.sprintId?.slice(0, 8) ?? "—"}</DataTableCell>
                </DataTableRow>
              ))}
            </DataTableBody>
          </DataTable>
        )
      ) : (
        <DndContext onDragEnd={onDragEnd}>
          <div className="flex gap-3 overflow-x-auto pb-2">
            {COLUMNS.map((column) => {
              const colTickets = tickets.filter((t) => t.status === column);
              const spTotal = colTickets.reduce((sum, t) => sum + t.storyPoints, 0);
              return (
                <KanbanColumn
                  key={column}
                  status={column}
                  tickets={colTickets}
                  spTotal={spTotal}
                  onOpenTask={openTask}
                />
              );
            })}
          </div>
        </DndContext>
      )}

      <TaskDetailSheet taskId={selectedTaskId} open={Boolean(selectedTaskId)} onOpenChange={(open) => !open && closeTask()} />
    </div>
  );
}

function KanbanColumn({
  status,
  tickets,
  spTotal,
  onOpenTask,
}: {
  status: string;
  tickets: TicketSummary[];
  spTotal: number;
  onOpenTask: (id: string) => void;
}) {
  const { setNodeRef, isOver } = useDroppable({ id: status });

  return (
    <div
      ref={setNodeRef}
      className={cn(
        "flex w-72 shrink-0 flex-col rounded-lg border bg-muted/30",
        isOver && "ring-2 ring-primary",
      )}
    >
      <div className="flex items-center justify-between border-b px-3 py-2">
        <h3 className="text-sm font-semibold">{status}</h3>
        <span className="text-xs text-muted-foreground">
          {tickets.length} · {spTotal} SP
        </span>
      </div>
      <div className="flex flex-col gap-2 p-2">
        {tickets.length === 0 ? (
          <p className="py-4 text-center text-xs text-muted-foreground">No tasks</p>
        ) : (
          tickets.map((ticket) => <DraggableTaskCard key={ticket.id} ticket={ticket} onOpen={() => onOpenTask(ticket.id)} />)
        )}
      </div>
    </div>
  );
}

function DraggableTaskCard({ ticket, onOpen }: { ticket: TicketSummary; onOpen: () => void }) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({ id: ticket.id });
  const style = { transform: CSS.Translate.toString(transform) };

  return (
    <div ref={setNodeRef} style={style}>
      <TaskCard
        ticket={ticket}
        onClick={onOpen}
        isDragging={isDragging}
        dragHandleProps={{ ...listeners, ...attributes }}
      />
    </div>
  );
}
