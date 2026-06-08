import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { DndContext, type DragEndEvent, useDraggable, useDroppable } from "@dnd-kit/core";
import { CSS } from "@dnd-kit/utilities";
import { apiRequest } from "@/api/client";
import type { TicketSummary } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { getSelectedProjectId } from "@/lib/selected-project";

const COLUMNS = ["Backlog", "Todo", "InProgress", "Review", "Done", "Blocked"] as const;

export function KanbanPage() {
  const projectId = getSelectedProjectId();
  const queryClient = useQueryClient();

  const { data: tickets = [] } = useQuery({
    queryKey: ["tickets", "kanban", projectId],
    queryFn: () => apiRequest<TicketSummary[]>(`/api/v1/tickets${projectId ? `?projectId=${projectId}` : ""}`),
  });

  const updateStatus = useMutation({
    mutationFn: ({ id, status }: { id: string; status: string }) =>
      apiRequest(`/api/v1/tickets/${id}/status`, { method: "PATCH", body: JSON.stringify({ status }) }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["tickets"] }),
  });

  function onDragEnd(event: DragEndEvent) {
    const ticketId = event.active.id.toString();
    const status = event.over?.id.toString();
    if (!status || !COLUMNS.includes(status as (typeof COLUMNS)[number])) return;
    updateStatus.mutate({ id: ticketId, status });
  }

  return (
    <div>
      <PageHeader title="Kanban Board" subtitle="Drag cards between columns to update status." />
      <DndContext onDragEnd={onDragEnd}>
        <div className="grid grid-cols-2 gap-3 lg:grid-cols-6">
          {COLUMNS.map((column) => (
            <KanbanColumn key={column} status={column} tickets={tickets.filter((t) => t.status === column)} />
          ))}
        </div>
      </DndContext>
    </div>
  );
}

function KanbanColumn({ status, tickets }: { status: string; tickets: TicketSummary[] }) {
  const { setNodeRef, isOver } = useDroppable({ id: status });

  return (
    <div ref={setNodeRef} id={status} className={`min-h-40 rounded-lg border bg-white p-3 ${isOver ? "ring-2 ring-blue-500" : ""}`}>
      <h2 className="mb-2 text-sm font-semibold">{status}</h2>
      <div className="space-y-2">
        {tickets.map((ticket) => (
          <KanbanCard key={ticket.id} ticket={ticket} />
        ))}
      </div>
    </div>
  );
}

function KanbanCard({ ticket }: { ticket: TicketSummary }) {
  const { attributes, listeners, setNodeRef, transform, isDragging } = useDraggable({ id: ticket.id });
  const style = { transform: CSS.Translate.toString(transform) };

  return (
    <div
      ref={setNodeRef}
      style={style}
      {...listeners}
      {...attributes}
      className={`cursor-grab rounded border bg-slate-50 p-2 text-sm ${isDragging ? "opacity-50" : ""}`}
    >
      <p className="font-medium">{ticket.title}</p>
      <p className="text-xs text-slate-600">
        {ticket.storyPoints} SP • {ticket.priority}
      </p>
    </div>
  );
}
