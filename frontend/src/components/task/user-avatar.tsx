import { Avatar, AvatarFallback } from "@/components/ui/avatar";
import { initials } from "@/lib/ticket-styles";

export function UserAvatar({ name, className }: { name?: string; className?: string }) {
  return (
    <Avatar className={className} title={name}>
      <AvatarFallback>{initials(name)}</AvatarFallback>
    </Avatar>
  );
}
