import * as signalR from "@microsoft/signalr";

import { getAuthHeaders } from "@/lib/api/client";
import { API_BASE_URL } from "@/lib/constants";
import { tokenStorage } from "@/lib/auth/token-storage";
import { useAuthStore } from "@/stores/auth-store";

let connection: signalR.HubConnection | null = null;

function resolveAccessToken(): string {
  return useAuthStore.getState().accessToken ?? tokenStorage.get()?.accessToken ?? "";
}

export async function connectNotificationHub(
  onReceived: (payload: unknown) => void,
): Promise<signalR.HubConnection> {
  if (connection?.state === signalR.HubConnectionState.Connected) {
    return connection;
  }

  connection = new signalR.HubConnectionBuilder()
    .withUrl(`${API_BASE_URL}/hubs/notifications`, {
      accessTokenFactory: () => resolveAccessToken(),
      headers: getAuthHeaders(),
    })
    .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
    .configureLogging(signalR.LogLevel.Warning)
    .build();

  connection.on("ReceiveNotification", onReceived);
  connection.onreconnected(() => undefined);

  await connection.start();
  return connection;
}

export async function disconnectNotificationHub(): Promise<void> {
  if (connection) {
    await connection.stop();
    connection = null;
  }
}
