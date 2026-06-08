import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { useState } from "react";
import { apiRequest } from "@/api/client";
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
import { Input } from "@/components/ui/input";

interface UserDto {
  id: string;
  name: string;
  email: string;
  role: string;
  bandLevel: string;
  capacityPerSprint: number;
}

interface Skill {
  id: string;
  name: string;
}

export function UsersPage() {
  const qc = useQueryClient();
  const [name, setName] = useState("");
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("Member123!");
  const [role, setRole] = useState("TeamMember");
  const [bandLevel, setBandLevel] = useState("Mid");
  const [capacityPerSprint, setCapacityPerSprint] = useState(10);
  const [skillId, setSkillId] = useState("");

  const { data: users = [] } = useQuery({ queryKey: ["users"], queryFn: () => apiRequest<UserDto[]>("/api/v1/users") });
  const { data: skills = [] } = useQuery({ queryKey: ["skills"], queryFn: () => apiRequest<Skill[]>("/api/v1/skills") });

  const create = useMutation({
    mutationFn: () =>
      apiRequest("/api/v1/users", {
        method: "POST",
        body: JSON.stringify({
          name,
          email,
          password,
          role,
          bandLevel,
          capacityPerSprint,
          skills: skillId ? [{ skillId, proficiency: "Intermediate" }] : [],
        }),
      }),
    onSuccess: () => {
      setName("");
      setEmail("");
      qc.invalidateQueries({ queryKey: ["users"] });
    },
  });

  return (
    <div>
      <PageHeader title="Users" subtitle="Manage team members and capacities." />
      <div className="mb-4 rounded-lg border bg-card p-4 shadow-card">
        <h2 className="mb-3 text-sm font-medium">Create user</h2>
        <div className="grid grid-cols-1 gap-2 md:grid-cols-3">
          <Input placeholder="Name" value={name} onChange={(e) => setName(e.target.value)} />
          <Input placeholder="Email" value={email} onChange={(e) => setEmail(e.target.value)} />
          <Input placeholder="Password" value={password} onChange={(e) => setPassword(e.target.value)} />
          <select className="rounded-md border bg-card px-3 py-2 text-sm" value={role} onChange={(e) => setRole(e.target.value)}>
            <option>TeamMember</option>
            <option>Admin</option>
          </select>
          <select className="rounded-md border bg-card px-3 py-2 text-sm" value={bandLevel} onChange={(e) => setBandLevel(e.target.value)}>
            <option>Junior</option>
            <option>Mid</option>
            <option>Senior</option>
            <option>Lead</option>
            <option>Principal</option>
          </select>
          <Input
            type="number"
            value={capacityPerSprint}
            onChange={(e) => setCapacityPerSprint(Number(e.target.value))}
          />
          <select className="rounded-md border bg-card px-3 py-2 text-sm md:col-span-2" value={skillId} onChange={(e) => setSkillId(e.target.value)}>
            <option value="">Skill (optional)</option>
            {skills.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </div>
        <Button className="mt-3" onClick={() => create.mutate()}>
          Create
        </Button>
      </div>
      <DataTable>
        <DataTableHead>
          <tr>
            <DataTableHeaderCell>Name</DataTableHeaderCell>
            <DataTableHeaderCell>Email</DataTableHeaderCell>
            <DataTableHeaderCell>Role</DataTableHeaderCell>
            <DataTableHeaderCell>Band</DataTableHeaderCell>
            <DataTableHeaderCell>Capacity</DataTableHeaderCell>
          </tr>
        </DataTableHead>
        <DataTableBody>
          {users.map((u) => (
            <DataTableRow key={u.id}>
              <DataTableCell>{u.name}</DataTableCell>
              <DataTableCell>{u.email}</DataTableCell>
              <DataTableCell>{u.role}</DataTableCell>
              <DataTableCell>{u.bandLevel}</DataTableCell>
              <DataTableCell>{u.capacityPerSprint}</DataTableCell>
            </DataTableRow>
          ))}
        </DataTableBody>
      </DataTable>
    </div>
  );
}
