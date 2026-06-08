import { cn } from "@/lib/cn";

export function StoryPointsChip({ points, className }: { points: number; className?: string }) {
  return (
    <span className={cn("inline-flex h-6 min-w-6 items-center justify-center rounded bg-muted px-1.5 text-xs font-medium text-muted-foreground", className)}>
      {points}
    </span>
  );
}
