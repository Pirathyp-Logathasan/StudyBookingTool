// ---------- General ----------

/** Auth token stored in localStorage as "token". */
export type Token = string

/** Date as "YYYY-MM-DD" */
export type DateString = string

/** Time of day as minutes, 1-1440 */
export type TimeValue = number

/** "HH:MM" to TimeValue. If empty -> null */
export function toTimeValue(input: string): TimeValue | null {
    if (!input) return null
    const [h, m] = input.split(':').map(Number)
    return h * 60 + m
}

/** TimeValue to "HH:MM". If null -> empty string */
export function toTimeInput(value: TimeValue | null): string {
    if (value === null) return ''
    return `${String(Math.floor(value / 60)).padStart(2, '0')}:${String(value % 60).padStart(2, '0')}`
}

/** Tagging lable (Idea, removable?)*/
export type Tag = string
export type TagList = Tag[]

// ---------- Main ----------

export type User = {
    mail: string
    isAdmin: boolean
}

export type Building = {
    id: string
    name: string
    address?: string
}

export type Room = {
    id: string
    name: string
    description: string
    floor: string
    area: string
    attributes: string[]
    buildingId: string
}

export type Reservation = {
    id: string
    mail: string
    roomId: string
    date: DateString
    startTime: TimeValue
    endTime: TimeValue
}

export type Attribute = {
    id: string
    description: string
}
export type Area = {
    name: string
}

// ---------- Generic stuff ----------

/** Shape of the error bodies the API returns ({ reason: "..." }). */
export type ApiError = {
    reason: string
}

/** Auth request - send auth token in body */
export type AuthRequest = {
    token: Token
}

// ---------- User Endpoints ----------

/** POST /api/user/login and POST /api/user/create */
export type CredentialsRequest = {
    mail: string
    password: string
}

/** token is null on failure (with a reason). */
export type AuthResponse = {
    token: Token | null
    reason?: string
}

/** POST /api/user/validateToken (body: AuthRequest) */
export type ValidateTokenResponse = {
    valid: boolean
    reason?: string
}

/** POST /api/user/isAdmin (body: AuthRequest) */
export type IsAdminResponse = {
    isAdmin: boolean
    reason?: string
}

/** POST /api/user/passwordReset */
export type PasswordResetRequest = {
    mail: string
}

/** RES -||- */
export type PasswordResetResponse = {
    response: string
}

// ---------- Room Endpoints ----------


/** POST /api/room/query */
export type RoomQueryRequest = {
    query: string
}

/** POST /api/room/query */
export type RoomQueryResponse = RoomListResponse

/** GET /api/room/list */
export type RoomListResponse = Room[]

/** GET /api/room/attributes */
export type RoomAttributesResponse = string[]

/** POST /api/room/create */
export type CreateRoomRequest = AuthRequest & {
    room: Room
}

/** POST /api/room/update */
export type UpdateRoomRequest = AuthRequest & {
    id: string
    room: Partial<Omit<Room, 'id'>>
}

/** POST /api/room/delete */
export type DeleteRoomRequest = AuthRequest & {
    id: string
}

// ---------- Attribute Endpoints ----------

/** POST /api/attribute/query */
export type AttributeQueryRequest = {
    query: string
}

/** POST /api/attribute/query */
export type AttributeQueryResponse = AttributeListResponse

/** GET /api/attribute/list */
export type AttributeListResponse = Attribute[]

/** POST /api/attribute/create */
export type CreateAttributeRequest = AuthRequest & {
    attribute: Attribute
}

/** POST /api/attribute/update */
export type UpdateAttributeRequest = AuthRequest & {
    id: string
    attribute: Partial<Omit<Attribute, 'id'>>
}

/** POST /api/attribute/delete */
export type DeleteAttributeRequest = AuthRequest & {
    id: string
}

// ---------- Building Endpoints ----------

/** GET /api/building/list */
export type BuildingListResponse = Building[]

/** POST /api/building/create */
export type CreateBuildingRequest = AuthRequest & {
    building: Omit<Building, 'id'>
}

/** POST /api/building/update */
export type UpdateBuildingRequest = AuthRequest & {
    id: string
    building: Partial<Omit<Building, 'id'>>
}


/** POST /api/building/delete */
export type DeleteBuildingRequest = AuthRequest & {
    id: string
}

// ---------- Reservation endpoints ----------

/** POST /api/reservation/list (body: AuthRequest) (the caller's own reservations) */
export type ReservationListResponse = Reservation[]

/** POST /api/reservation/listAll */
export type ReservationListAllRequest = AuthRequest

export type ReservationListAllResponse = Reservation[]

/** Fields the client sends to create a reservation (id and mail are set by the server). */
export type ReservationInput = Omit<Reservation, 'id' | 'mail'>

/** POST /api/reservation/create. `mail` lets an admin book for someone else. */
export type CreateReservationRequest = AuthRequest & ReservationInput & {
    mail?: string
}

/** 201 response is the created Reservation. */
export type CreateReservationResponse = Reservation

/** POST /api/reservation/update */
export type UpdateReservationRequest = AuthRequest & {
    id: string
    reservation: Partial<ReservationInput>
}

/** POST /api/reservation/delete */
export type DeleteReservationRequest = AuthRequest & {
    id: string
}
