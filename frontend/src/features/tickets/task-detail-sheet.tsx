import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { apiRequest } from "@/api/client";
import type { TicketDetail, TicketSummary } from "@/api/types";
import { PriorityBadge } from "@/components/task/priority-badge";
import { StatusBadge } from "@/components/task/status-badge";
import { StoryPointsChip } from "@/components/task/story-points-chip";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Sheet, SheetBody, SheetContent, SheetHeader } from "@/components/ui/sheet";
import { Skeleton } from "@/components/ui/skeleton";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";

export function TaskDetailSheet({
  taskId,
  open,
  onOpenChange,
}: {
  taskId: string | null;
  open: boolean;
  onOpenChange: (open: boolean) => void;
}) {
  const queryClient = useQueryClient();
  const [comment, setComment] = useState("");
  const [assigneeId, setAssigneeId] = useState("");
  const [dependsOnTicketId, setDependsOnTicketId] = useState("");

  const { data: ticket, isLoading } = useQuery({
    queryKey: ["ticket", taskId],
    enabled: Boolean(taskId) && open,
    queryFn: () => apiRequest<TicketDetail>(`/api/v1/tickets/${taskId}`),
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
    queryKey: ["assignment-preview", taskId],
    enabled: Boolean(taskId) && open,
    queryFn: () =>
      apiRequest<Array<{ userId: string; name: string; total: number; reason: string }>>(
        `/api/v1/tickets/${taskId}/assignment-preview`,
      ),
  });

  const invalidate = () => {
    queryClient.invalidateQueries({ queryKey: ["ticket", taskId] });
    queryClient.invalidateQueries({ queryKey: ["tickets"] });
  };

  const autoAssign = useMutation({
    mutationFn: () => apiRequest(`/api/v1/tickets/${taskId}/auto-assign`, { method: "POST" }),
    onSuccess: invalidate,
  });

  const assignManual = useMutation({
    mutationFn: () =>
      apiRequest(`/api/v1/tickets/${taskId}/assign`, { method: "POST", body: JSON.stringify({ userId: assigneeId }) }),
    onSuccess: invalidate,
  });

  const addDependency = useMutation({
    mutationFn: () =>
      apiRequest(`/api/v1/tickets/${taskId}/dependencies`, {
        method: "POST",
        body: JSON.stringify({ dependsOnTicketId }),
      }),
    onSuccess: invalidate,
  });

  const addComment = useMutation({
    mutationFn: () =>
      apiRequest(`/api/v1/tickets/${taskId}/comments`, {
        method: "POST",
        body: JSON.stringify({ content: comment }),
      }),
    onSuccess: () => {
      setComment("");
      invalidate();
    },
  });

  return (
    <Sheet open={open} onOpenChange={onOpenChange}>
      <SheetContent className="max-w-xl">
        {isLoading || !ticket ? (
          <div className="space-y-4 p-6">
            <Skeleton className="h-8 w-3/4" />
            <Skeleton className="h-4 w-1/2" />
            <Skeleton className="h-32 w-full" />
          </div>
        ) : (
          <>
            <SheetHeader>
              <h2 className="pr-8 text-lg font-semibold text-foreground">{ticket.title}</h2>
              <div className="flex flex-wrap items-center gap-2">
                <StatusBadge status={ticket.status} />
                <PriorityBadge priority={ticket.priority} />
                <StoryPointsChip points={ticket.storyPoints} />
              </div>
              <Button size="sm" variant="outline" onClick={() => autoAssign.mutate()} disabled={autoAssign.isPending}>
                Auto Assign
              </Button>
            </SheetHeader>

            <SheetBody>
              <Tabs defaultValue="details">
                <TabsList>
                  <TabsTrigger value="details">Details</TabsTrigger>
                  <TabsTrigger value="comments">Comments</TabsTrigger>
                  <TabsTrigger value="activity">Activity</TabsTrigger>
                </TabsList>

                <TabsContent value="details" className="space-y-4 pt-4">
                  <section>
                    <h3 className="mb-2 text-sm font-semibold">Description</h3>
                    <p className="text-sm text-muted-foreground">{ticket.description}</p>
                  </section>

                  <section>
                    <h3 className="mb-2 text-sm font-semibold">Acceptance Criteria / DoD</h3>
                    <ul className="list-disc space-y-1 pl-5 text-sm text-muted-foreground">
                      {ticket.acceptanceCriteria.map((item) => (
                        <li key={item.id}>
                          <span className="font-medium text-foreground">{item.kind}:</span> {item.text}
                        </li>
                      ))}
                    </ul>
                  </section>

                  <section className="rounded-lg border p-3">
                    <h3 className="mb-2 text-sm font-semibold">Assignee</h3>
                    <p className="text-sm text-muted-foreground">{ticket.assigneeName ?? "Unassigned"}</p>
                    <div className="mt-2 flex gap-2">
                      <select
                        value={assigneeId}
                        onChange={(e) => setAssigneeId(e.target.value)}
                        className="flex-1 rounded-md border bg-background px-2 py-1.5 text-sm"
                      >
                        <option value="">Select user</option>
                        {users.map((u) => (
                          <option key={u.id} value={u.id}>
                            {u.name}
                          </option>
                        ))}
                      </select>
                      <Button size="sm" onClick={() => assignManual.mutate()} disabled={!assigneeId}>
                        Assign
                      </Button>
                    </div>
                  </section>

                  <section className="rounded-lg border p-3">
                    <h3 className="mb-2 text-sm font-semibold">Dependencies</h3>
                    <ul className="space-y-1 text-sm">
                      {ticket.dependencies.map((dep) => (
                        <li key={dep.dependencyId}>
                          {dep.title} — <span className="text-muted-foreground">{dep.status}</span>
                        </li>
                      ))}
                    </ul>
                    <div className="mt-2 flex gap-2">
                      <select
                        value={dependsOnTicketId}
                        onChange={(e) => setDependsOnTicketId(e.target.value)}
                        className="flex-1 rounded-md border bg-background px-2 py-1.5 text-sm"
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
                      <Button size="sm" onClick={() => addDependency.mutate()} disabled={!dependsOnTicketId}>
                        Add
                      </Button>
                    </div>
                  </section>

                  <section className="rounded-lg border p-3">
                    <h3 className="mb-2 text-sm font-semibold">Assignment Preview</h3>
                    <ul className="space-y-2 text-sm">
                      {assignmentPreview.map((c) => (
                        <li key={c.userId} className="rounded border p-2">
                          <p className="font-medium">
                            {c.name} — {c.total.toFixed(2)}
                          </p>
                          <p className="text-muted-foreground">{c.reason}</p>
                        </li>
                      ))}
                    </ul>
                  </section>
                </TabsContent>

                <TabsContent value="comments" className="space-y-3 pt-4">
                  <div className="flex gap-2">
                    <Input value={comment} onChange={(e) => setComment(e.target.value)} placeholder="Write a comment..." />
                    <Button onClick={() => addComment.mutate()} disabled={!comment.trim()}>
                      Add
                    </Button>
                  </div>
                  <ul className="space-y-2 text-sm">
                    {ticket.comments.map((c) => (
                      <li key={c.id} className="rounded-lg border p-3">
                        <p className="font-medium">{c.userName}</p>
                        <p className="text-muted-foreground">{c.content}</p>
                      </li>
                    ))}
                  </ul>
                </TabsContent>

                <TabsContent value="activity" className="space-y-2 pt-4">
                  {ticket.activities.map((a) => (
                    <div key={a.id} className="rounded-lg border p-3 text-sm">
                      <p>{a.description}</p>
                      {a.userName ? <p className="text-xs text-muted-foreground">{a.userName}</p> : null}
                    </div>
                  ))}
                </TabsContent>
              </Tabs>
            </SheetBody>
          </>
        )}
      </SheetContent>
    </Sheet>
  );
}
