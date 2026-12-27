import type {
    AuthResponse,
    CredentialsRequest,
    IsAdminResponse,
    PasswordResetResponse,
    ValidateTokenResponse
} from '../types'
import { authBody, post } from './client'

export function login(credentials: CredentialsRequest) {
    return post<AuthResponse>('/api/user/login', credentials)
}

export function createUser(credentials: CredentialsRequest) {
    return post<AuthResponse>('/api/user/create', credentials)
}

export function validateToken() {
    return post<ValidateTokenResponse>('/api/user/validateToken', authBody())
}

export function checkIsAdmin() {
    return post<IsAdminResponse>('/api/user/isAdmin', authBody())
}

export function requestPasswordReset(mail: string) {
    return post<PasswordResetResponse>('/api/user/passwordReset', { mail })
}