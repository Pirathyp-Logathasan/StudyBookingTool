import type { 
    Room,
    RoomAttributesResponse,
    RoomListResponse,
    RoomQueryResponse,
    UpdateRoomRequest
} from '../types'
import { authBody, get, post } from './client'

export function getRooms() {
    return get<RoomListResponse>('/api/room/list')
}

export function getAttributes() {
    return get<RoomAttributesResponse>('/api/room/attributes')
}

export function queryRooms(query: string) {
    return post<RoomQueryResponse>('/api/room/query', { query })
}

export function createRoom(room: Room) {
    return post<Room>('/api/room/create', { ...authBody(), room })
}

export function updateRoom(id: string, room: UpdateRoomRequest['room']) {
    return post<Room>('/api/room/update', { ...authBody(), id, room })
}

export function deleteRoom(id: string) {
    return post<void>('/api/room/delete', { ...authBody(), id })
}