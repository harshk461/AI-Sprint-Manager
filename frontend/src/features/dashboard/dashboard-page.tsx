import { useQuery } from "@tanstack/react-query";
import { Bar, BarChart, CartesianGrid, ResponsiveContainer, Tooltip, XAxis, YAxis } from "recharts";
import { apiRequest } from "@/api/client";
import type { WorkloadDashboard } from "@/api/types";
import { PageHeader } from "@/components/layout/page-header";
import {
  DataTable,
  DataTableBody,
  DataTableCell,
  DataTableHead,
  DataTableHeaderCell,
  DataTableRow,
} from "@/components/ui/data-table";
import { Skeleton } from "@/components/ui/skeleton";
import { StatCard } from "@/components/ui/stat-card";

export function DashboardPage() {
  const { data, isLoading } = useQuery({
    queryKey: ["dashboard", "workload"],
    queryFn: () => apiRequest<WorkloadDashboard>("/api/v1/dashboard/workload"),
  });

  if (isLoading || !data) {
    return (
      <div className="space-y-4">
        <Skeleton className="h-8 w-48" />
        <div className="grid grid-cols-1 gap-3 md:grid-cols-4">
          {Array.from({ length: 4 }).map((_, i) => (
            <Skeleton key={i} className="h-24 w-full" />
          ))}
        </div>
      </div>
    );
  }

  return (
    <div>
      <PageHeader title="Workload" subtitle="Team capacity and utilization overview." />

      <div className="mb-4 grid grid-cols-1 gap-3 md:grid-cols-4">
        <StatCard label="Total members" value={data.totalMembers} />
        <StatCard label="Average utilization" value={`${data.averageUtilization}%`} />
        <StatCard label="Overloaded" value={data.overloadedCount} />
        <StatCard label="Underutilized" value={data.underutilizedCount} />
      </div>

      <div className="mb-4 rounded-lg border bg-card p-4 shadow-card">
        <h2 className="mb-3 text-sm font-semibold">Utilization by user</h2>
        <ResponsiveContainer width="100%" height={320}>
          <BarChart data={data.members}>
            <CartesianGrid strokeDasharray="3 3" stroke="hsl(var(--border))" />
            <XAxis dataKey="name" tick={{ fontSize: 12 }} />
            <YAxis tick={{ fontSize: 12 }} />
            <Tooltip />
            <Bar dataKey="utilizationPercentage" fill="hsl(var(--primary))" radius={[4, 4, 0, 0]} />
          </BarChart>
        </ResponsiveContainer>
      </div>

      <DataTable>
        <DataTableHead>
          <tr>
            <DataTableHeaderCell>Name</DataTableHeaderCell>
            <DataTableHeaderCell>Band</DataTableHeaderCell>
            <DataTableHeaderCell>Capacity</DataTableHeaderCell>
            <DataTableHeaderCell>Active SP</DataTableHeaderCell>
            <DataTableHeaderCell>Active tickets</DataTableHeaderCell>
            <DataTableHeaderCell>Utilization</DataTableHeaderCell>
          </tr>
        </DataTableHead>
        <DataTableBody>
          {data.members.map((m) => (
            <DataTableRow key={m.userId}>
              <DataTableCell>{m.name}</DataTableCell>
              <DataTableCell>{m.bandLevel}</DataTableCell>
              <DataTableCell>{m.capacityPerSprint}</DataTableCell>
              <DataTableCell>{m.activeStoryPoints}</DataTableCell>
              <DataTableCell>{m.activeTicketCount}</DataTableCell>
              <DataTableCell>
                <span className={m.isOverloaded ? "font-medium text-destructive" : ""}>{m.utilizationPercentage}%</span>
              </DataTableCell>
            </DataTableRow>
          ))}
        </DataTableBody>
      </DataTable>
    </div>
  );
}
