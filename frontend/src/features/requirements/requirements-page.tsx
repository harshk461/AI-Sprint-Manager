import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useEffect, useState } from "react";
import { useParams } from "react-router-dom";
import { toast } from "sonner";
import { apiRequest } from "@/api/client";
import type { Requirement } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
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
import { Input } from "@/components/ui/input";
import { Skeleton } from "@/components/ui/skeleton";
import { useProject } from "@/features/projects/project-context";

interface GenerateResult {
  created: number;
  tickets: Array<{ id: string; title: string; storyPoints: number; priority: string; assigneeName?: string }>;
}

export function RequirementsPage() {
  const { projectId } = useParams();
  const { setSelectedProjectId } = useProject();
  const queryClient = useQueryClient();
  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [autoAssign, setAutoAssign] = useState(true);

  useEffect(() => {
    if (projectId) setSelectedProjectId(projectId);
  }, [projectId, setSelectedProjectId]);

  const { data: requirements = [], isLoading } = useQuery({
    queryKey: ["requirements", projectId],
    enabled: Boolean(projectId),
    queryFn: () => apiRequest<Requirement[]>(`/api/v1/requirements?projectId=${projectId}`),
  });

  const createRequirement = useMutation({
    mutationFn: () =>
      apiRequest<{ id: string }>("/api/v1/requirements", {
        method: "POST",
        body: JSON.stringify({ projectId, title, description }),
      }),
    onSuccess: () => {
      setTitle("");
      setDescription("");
      queryClient.invalidateQueries({ queryKey: ["requirements", projectId] });
      toast.success("Requirement created");
    },
  });

  const generateTickets = useMutation({
    mutationFn: (requirementId: string) =>
      apiRequest<GenerateResult>(`/api/v1/requirements/${requirementId}/generate-tickets?autoAssign=${autoAssign ? "true" : "false"}`, {
        method: "POST",
      }),
    onSuccess: (data) => {
      queryClient.invalidateQueries({ queryKey: ["tickets"] });
      toast.success(`Generated ${data.created} tickets`);
    },
  });

  return (
    <div>
      <PageHeader title="Requirements" subtitle="Capture high-level requirements and generate AI tickets." />

      <div className="mb-6 rounded-lg border bg-card p-4 shadow-card">
        <h2 className="mb-3 text-sm font-medium">Create requirement</h2>
        <div className="space-y-2">
          <Input placeholder="Title" value={title} onChange={(e) => setTitle(e.target.value)} />
          <textarea
            className="w-full rounded-md border border-input bg-card px-3 py-2 text-sm"
            placeholder="High-level requirement description"
            rows={4}
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
        </div>
        <Button
          className="mt-3"
          onClick={() => createRequirement.mutate()}
          disabled={!title.trim() || !description.trim() || createRequirement.isPending}
        >
          {createRequirement.isPending ? "Creating..." : "Create requirement"}
        </Button>
      </div>

      {isLoading ? (
        <div className="space-y-2">
          {Array.from({ length: 4 }).map((_, i) => (
            <Skeleton key={i} className="h-12 w-full" />
          ))}
        </div>
      ) : requirements.length === 0 ? (
        <EmptyState title="No requirements" description="Add a requirement to generate AI-powered tickets." />
      ) : (
        <DataTable>
          <DataTableHead>
            <tr>
              <DataTableHeaderCell>Title</DataTableHeaderCell>
              <DataTableHeaderCell>Created by</DataTableHeaderCell>
              <DataTableHeaderCell>Tickets</DataTableHeaderCell>
              <DataTableHeaderCell>Actions</DataTableHeaderCell>
            </tr>
          </DataTableHead>
          <DataTableBody>
            {requirements.map((r) => (
              <DataTableRow key={r.id}>
                <DataTableCell>
                  <p className="font-medium text-foreground">{r.title}</p>
                  <p className="text-muted-foreground">{r.description}</p>
                </DataTableCell>
                <DataTableCell>{r.createdByName ?? "—"}</DataTableCell>
                <DataTableCell>{r.ticketCount}</DataTableCell>
                <DataTableCell>
                  <label className="mr-2 text-xs text-muted-foreground">
                    <input
                      type="checkbox"
                      checked={autoAssign}
                      onChange={(e) => setAutoAssign(e.target.checked)}
                      className="mr-1"
                    />
                    Auto-assign
                  </label>
                  <Button
                    size="sm"
                    variant="secondary"
                    onClick={() => generateTickets.mutate(r.id)}
                    disabled={generateTickets.isPending}
                  >
                    Generate tickets
                  </Button>
                </DataTableCell>
              </DataTableRow>
            ))}
          </DataTableBody>
        </DataTable>
      )}
    </div>
  );
}
