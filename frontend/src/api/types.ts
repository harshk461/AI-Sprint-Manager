export type Role = "Admin" | "TeamMember";

export interface ApiEnvelope<T> {
  success: boolean;
  message?: string;
  data?: T;
  errors?: string[];
}

export interface AuthUser {
  id: string;
  name: string;
  email: string;
  role: Role;
  bandLevel: string;
  capacityPerSprint: number;
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
  user: AuthUser;
}

export interface Project {
  id: string;
  name: string;
  description: string;
  status: string;
  createdAt: string;
  requirementCount: number;
  ticketCount: number;
}

export interface Requirement {
  id: string;
  projectId: string;
  title: string;
  description: string;
  createdBy: string;
  createdByName?: string;
  createdAt: string;
  ticketCount: number;
}

export interface TicketSummary {
  id: string;
  projectId: string;
  requirementId?: string;
  sprintId?: string;
  title: string;
  storyPoints: number;
  priority: string;
  status: string;
  assignedTo?: string;
  assigneeName?: string;
  dueDate?: string;
  requiredSkills: string[];
  hasUnmetDependencies: boolean;
  createdAt: string;
}

export interface TicketDetail extends TicketSummary {
  description: string;
  acceptanceCriteria: { id: string; text: string; kind: string }[];
  dependencies: { dependencyId: string; dependsOnTicketId: string; title: string; status: string }[];
  comments: { id: string; userId: string; userName: string; content: string; createdAt: string }[];
  activities: { id: string; type: string; description: string; userName?: string; createdAt: string }[];
}

export interface Sprint {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  status: string;
  ticketCount: number;
  totalStoryPoints: number;
  completedStoryPoints: number;
}

export interface SprintBoard {
  id: string;
  name: string;
  startDate: string;
  endDate: string;
  status: string;
  progress: {
    totalStoryPoints: number;
    completedStoryPoints: number;
    remainingStoryPoints: number;
    totalTickets: number;
    completedTickets: number;
    completionPercentage: number;
  };
  columns: {
    status: string;
    tickets: TicketSummary[];
  }[];
}

export interface NotificationItem {
  id: string;
  type: string;
  message: string;
  isRead: boolean;
  relatedEntityId?: string;
  createdAt: string;
}

export interface WorkloadDashboard {
  totalMembers: number;
  overloadedCount: number;
  underutilizedCount: number;
  averageUtilization: number;
  members: {
    userId: string;
    name: string;
    bandLevel: string;
    capacityPerSprint: number;
    activeStoryPoints: number;
    activeTicketCount: number;
    utilizationPercentage: number;
    isOverloaded: boolean;
    isUnderutilized: boolean;
  }[];
}
