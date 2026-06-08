import { Badge } from "@/components/ui/badge";
import { getPriorityStyle } from "@/lib/ticket-styles";
import { cn } from "@/lib/cn";

export function PriorityBadge({ priority, className }: { priority: string; className?: string }) {
  const style = getPriorityStyle(priority);
  return <Badge className={cn(style.bg, style.text, className)}>{style.label}</Badge>;
}
