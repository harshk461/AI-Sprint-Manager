import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { apiRequest } from "@/api/client";
import { PageHeader } from "@/components/layout/page-header";
import { Button } from "@/components/ui/button";
import { EmptyState } from "@/components/ui/empty-state";
import { Input } from "@/components/ui/input";

interface Skill {
  id: string;
  name: string;
}

export function SkillsPage() {
  const qc = useQueryClient();
  const [name, setName] = useState("");

  const { data: skills = [] } = useQuery({ queryKey: ["skills"], queryFn: () => apiRequest<Skill[]>("/api/v1/skills") });
  const create = useMutation({
    mutationFn: () => apiRequest("/api/v1/skills", { method: "POST", body: JSON.stringify({ name }) }),
    onSuccess: () => {
      setName("");
      qc.invalidateQueries({ queryKey: ["skills"] });
    },
  });

  return (
    <div>
      <PageHeader title="Skills" subtitle="Skill dictionary used by the assignment engine." />
      <div className="mb-4 rounded-lg border bg-card p-4 shadow-card">
        <div className="flex gap-2">
          <Input value={name} onChange={(e) => setName(e.target.value)} placeholder="Skill name" />
          <Button onClick={() => create.mutate()}>Add skill</Button>
        </div>
      </div>
      {skills.length === 0 ? (
        <EmptyState title="No skills" description="Add skills to power the assignment engine." />
      ) : (
        <ul className="grid grid-cols-2 gap-2 text-sm md:grid-cols-4">
          {skills.map((s) => (
            <li key={s.id} className="rounded-lg border bg-card px-3 py-2 shadow-card">
              {s.name}
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
