import createClient, { type Middleware } from "openapi-fetch";
import type { paths } from "./schema";

export const api = createClient<paths>({ baseUrl: "http://localhost:5000" });

// Similar to a DelegatingHandler
const auth: Middleware = {
  async onRequest({ request }) {

    const token = getToken();

    if (token) {
      request.headers.set("Authorization", `Bearer ${token}`);
    }
    return request;
  },
};

function getToken(): string | null {
  return null;
}

api.use(auth);