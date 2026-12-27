import type { Building, BuildingListResponse } from '../types'
import { authBody, get, post } from './client'

export function getBuildings() {
    return get<BuildingListResponse>('/api/building/list')
}

export function createBuilding(building: Omit<Building, 'id'>) {
    return post<Building>('/api/building/create', { ...authBody(), building })
}

export function updateBuilding(id: string, building: Partial<Omit<Building, 'id'>>) {
    return post<Building>('/api/building/update', { ...authBody(), id, building })
}

export function deleteBuilding(id: string) {
    return post<void>('/api/building/delete', { ...authBody(), id })
}