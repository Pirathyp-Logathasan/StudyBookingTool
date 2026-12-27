import { useEffect, useState } from 'react'
import './Browse.css'
import type { Area, Building, Room, TimeValue } from './types'
import { toTimeValue, toTimeInput } from './types'
import { getRooms, getAttributes, queryRooms } from './api/roomApi'
import { getBuildings } from './api/buildingApi'
import { createReservation } from './api/reservationApi'
import { errorMessage } from './api/client'

/** Local date as "YYYY-MM-DD" */
function toDateString(date: Date) {
    return date.toLocaleDateString('no-NB')
}

function maxReservationReach() {
    const date = new Date()
    date.setMonth(date.getMonth() + 3)
    return date
}

type BookingProps = {
    room: Room
    date: string
    startTime: TimeValue
    endTime: TimeValue
    loggedIn: boolean
}

function Book({ room, date, startTime, endTime, loggedIn }: BookingProps) {
    const [message, setMessage] = useState<string | null>(null)
    const [messageClassName, setMessageClassName] = useState<string | null>(null)
    const [saving, setSaving] = useState(false)
    const [booked, setBooked] = useState(false)

    async function confirmReservation() {
        setSaving(true)
        try {
            await createReservation({ roomId: room.id, date, startTime, endTime })
            setBooked(true)
            setMessage("Reservation confirmed!")
            setMessageClassName("alert alert-success")
        } catch (err) {
            setMessage(errorMessage(err))
            setMessageClassName("alert alert-danger")
        } finally {
            setSaving(false)
        }
    }

    return (
        <>
            <div className='alert alert-primary'>
                <p>Reserving room:</p>
                <p>{room.name}</p>
                <p>{date}</p>
                <p>Booking from {toTimeInput(startTime)} to {toTimeInput(endTime)}.</p>
            </div>
            {loggedIn
                ? <button type="button" className="btn btn-primary mb-2" disabled={saving || booked} onClick={confirmReservation}>
                    Confirm Reservation
                </button>
                : <p className='alert alert-warning'>Log in to reserve this room.</p>}
            {message && <p role="alert" className={messageClassName ? messageClassName : ""}>{message}</p>}
        </>
    )
}

type RoomCardProps = {
    room: Room
    building: Building | undefined
    onBook: () => void
}

function RoomCard({ room, building, onBook }: RoomCardProps) {
    return (
        <section className="room-card card">
            <div className='card-body'>
                <h4>{room.name}</h4>
                <div className="row">
                    <div className="col">
                        <p><b>Area:</b> {room.area}</p>
                        <p><b>Building:</b> {building?.name ?? "No assigned building"} </p>
                        <p><b>Floor:</b> {room.floor}</p>
                        <p><b>Room:</b> {room.id}</p>
                    </div>
                    <div className="col">
                        <p>{room.description}</p>
                        <h5>Attributes:</h5>
                        {room.attributes.map((attr) => (
                            <span className='badge badge-pill badge-light m-1' key={attr}>{attr}</span>
                        ))}
                    </div>
                </div>

                <br />
                <button type="button" className="btn btn-primary mt-3" onClick={onBook}>
                    Reserve
                </button>
            </div>
        </section>
    )
}

type SearchAsideProps = {
    date: string
    startTime: TimeValue | null
    endTime: TimeValue | null
    onDateChange: (v: string) => void
    onStartChange: (v: TimeValue | null) => void
    onEndChange: (v: TimeValue | null) => void
    onSearch: (query: string) => void
    areas: Area[]
    area: string
    onAreaChange: (v: string) => void
    buildings: Building[]
    buildingId: string
    onBuildingChange: (v: string) => void
    attributes: string[]
    selectedAttributes: string[]
    onToggleAttribute: (v: string) => void
}

function SearchAside(props: SearchAsideProps) {
    const [text, setText] = useState('')
    // Set once, because new Date() should not run on every render
    const [dateLimits] = useState(() => ({ min: toDateString(new Date()), max: toDateString(maxReservationReach()) }))

    return (
        <div className='room-search card'>
            <div className='card-body'>
                <h1 className='card-title'>Search</h1>
                {/* Room ID search */}
                <form className='form-group mb-2' onSubmit={e => { e.preventDefault(); props.onSearch(text.trim()) }}>
                    <div className="row">
                        <div className="col-7">
                            <input className='form-control' type="search" id="inp-search" aria-label="Search rooms" placeholder='Room id' value={text} onChange={e => setText(e.target.value)} />
                        </div>
                        <div className="col-2">
                            <button type="submit" className='btn btn-primary'>Search</button>
                        </div>
                    </div>
                </form>
                {/* Area */}
                <label htmlFor="inp-area">Select area</label>
                <select className='form-control mb-2' id="inp-area" value={props.area} onChange={e => props.onAreaChange(e.target.value)}>
                    <option value="">All areas</option>
                    {props.areas.map(a => <option key={a.name} value={a.name}>{a.name}</option>)}
                </select>

                {/* Building */}
                <label htmlFor="inp-building">Select building</label>
                <select className='form-control mb-2' id="inp-building" value={props.buildingId} onChange={e => props.onBuildingChange(e.target.value)}>
                    <option value="">All buildings</option>
                    {props.buildings.map(b => <option key={b.id} value={b.id}>{b.name}</option>)}
                </select>

                <h2>Time & Date</h2>
                <p className='mb-2'>Please select date</p>
                <div className='form-group'>
                    {/* Date */}
                    <input type="date" id="inp-date" min={dateLimits.min} max={dateLimits.max} value={props.date} onChange={e => props.onDateChange(e.target.value)} />

                    {/* Time */}
                    <p className='my-2'>Please specify the start and end times for your reservation </p>
                    <input type="time" id="inp-start-time" step={900} value={toTimeInput(props.startTime)} onChange={e => props.onStartChange(toTimeValue(e.target.value))} />
                    <span> - </span>
                    <input type="time" id="inp-end-time" step={900} value={toTimeInput(props.endTime)} onChange={e => props.onEndChange(toTimeValue(e.target.value))} />
                </div>

                {/* Attributes */}
                <section className='attribute-layout'>
                    <h2>Attributes</h2>
                    <p> Check off any equipment you need in the list below: </p>
                    {props.attributes.map(attribute => (
                        <label key={attribute} className='mt-1'>
                            <div className="row">
                                <div className="col-2 mr-3">
                                    <input type="checkbox" checked={props.selectedAttributes.includes(attribute)} onChange={() => props.onToggleAttribute(attribute)} />
                                </div>
                                <div className="col pt-1">
                                    {attribute}
                                </div>
                            </div>
                        </label>
                    ))}
                </section>
            </div>
        </div>
    )
}

