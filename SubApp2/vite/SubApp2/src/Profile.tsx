import { useEffect, useState } from 'react'
import type { Reservation, Room } from './types'
import { toTimeInput } from './types'
import { getMyReservations, deleteReservation } from './api/reservationApi'
import { getRooms } from './api/roomApi'
import { errorMessage } from './api/client'
import './Profile.css'

function Profile() {
    const [reservations, setReservations] = useState<Reservation[]>([])
    const [rooms, setRooms] = useState<Room[]>([])
    const [loading, setLoading] = useState(true)
    const [message, setMessage] = useState<string | null>(null)

    useEffect(() => {
        let ignore = false
        Promise.all([getMyReservations(), getRooms()])
            .then(([reservationList, roomList]) => {
                if (ignore) return
                setReservations(reservationList)
                setRooms(roomList)
            })
            .catch((err) => { if (!ignore) setMessage(errorMessage(err)) })
            .finally(() => { if (!ignore) setLoading(false) })
        return () => { ignore = true }
    }, [])

    async function cancelReservation(id: string) {
        if (!window.confirm("Cancel this reservation?")) return
        try {
            await deleteReservation(id)
            setReservations((current) => current.filter((r) => r.id !== id))
            setMessage("Reservation cancelled.")
        } catch (err) {
            setMessage(errorMessage(err))
        }
    }

    return (
        <section className='profile-layout card'>
            <div className='profile-card'>
                <h1>Profile</h1>
                <h2>Your reservations</h2>
                {message && <p role="alert">{message}</p>}
                {loading && <p>Loading...</p>}
                {!loading && reservations.length === 0 && <p>You have no reservations.</p>}
                <ul>
                    {reservations.map((r) => (
                        <li key={r.id}>
                            {rooms.find((room) => room.id === r.roomId)?.name ?? r.roomId}: {r.date}, {toTimeInput(r.startTime)} - {toTimeInput(r.endTime)}{' '}
                            <button type="button" className="btn btn-danger" onClick={() => cancelReservation(r.id)}>Cancel <i className="fa-solid fa-xmark"></i></button>
                        </li>
                    ))}
                </ul>
            </div>
        </section>
    )
}

export default Profile