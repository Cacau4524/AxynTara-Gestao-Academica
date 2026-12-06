import { request } from "./client";
import type { AuditEntry } from "./contracts";

export const getRecentAuditEntries = (take = 100) =>
  request<AuditEntry[]>(`/audit?take=${take}`);
