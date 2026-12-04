import { request } from "./client";
import type { DashboardSummary } from "./contracts";

export const getDashboardSummary = () => request<DashboardSummary>("/dashboard/summary");
