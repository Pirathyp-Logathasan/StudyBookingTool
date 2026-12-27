import type {
    CreateReservationResponse, 
    Reservation, 
    ReservationInput,
    ReservationListAllResponse, 
    ReservationListResponse
} from '../types'
import { authBody, post } from './client'

export function getMyReservations() {
    return post<ReservationListResponse>('/api/reservation/list', authBody())
}

export function getAllReservations() {
    return post<ReservationListAllResponse>('/api/reservation/listAll', authBody())
}

export function createReservation(reservation: ReservationInput, mail?: string) {
    return post<CreateReservationResponse>('/api/reservation/create', { ...authBody(), ...reservation, mail })
}

export function updateReservation(id: string, reservation: Partial<ReservationInput>) {
    return post<Reservation>('/api/reservation/update', { ...authBody(), id, reservation })
}

export function deleteReservation(id: string) {
    return post<void>('/api/reservation/delete', { ...authBody(), id })
}