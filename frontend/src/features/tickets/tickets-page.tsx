import { useQuery } from "@tanstack/react-query";
import { useMemo, useState } from "react";
import { Link } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { TicketSummary } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { getSelectedProjectId } from "@/lib/selected-project";

export function TicketsPage() {
  const projectId = getSelectedProjectId();
  const [status, setStatus] = useState("");
  const [assignee, setAssignee] = useState("");
  const [sprint, setSprint] = useState("");

  const { data: tickets = [], isLoading } = useQuery({
    queryKey: ["tickets", projectId, status, assignee, sprint],
    queryFn: () => {
      const params = new URLSearchParams();
      if (projectId) params.set("projectId", projectId);
      if (status) params.set("status", status);
      if (assignee) params.set("assignedTo", assignee);
      if (sprint) params.set("sprintId", sprint);
      return apiRequest<TicketSummary[]>(`/api/v1/tickets?${params.toString()}`);
    },
  });
  const statuses = ["Backlog", "Todo", "InProgress", "Review", "Done", "Blocked"];
  const assignees = useMemo(
    () => Array.from(new Map(tickets.filter((t) => t.assignedTo).map((t) => [t.assignedTo!, t.assigneeName])).entries()),
    [tickets],
  );
  const sprints = useMemo(
    () => Array.from(new Map(tickets.filter((t) => t.sprintId).map((t) => [t.sprintId!, t.sprintId!])).keys()),
    [tickets],
  );

  return (
    <div>
      <PageHeader title="Tickets" subtitle="Track engineering work items." />
      <div className="mb-4 grid grid-cols-1 gap-2 rounded-lg border bg-white p-3 md:grid-cols-4">
        <select value={status} onChange={(e) => setStatus(e.target.value)} className="rounded border px-3 py-2 text-sm">
          <option value="">All statuses</option>
          {statuses.map((s) => (
            <option key={s}>{s}</option>
          ))}
        </select>
        <select value={assignee} onChange={(e) => setAssignee(e.target.value)} className="rounded border px-3 py-2 text-sm">
          <option value="">All assignees</option>
          {assignees.map(([id, name]) => (
            <option key={id} value={id}>
              {name}
            </option>
          ))}
        </select>
        <select value={sprint} onChange={(e) => setSprint(e.target.value)} className="rounded border px-3 py-2 text-sm">
          <option value="">All sprints</option>
          {sprints.map((id) => (
            <option key={id} value={id}>
              {id.slice(0, 8)}
            </option>
          ))}
        </select>
        <button
          onClick={() => {
            setStatus("");
            setAssignee("");
            setSprint("");
          }}
          className="rounded border px-3 py-2 text-sm"
        >
          Clear
        </button>
      </div>
      <div className="rounded-lg border bg-white">
        <table className="w-full text-left text-sm">
          <thead className="border-b bg-slate-50 text-slate-600">
            <tr>
              <th className="px-4 py-3">Title</th>
              <th className="px-4 py-3">Status</th>
              <th className="px-4 py-3">Priority</th>
              <th className="px-4 py-3">Story Points</th>
              <th className="px-4 py-3">Assignee</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td className="px-4 py-4 text-slate-500" colSpan={5}>
                  Loading tickets...
                </td>
              </tr>
            ) : (
              tickets.map((ticket) => (
                <tr key={ticket.id} className="border-b last:border-0">
                  <td className="px-4 py-3">
                    <Link to={`/tickets/${ticket.id}`} className="font-medium text-blue-700 hover:underline">
                      {ticket.title}
                    </Link>
                  </td>
                  <td className="px-4 py-3">{ticket.status}</td>
                  <td className="px-4 py-3">{ticket.priority}</td>
                  <td className="px-4 py-3">{ticket.storyPoints}</td>
                  <td className="px-4 py-3">{ticket.assigneeName ?? "-"}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
