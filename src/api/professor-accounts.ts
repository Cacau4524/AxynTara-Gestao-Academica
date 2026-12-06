import { jsonBody, request } from "./client";
import type { AccountResponse, ProfessorAccount } from "./contracts";

export const getProfessorAccounts = () => request<ProfessorAccount[]>("/auth/professor-accounts");

export const createProfessorAccount = (value: { professorId: number; email: string; password: string }) =>
  request<AccountResponse>("/auth/professor-accounts", { method: "POST", body: jsonBody(value) });

export const resetProfessorPassword = (accountId: number, newPassword: string) =>
  request<ProfessorAccount>(`/auth/professor-accounts/${accountId}/password`, {
    method: "PUT",
    body: jsonBody({ newPassword }),
  });

export const setProfessorAccountStatus = (accountId: number, isActive: boolean) =>
  request<ProfessorAccount>(`/auth/professor-accounts/${accountId}/status`, {
    method: "PUT",
    body: jsonBody({ isActive }),
  });
