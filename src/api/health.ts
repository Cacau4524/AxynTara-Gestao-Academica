import { request } from "./client";

export async function checkApiHealth(): Promise<boolean> {
  const response = await request<{ status: string }>("/health");
  return response.status === "healthy";
}
