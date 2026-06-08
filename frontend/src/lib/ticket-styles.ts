export const TICKET_STATUSES = ["Backlog", "Todo", "InProgress", "Review", "Done", "Blocked"] as const;
export type TicketStatus = (typeof TICKET_STATUSES)[number];

export const PRIORITIES = ["Low", "Medium", "High", "Critical"] as const;
export type Priority = (typeof PRIORITIES)[number];

export const statusStyles: Record<string, { label: string; bg: string; text: string; border: string }> = {
  Backlog: { label: "Backlog", bg: "bg-slate-100", text: "text-slate-700", border: "border-l-slate-400" },
  Todo: { label: "To Do", bg: "bg-blue-50", text: "text-blue-700", border: "border-l-blue-500" },
  InProgress: { label: "In Progress", bg: "bg-violet-50", text: "text-violet-700", border: "border-l-violet-500" },
  Review: { label: "Review", bg: "bg-amber-50", text: "text-amber-700", border: "border-l-amber-500" },
  Done: { label: "Done", bg: "bg-emerald-50", text: "text-emerald-700", border: "border-l-emerald-500" },
  Blocked: { label: "Blocked", bg: "bg-red-50", text: "text-red-700", border: "border-l-red-500" },
};

export const priorityStyles: Record<string, { label: string; bg: string; text: string }> = {
  Low: { label: "Low", bg: "bg-slate-100", text: "text-slate-600" },
  Medium: { label: "Medium", bg: "bg-blue-50", text: "text-blue-700" },
  High: { label: "High", bg: "bg-orange-50", text: "text-orange-700" },
  Critical: { label: "Critical", bg: "bg-red-50", text: "text-red-700" },
};

export function getStatusStyle(status: string) {
  return statusStyles[status] ?? statusStyles.Backlog;
}

export function getPriorityStyle(priority: string) {
  return priorityStyles[priority] ?? priorityStyles.Medium;
}

export function initials(name?: string) {
  if (!name) return "?";
  return name
    .split(" ")
    .map((p) => p[0])
    .join("")
    .slice(0, 2)
    .toUpperCase();
}
