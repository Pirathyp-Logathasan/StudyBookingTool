import { useEffect, useState, type SubmitEvent } from 'react'
import type { Attribute, Building, Reservation, Room } from './types'
import { toTimeInput, toTimeValue } from './types'
import { createRoom, deleteRoom, getRooms, updateRoom } from './api/roomApi'
import { createBuilding, deleteBuilding, getBuildings, updateBuilding } from './api/buildingApi'
import { createReservation, deleteReservation, getAllReservations, updateReservation } from './api/reservationApi'
import { createAttribute, deleteAttribute, getAttributeList, updateAttribute } from './api/attributeApi'
import { errorMessage } from './api/client'
import "./Admin.css"

type AdminData = {
    rooms: Room[]
    buildings: Building[]
    reservations: Reservation[]
    attributes: Attribute[]
}

/** Runs a change and reloads the data. Resolves to true on success. */
type Run = (action: () => Promise<unknown>) => Promise<boolean>

type SectionProps = {
    data: AdminData
    run: Run
}

function field(form: FormData, name: string) {
    return String(form.get(name) ?? "").trim()
}

function ReservationAdminCard({ data, run }: SectionProps) {
    const [editing, setEditing] = useState<Reservation | null>(null)

    async function save(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault()
        const element = event.currentTarget
        const form = new FormData(element)
        const input = {
            roomId: field(form, "roomId"),
            date: field(form, "date"),
            startTime: toTimeValue(field(form, "startTime")) ?? 0,
            endTime: toTimeValue(field(form, "endTime")) ?? 0
        }
        const saved = await run(() => editing
            ? updateReservation(editing.id, input)
            : createReservation(input, field(form, "mail") || undefined))
        if (saved) {
            element.reset()
            setEditing(null)
        }
    }
    // setEditing(true)
    return (
            <section className="admin-card card">
                <h2>{editing ? "Edit reservation" : "Add reservation"}</h2>
                {/* A new key refills the default values when another item is edited */}
                <form key={editing?.id ?? "new"} onSubmit={save}>
                    {/* Room id and Date */}
                    <div className="form-controll">
                        <div className="col">
                            <label>Room ID:<br></br>
                                <select className='form-control' name="roomId" defaultValue={editing?.roomId} required>
                                    {data.rooms.map((r) => <option key={r.id} value={r.id}>{r.name}</option>)}
                                </select>
                            </label>
                        </div>
                        <div className="col">
                            <label>Date <br></br>
                                <input className='form-control' type="date" name="date" defaultValue={editing?.date} required />
                            </label>
                        </div>
                    </div>
                    {/* Start and End time */}
                    <div className="row">
                        <div className="col">
                            <label>Start <br />
                                <input className='form-control' type="time" name="startTime" defaultValue={toTimeInput(editing?.startTime ?? null)} required /></label>
                        </div>
                        <div className="col">
                            <label>End <br />
                                <input className='form-control' type="time" name="endTime" defaultValue={toTimeInput(editing?.endTime ?? null)} required /></label>
                        </div>
                    </div>
                    {!editing && <label>User mail (empty = yourself) <br />
                        <input type="email" name="mail" placeholder='Your mail currently' /></label>}

                    <div className="row">
                        <div className="col">
                            <button className='btn btn-success' type="submit">{editing ? "Save" : "Add"}</button>
                        </div>
                        <div className="col">
                            {editing && <button className='btn btn-secondary' type="button" onClick={() => setEditing(null)}>Cancel</button>}
                        </div>
                    </div>
                </form>
                <ul className='admin'>
                    {data.reservations.map((r) => (
                        <li className='admin' key={r.id}>
                            {r.mail}: {r.roomId}, {r.date}, {toTimeInput(r.startTime)} - {toTimeInput(r.endTime)}{' '}
                            <div className="action-btns">
                                <button className='btn btn-primary' type="button" onClick={() => setEditing(r)}>Edit <i className="fa-solid fa-pen-to-square"></i></button>
                                <button className='btn btn-danger' type="button" onClick={() => { if (window.confirm("Delete this reservation?")) run(() => deleteReservation(r.id)) }}>Delete <i className="fa-solid fa-xmark"></i></button>
                            </div>
                        </li>
                    ))}
                </ul>
            </section>
    )
}

