import type {
    Attribute,
    AttributeListResponse,
    AttributeQueryResponse,
    UpdateAttributeRequest
} from '../types'
import { authBody, get, post } from './client'

export function getAttributeList() {
    return get<AttributeListResponse>('/api/attribute/list')
}

export function queryAttributes(query: string) {
    return post<AttributeQueryResponse>('/api/attribute/query', { query })
}

/** Leave id empty to let the server make one. */
export function createAttribute(attribute: Attribute) {
    return post<Attribute>('/api/attribute/create', { ...authBody(), attribute })
}

export function updateAttribute(id: string, attribute: UpdateAttributeRequest['attribute']) {
    return post<Attribute>('/api/attribute/update', { ...authBody(), id, attribute })
}

export function deleteAttribute(id: string) {
    return post<Attribute>('/api/attribute/delete', { ...authBody(), id })
}
