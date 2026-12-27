import type { ApiError, AuthRequest, Token } from '../types'

const BASE_URL = import.meta.env.VITE_APIURL

export class ApiRequestError extends Error {
    status: number

    constructor(status: number, message: string) {
        super(message)
        this.status = status
    }
}

/* Token RUD */
export function getToken(): Token {
    return localStorage.getItem("token") ?? ""
}
export function saveToken(token: Token) {
    localStorage.setItem("token", token)
}
export function clearToken() {
    localStorage.removeItem("token")
}

/** The authorization body, as of now just a token */
export function authBody(): AuthRequest {
    return { token: getToken() }
}

export function errorMessage(err: unknown): string {
    return err instanceof Error ? err.message : "Something went wrong."
}
/** Structure: `request\<expected response body\>(endpoint-path, full request)` */
async function request<T>(path: string, init?: RequestInit): Promise<T> {
    let response: Response
    try {
        response = await fetch(`${BASE_URL}${path}`, init)
    } catch (err) {
        console.log(`[ERR] | api/* | Could not reach ${path}`, err)
        throw new ApiRequestError(0, "Could not reach the server.")
    }

    if (!response.ok) {
        const body: Partial<ApiError> = await response.json().catch(() => ({}))
        console.log(`[ERR] | api/* | ${path} -> ${response.status}`, body.reason)
        throw new ApiRequestError(response.status, body.reason ?? `Request failed (${response.status})`)
    }

    // 204 No Content
    if (response.status === 204) return undefined as T
    return await response.json() as T
}

/** Structure: `get\<expected response body\>(endpoint path)` */
export function get<T>(path: string): Promise<T> {
    return request<T>(path)
}

/** Structure: `post\<expected response body\>(endpoint path, request body)` */
export function post<T>(path: string, body: unknown): Promise<T> {
    return request<T>(path, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    })
}