function RoomAdminCard({ data, run }: SectionProps) {
    const [editing, setEditing] = useState<Room | null>(null)

    async function save(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault()
        const element = event.currentTarget
        const form = new FormData(element)
        const changes = {
            name: field(form, "name"),
            description: field(form, "description"),
            floor: field(form, "floor"),
            area: field(form, "area"),
            buildingId: field(form, "buildingId"),
            // One value per checked box
            attributes: form.getAll("attributes").map(String)
        }
        const saved = await run(() => editing
            ? updateRoom(editing.id, changes)
            : createRoom({ id: field(form, "id"), ...changes }))
        if (saved) {
            element.reset()
            setEditing(null)
        }
    }

    return (
        <section className='admin-card card'>
                <h2>{editing ? `Edit room ${editing.id}` : "Add room"}</h2>
                <form key={editing?.id ?? "new"} onSubmit={save}>
                    {!editing && <label>Room ID <input name="id" required /></label>}
                    <label>Name <input name="name" defaultValue={editing?.name} required /></label>
                    <label>Description <input name="description" defaultValue={editing?.description} /></label>
                    <label>Floor <input name="floor" defaultValue={editing?.floor} required /></label>
                    <label>Area <input name="area" defaultValue={editing?.area} /></label>
                    <label>Building
                        <select name="buildingId" defaultValue={editing?.buildingId} required>
                            {data.buildings.map((b) => <option key={b.id} value={b.id}>{b.name}</option>)}
                        </select>
                    </label>
                    <div>
                        <p>Attributes</p>
                        {data.attributes.length === 0 && <p>No attributes...</p>}
                        {data.attributes.map((a) => (
                            <label key={a.id}>
                                <input
                                    type="checkbox"
                                    name="attributes"
                                    value={a.description}
                                    defaultChecked={editing?.attributes.includes(a.description)}
                                /> {a.description}
                            </label>
                        ))}
                    </div>
                    <button className='btn btn-success' type="submit">{editing ? "Save" : "Add"}</button>
                    {editing && <button className='btn btn-secondary' type="button" onClick={() => setEditing(null)}>Cancel</button>}
                </form>
                <ul className='admin'>
                    {data.rooms.map((r) => (
                        <li className='admin' key={r.id}>
                            {r.id}: {r.name}{' '}
                            <div className='action-btns'>
                                <button className='btn btn-primary' type="button" onClick={() => setEditing(r)}>Edit <i className="fa-solid fa-pen-to-square"></i></button>
                                <button className='btn btn-danger' type="button" onClick={() => { if (window.confirm("Delete this room and its reservations?")) run(() => deleteRoom(r.id)) }}>Delete <i className="fa-solid fa-xmark"></i></button>
                            </div>
                        </li>
                    ))}
                </ul>
        </section>
    )
}

function BuildingAdminCard({ data, run }: SectionProps) {
    const [editing, setEditing] = useState<Building | null>(null)

    async function save(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault()
        const element = event.currentTarget
        const form = new FormData(element)
        const input = { name: field(form, "name"), address: field(form, "address") }
        const saved = await run(() => editing ? updateBuilding(editing.id, input) : createBuilding(input))
        if (saved) {
            element.reset()
            setEditing(null)
        }
    }

    return (
        <section className='admin-card card'>
                <h2>{editing ? "Edit building" : "Add building"}</h2>
                <form key={editing?.id ?? "new"} onSubmit={save}>
                    <label>Name <input name="name" defaultValue={editing?.name} required /></label>
                    <label>Address <input name="address" defaultValue={editing?.address} /></label>
                    <button className='btn btn-success' type="submit">{editing ? "Save" : "Add"}</button>
                    {editing && <button className='btn btn-secondary' type="button" onClick={() => setEditing(null)}>Cancel</button>}
                </form>
                <ul className='admin'>
                    {data.buildings.map((b) => (
                        <li className='admin' key={b.id}>
                            {b.name} {b.address}{' '}
                            <div className='action-btns'>
                                <button className='btn btn-primary' type="button" onClick={() => setEditing(b)}>Edit <i className="fa-solid fa-pen-to-square"></i></button>
                                <button className='btn btn-danger' type="button" onClick={() => { if (window.confirm("Delete this building?")) run(() => deleteBuilding(b.id)) }}>Delete<i className="fa-solid fa-xmark"></i></button>
                            </div>
                        </li>
                    ))}
                </ul>
        </section>
    )
}

