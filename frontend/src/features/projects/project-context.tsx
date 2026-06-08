/* eslint-disable react-refresh/only-export-components */
import { createContext, useContext, useEffect, useMemo, useState } from "react";
import { useQuery } from "@tanstack/react-query";
import { useNavigate, useParams } from "react-router-dom";
import { apiRequest } from "@/api/client";
import type { Project } from "@/api/types";

const STORAGE_KEY = "aisprint.selectedProjectId";

interface ProjectContextValue {
  projects: Project[];
  selectedProject: Project | null;
  selectedProjectId: string | null;
  setSelectedProjectId: (id: string | null) => void;
  isLoading: boolean;
}

const ProjectContext = createContext<ProjectContextValue | undefined>(undefined);

export function ProjectProvider({ children }: { children: React.ReactNode }) {
  const navigate = useNavigate();
  const params = useParams();
  const routeProjectId = params.projectId ?? null;

  const [selectedProjectId, setSelectedProjectIdState] = useState<string | null>(() => {
    return routeProjectId ?? localStorage.getItem(STORAGE_KEY);
  });

  const { data: projects = [], isLoading } = useQuery({
    queryKey: ["projects"],
    queryFn: () => apiRequest<Project[]>("/api/v1/projects"),
  });

  useEffect(() => {
    if (routeProjectId) {
      setSelectedProjectIdState(routeProjectId);
      localStorage.setItem(STORAGE_KEY, routeProjectId);
    }
  }, [routeProjectId]);

  const setSelectedProjectId = (id: string | null) => {
    setSelectedProjectIdState(id);
    if (id) {
      localStorage.setItem(STORAGE_KEY, id);
    } else {
      localStorage.removeItem(STORAGE_KEY);
    }
  };

  const selectedProject = useMemo(
    () => projects.find((p) => p.id === selectedProjectId) ?? null,
    [projects, selectedProjectId],
  );

  useEffect(() => {
    if (!isLoading && projects.length > 0 && !selectedProjectId) {
      const first = projects[0]!.id;
      setSelectedProjectId(first);
      if (window.location.pathname === "/projects") {
        navigate(`/projects/${first}/tasks`, { replace: true });
      }
    }
  }, [isLoading, projects, selectedProjectId, navigate]);

  const value = useMemo(
    () => ({ projects, selectedProject, selectedProjectId, setSelectedProjectId, isLoading }),
    [projects, selectedProject, selectedProjectId, isLoading],
  );

  return <ProjectContext.Provider value={value}>{children}</ProjectContext.Provider>;
}

export function useProject() {
  const ctx = useContext(ProjectContext);
  if (!ctx) throw new Error("useProject must be used within ProjectProvider");
  return ctx;
}
