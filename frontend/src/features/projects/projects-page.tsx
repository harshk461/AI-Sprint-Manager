import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { FolderKanban } from "lucide-react";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { Project } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { Input } from "@/components/ui/input";
import { Skeleton } from "@/components/ui/skeleton";
import { useProject } from "@/features/projects/project-context";
import { cn } from "@/lib/cn";

export function ProjectsPage() {
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const { selectedProjectId, setSelectedProjectId } = useProject();
  const [name, setName] = useState("");
  const [description, setDescription] = useState("");

  const { data: projects = [], isLoading } = useQuery({
    queryKey: ["projects"],
    queryFn: () => apiRequest<Project[]>("/api/v1/projects"),
  });

  const createProject = useMutation({
    mutationFn: () =>
      apiRequest<Project>("/api/v1/projects", {
        method: "POST",
        body: JSON.stringify({ name, description }),
      }),
    onSuccess: (project) => {
      setName("");
      setDescription("");
      queryClient.invalidateQueries({ queryKey: ["projects"] });
      setSelectedProjectId(project.id);
      navigate(`/projects/${project.id}/tasks`);
    },
  });

  return (
    <div>
      <PageHeader title="Spaces" subtitle="Create and manage engineering projects." />

      <div className="mb-6 rounded-lg border bg-card p-4 shadow-card">
        <h2 className="mb-3 text-sm font-medium text-foreground">Create project</h2>
        <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
          <Input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
          <Input
            className="md:col-span-2"
            placeholder="Description"
            value={description}
            onChange={(e) => setDescription(e.target.value)}
          />
        </div>
        <Button
          className="mt-3"
          onClick={() => createProject.mutate()}
          disabled={!name.trim() || createProject.isPending}
        >
          {createProject.isPending ? "Creating..." : "Create project"}
        </Button>
      </div>

      {isLoading ? (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
          {Array.from({ length: 6 }).map((_, i) => (
            <Skeleton key={i} className="h-32 w-full" />
          ))}
        </div>
      ) : projects.length === 0 ? (
        <EmptyState
          icon={<FolderKanban className="h-8 w-8" />}
          title="No projects yet"
          description="Create your first project to start planning sprints and tasks."
        />
      ) : (
        <div className="grid grid-cols-1 gap-4 md:grid-cols-2 lg:grid-cols-3">
          {projects.map((project) => (
            <button
              key={project.id}
              type="button"
              onClick={() => {
                setSelectedProjectId(project.id);
                navigate(`/projects/${project.id}/tasks`);
              }}
              className={cn(
                "rounded-lg border bg-card p-4 text-left shadow-card transition hover:border-primary/40 hover:shadow-md",
                selectedProjectId === project.id && "border-primary ring-1 ring-primary/20",
              )}
            >
              <div className="mb-3 flex items-start justify-between">
                <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-accent text-primary">
                  <FolderKanban className="h-5 w-5" />
                </div>
                <span
                  className={cn(
                    "h-2 w-2 rounded-full",
                    project.status === "Active" ? "bg-emerald-500" : "bg-muted-foreground",
                  )}
                />
              </div>
              <h3 className="font-semibold text-foreground">{project.name}</h3>
              <p className="mt-1 line-clamp-2 text-sm text-muted-foreground">{project.description}</p>
              <div className="mt-3 flex gap-4 text-xs text-muted-foreground">
                <span>{project.requirementCount} requirements</span>
                <span>{project.ticketCount} tasks</span>
              </div>
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