function AttributeAdminCard({ data, run }: SectionProps) {
    const [editing, setEditing] = useState<Attribute | null>(null)

    async function save(event: SubmitEvent<HTMLFormElement>) {
        event.preventDefault()
        const element = event.currentTarget
        const form = new FormData(element)
        const description = field(form, "description")
        const saved = await run(() => editing
            ? updateAttribute(editing.id, { description })
            : createAttribute({ id: field(form, "id"), description }))
        if (saved) {
            element.reset()
            setEditing(null)
        }
    }
    return (
        <section className='admin-card card'>
                <h2>{editing ? `Edit attribute ${editing.description}` : "Add attribute"}</h2>
                <form key={editing?.id ?? "new"} onSubmit={save}>
                    {!editing && <label>Attribute ID (empty = generated) <input name="id" /></label>}
                    <label>Description <input name="description" defaultValue={editing?.description} required /></label>
                    <button className='btn btn-success' type="submit">{editing ? "Save" : "Add"}</button>
                    {editing && <button className='btn btn-secondary' type="button" onClick={() => setEditing(null)}>Cancel</button>}
                </form>
                <ul className='admin'>
                    {data.attributes.map((a) => (
                        <li className='admin' key={a.id}>
                            {a.description}{' '}
                            <div className='action-btns'>
                                <button className='btn btn-primary' type="button" onClick={() => setEditing(a)}>Edit <i className="fa-solid fa-pen-to-square"></i></button>
                                <button className='btn btn-danger' type="button" onClick={() => { if (window.confirm("Delete this attribute? It is also removed from every room.")) run(() => deleteAttribute(a.id)) }}>Delete<i className="fa-solid fa-xmark"></i></button>
                            </div>
                        </li>
                    ))}
                </ul>
        </section>
    )
}


function Admin() {
    const [data, setData] = useState<AdminData>({ rooms: [], buildings: [], reservations: [], attributes: [] })
    const [message, setMessage] = useState<string | null>(null)
    const [messageClassName, setMessageClassName] = useState<string | null>(null)
    const [version, setVersion] = useState(0)

    useEffect(() => {
        let ignore = false
        Promise.all([getRooms(), getBuildings(), getAllReservations(), getAttributeList()])
            .then(([rooms, buildings, reservations, attributes]) => {
                if (!ignore) setData({ rooms, buildings, reservations, attributes })
            })
            .catch((err) => { if (!ignore) setMessage(errorMessage(err)) })
        return () => { ignore = true }
    }, [version])

    const run: Run = async (action) => {
        try {
            await action()
            setMessage("Saved.")
            setMessageClassName("alert alert-success")
            setVersion((v) => v + 1)
            return true
        } catch (err) {
            setMessage(errorMessage(err))
            setMessageClassName("alert alert-danger")
            return false
        }
    }

    return (
        <>
        <section className="admin-layout">
                <h1 className='my-3'>Admin</h1>
                <div className="global-message">
                    {message && <p role="alert" className= {messageClassName? messageClassName : ""}>{message}</p>}
                </div>
                <ReservationAdminCard data={data} run={run} />
                <RoomAdminCard data={data} run={run} />
                <BuildingAdminCard data={data} run={run} />
                <AttributeAdminCard data={data} run={run} />
            </section>
        </>
    )
}


export default Admin