function Browse({ loggedIn }: { loggedIn: boolean }) {
    const [selectedRoom, setSelectedRoom] = useState<Room | null>(null)
    const [rooms, setRooms] = useState<Room[]>([])
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)
    const [query, setQuery] = useState('')
    const [areas, setAreas] = useState<Area[]>([{ name: "Pilestredet"}, { name: "Kjeller" }])
    const [buildings, setBuildings] = useState<Building[]>([])
    const [area, setArea] = useState('')
    const [buildingId, setBuildingId] = useState('')
    const [attributes, setAttributes] = useState<string[]>([])
    const [selectedAttributes, setSelectedAttributes] = useState<string[]>([])
    const [date, setDate] = useState('')
    const [startTime, setStartTime] = useState<TimeValue | null>(null)
    const [endTime, setEndTime] = useState<TimeValue | null>(null)

    const rangeValid = date !== '' && startTime !== null && endTime !== null && endTime > startTime

    // Loads filter options once
    useEffect(() => {
        let ignore = false
        Promise.all([getBuildings(), getAttributes()])
            .then(([buildingList, attributeList]) => {
                if (ignore) return
                setBuildings(buildingList)
                setAttributes(attributeList)
            })
            .catch((err) => { if (!ignore) setError(errorMessage(err)) })
        return () => { ignore = true }
    }, [])

    // Loads rooms and areas, and again when the search text changes
    useEffect(() => {
        let ignore = false
        const request = query ? queryRooms(query) : getRooms()
        request
            .then((data) => {
                if (ignore) return
                setRooms(data)
                setError(null)
                const areas: Area[] = Array.from(
                    new Set(data.map((room) => room.area).filter(Boolean)), (name) => ({ name })
                )
                setAreas(areas)
            })
            .catch((err) => { if (!ignore) setError(errorMessage(err)) })
            .finally(() => { if (!ignore) setLoading(false) })
        return () => { ignore = true }
    }, [query])

    const visibleRooms = rooms.filter((room) =>
        (area === '' || room.area === area)
        && (buildingId === '' || room.buildingId === buildingId)
        && selectedAttributes.every((a) => room.attributes.includes(a)))

    function toggleAttribute(attribute: string) {
        setSelectedAttributes((current) => current.includes(attribute)
            ? current.filter((a) => a !== attribute)
            : [...current, attribute])
    }

    return (
        <div className="browse-layout">
            <aside className="SearchAside">
                <SearchAside
                    date={date} startTime={startTime} endTime={endTime} areas={areas} area={area} onAreaChange={setArea}
                    onDateChange={setDate} onStartChange={setStartTime} onEndChange={setEndTime} onSearch={setQuery}
                    buildings={buildings} buildingId={buildingId} onBuildingChange={setBuildingId}
                    attributes={attributes} selectedAttributes={selectedAttributes} onToggleAttribute={toggleAttribute}
                />
            </aside>
            <section className="RoomList">
                {loading && <p>Loading rooms...</p>}
                {error && <p role="alert">{error}</p>}
                {!loading && !error && visibleRooms.length === 0 && <p>No rooms found</p>}
                {visibleRooms.map((room) => (
                    <RoomCard key={room.id} room={room} building={buildings.find((b) => b.id === room.buildingId)} onBook={() => setSelectedRoom(room)} />
                ))}
            </section>
            <aside className="booking-panel">
                <h1> Alerts</h1>
                {!selectedRoom
                    ? <p className='alert alert-secondary'> No current alerts, select a room to book</p>
                    : !rangeValid
                        ? <p className='alert alert-warning'>Pick a date and a valid time range first</p>
                        // A new key resets the message when the selection changes
                        : <Book key={`${selectedRoom.id}-${date}-${startTime}-${endTime}`} room={selectedRoom} date={date} startTime={startTime} endTime={endTime} loggedIn={loggedIn} />}
            </aside>
        </div>
    )
}

export default Browse