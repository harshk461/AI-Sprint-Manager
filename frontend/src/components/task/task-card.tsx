import type { HTMLAttributes } from "react";
import type { TicketSummary } from "@/api/types";
import { PriorityBadge } from "@/components/task/priority-badge";
import { StoryPointsChip } from "@/components/task/story-points-chip";
import { UserAvatar } from "@/components/task/user-avatar";
import { getStatusStyle } from "@/lib/ticket-styles";
import { cn } from "@/lib/cn";

export function TaskCard({
  ticket,
  onClick,
  dragHandleProps,
  isDragging,
}: {
  ticket: TicketSummary;
  onClick?: () => void;
  dragHandleProps?: HTMLAttributes<HTMLDivElement>;
  isDragging?: boolean;
}) {
  const status = getStatusStyle(ticket.status);
  return (
    <div
      role="button"
      tabIndex={0}
      onClick={onClick}
      onKeyDown={(e) => e.key === "Enter" && onClick?.()}
      className={cn(
        "cursor-pointer rounded-md border border-l-4 bg-card p-3 shadow-card transition hover:shadow-md",
        status.border,
        isDragging && "opacity-60",
      )}
      {...dragHandleProps}
    >
      <p className="mb-2 text-sm font-medium text-foreground line-clamp-2">{ticket.title}</p>
      <div className="flex items-center justify-between gap-2">
        <div className="flex items-center gap-2">
          <StoryPointsChip points={ticket.storyPoints} />
          <PriorityBadge priority={ticket.priority} />
        </div>
        <UserAvatar name={ticket.assigneeName} className="h-6 w-6" />
      </div>
    </div>
  );
}
