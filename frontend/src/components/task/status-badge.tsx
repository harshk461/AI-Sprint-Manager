import { Badge } from "@/components/ui/badge";
import { getStatusStyle } from "@/lib/ticket-styles";
import { cn } from "@/lib/cn";

export function StatusBadge({ status, className }: { status: string; className?: string }) {
  const style = getStatusStyle(status);
  return <Badge className={cn(style.bg, style.text, className)}>{style.label}</Badge>;
}
