import { cn } from "@/lib/cn";

export function DataTable({ className, children }: { className?: string; children: React.ReactNode }) {
  return (
    <div className={cn("overflow-hidden rounded-lg border bg-card shadow-card", className)}>
      <div className="overflow-x-auto">
        <table className="w-full text-left text-sm">{children}</table>
      </div>
    </div>
  );
}

export function DataTableHead({ children }: { children: React.ReactNode }) {
  return <thead className="sticky top-0 border-b bg-muted/50 text-xs font-medium uppercase tracking-wide text-muted-foreground">{children}</thead>;
}

export function DataTableBody({ children }: { children: React.ReactNode }) {
  return <tbody className="divide-y">{children}</tbody>;
}

export function DataTableRow({
  children,
  onClick,
  className,
}: {
  children: React.ReactNode;
  onClick?: () => void;
  className?: string;
}) {
  return (
    <tr
      onClick={onClick}
      className={cn("transition-colors hover:bg-accent/50", onClick && "cursor-pointer", className)}
    >
      {children}
    </tr>
  );
}

export function DataTableCell({ children, className }: { children: React.ReactNode; className?: string }) {
  return <td className={cn("px-4 py-2.5", className)}>{children}</td>;
}

export function DataTableHeaderCell({ children, className }: { children: React.ReactNode; className?: string }) {
  return <th className={cn("px-4 py-3", className)}>{children}</th>;
}
