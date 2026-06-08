import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { useParams } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { TicketDetail, TicketSummary } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";

export function TicketDetailPage() {
  const params = useParams();
  const id = params.id!;
  const queryClient = useQueryClient();
  const [comment, setComment] = useState("");
  const [assigneeId, setAssigneeId] = useState("");
  const [dependsOnTicketId, setDependsOnTicketId] = useState("");

  const { data: ticket, isLoading } = useQuery({
    queryKey: ["ticket", id],
    queryFn: () => apiRequest<TicketDetail>(`/api/v1/tickets/${id}`),
  });
  const { data: users = [] } = useQuery({
    queryKey: ["users"],
    queryFn: () => apiRequest<Array<{ id: string; name: string }>>("/api/v1/users"),
  });
  const { data: projectTickets = [] } = useQuery({
    queryKey: ["tickets", "for-dependencies", ticket?.projectId],
    enabled: Boolean(ticket?.projectId),
    queryFn: () => apiRequest<TicketSummary[]>(`/api/v1/tickets?projectId=${ticket?.projectId}`),
  });
  const { data: assignmentPreview = [] } = useQuery({
    queryKey: ["assignment-preview", id],
    queryFn: () =>
      apiRequest<Array<{ userId: string; name: string; total: number; reason: string }>>(`/api/v1/tickets/${id}/assignment-preview`),
  });

  const autoAssign = useMutation({
    mutationFn: () => apiRequest(`/api/v1/tickets/${id}/auto-assign`, { method: "POST" }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["ticket", id] }),
  });
  const assignManual = useMutation({
    mutationFn: () => apiRequest(`/api/v1/tickets/${id}/assign`, { method: "POST", body: JSON.stringify({ userId: assigneeId }) }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["ticket", id] }),
  });
  const addDependency = useMutation({
    mutationFn: () =>
      apiRequest(`/api/v1/tickets/${id}/dependencies`, {
        method: "POST",
        body: JSON.stringify({ dependsOnTicketId }),
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ["ticket", id] }),
  });
  const addComment = useMutation({
    mutationFn: () =>
      apiRequest(`/api/v1/tickets/${id}/comments`, {
        method: "POST",
        body: JSON.stringify({ content: comment }),
      }),
    onSuccess: () => {
      setComment("");
      queryClient.invalidateQueries({ queryKey: ["ticket", id] });
    },
  });

  if (isLoading || !ticket) return <p className="text-sm text-slate-600">Loading ticket...</p>;

  return (
    <div>
      <PageHeader
        title={ticket.title}
        subtitle={`${ticket.status} • ${ticket.priority} • ${ticket.storyPoints} SP`}
        actions={
          <button onClick={() => autoAssign.mutate()} className="rounded-md bg-slate-900 px-3 py-2 text-sm text-white">
            Auto Assign
          </button>
        }
      />

      <div className="grid grid-cols-1 gap-4 lg:grid-cols-3">
        <section className="space-y-4 lg:col-span-2">
          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Description</h2>
            <p className="text-sm text-slate-700">{ticket.description}</p>
          </div>

          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Acceptance Criteria / Definition of Done</h2>
            <ul className="list-disc pl-5 text-sm text-slate-700">
              {ticket.acceptanceCriteria.map((item) => (
                <li key={item.id}>
                  <span className="font-medium">{item.kind}:</span> {item.text}
                </li>
              ))}
            </ul>
          </div>

          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Comments</h2>
            <div className="mb-3 flex gap-2">
              <input className="flex-1 rounded border px-3 py-2 text-sm" value={comment} onChange={(e) => setComment(e.target.value)} />
              <button onClick={() => addComment.mutate()} className="rounded bg-blue-600 px-3 py-2 text-xs text-white">
                Add
              </button>
            </div>
            <ul className="space-y-2 text-sm">
              {ticket.comments.map((c) => (
                <li key={c.id} className="rounded border p-2">
                  <p className="font-medium">{c.userName}</p>
                  <p>{c.content}</p>
                </li>
              ))}
            </ul>
          </div>
        </section>
        <section className="space-y-4">
          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Assigned User</h2>
            <p className="text-sm text-slate-700">{ticket.assigneeName ?? "Unassigned"}</p>
            <div className="mt-2 flex gap-2">
              <select value={assigneeId} onChange={(e) => setAssigneeId(e.target.value)} className="flex-1 rounded border px-2 py-1 text-sm">
                <option value="">Select user</option>
                {users.map((u) => (
                  <option key={u.id} value={u.id}>
                    {u.name}
                  </option>
                ))}
              </select>
              <button onClick={() => assignManual.mutate()} className="rounded bg-slate-900 px-2 py-1 text-xs text-white">
                Assign
              </button>
            </div>
          </div>
          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Dependencies</h2>
            <ul className="space-y-1 text-sm">
              {ticket.dependencies.map((dep) => (
                <li key={dep.dependencyId}>
                  {dep.title} - <span className="text-slate-600">{dep.status}</span>
                </li>
              ))}
            </ul>
            <div className="mt-2 flex gap-2">
              <select
                value={dependsOnTicketId}
                onChange={(e) => setDependsOnTicketId(e.target.value)}
                className="flex-1 rounded border px-2 py-1 text-sm"
              >
                <option value="">Add dependency</option>
                {projectTickets
                  .filter((t) => t.id !== ticket.id)
                  .map((t) => (
                    <option key={t.id} value={t.id}>
                      {t.title}
                    </option>
                  ))}
              </select>
              <button onClick={() => addDependency.mutate()} className="rounded bg-slate-900 px-2 py-1 text-xs text-white">
                Add
              </button>
            </div>
          </div>
          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Activity History</h2>
            <ul className="space-y-2 text-sm text-slate-700">
              {ticket.activities.map((a) => (
                <li key={a.id} className="rounded border p-2">
                  <p>{a.description}</p>
                </li>
              ))}
            </ul>
          </div>
          <div className="rounded-lg border bg-white p-4">
            <h2 className="mb-2 font-semibold text-slate-900">Assignment Preview</h2>
            <ul className="space-y-2 text-sm">
              {assignmentPreview.map((c) => (
                <li key={c.userId} className="rounded border p-2">
                  <p className="font-medium">
                    {c.name} - {c.total.toFixed(2)}
                  </p>
                  <p className="text-slate-600">{c.reason}</p>
                </li>
              ))}
            </ul>
          </div>
        </section>
      </div>
    </div>
  );
}
