import { useState } from 'react'
import './Login.css'
import { createUser } from './api/userApi'
import { errorMessage, saveToken } from './api/client'

type RegisterProps = {
    onLogin: () => void,
    onLoggedIn: () => void
}

function Register({ onLogin, onLoggedIn }: RegisterProps) {
    const [message, setMessage] = useState<string | null>(null)

    async function createAccount(formData: FormData) {
        const mail = formData.get("mail") as string
        const password = formData.get("password") as string
        try {
            const data = await createUser({ mail, password })
            if (data.token != null) {
                saveToken(data.token)
                onLoggedIn()
            }
        } catch (err) {
            setMessage(errorMessage(err))
        }
    }

    return (
        <section className='login-layout'>
            <div className='login-card card py-3'>
                <h1>Create Account</h1>
                <form action={createAccount}>
                    <label htmlFor="register-mail">E-Mail</label>
                    <input type="email" name="mail" id="register-mail" required />
                    <label htmlFor="register-password">Password (8-20 characters)</label>
                    <input type="password" name="password" id="register-password" minLength={8} maxLength={20} required />
                    <input type="submit" className='btn btn-primary' value="Create account" />
                    <a onClick={onLogin} className='click-link'>Already have an account? Log in</a>
                </form>
                {message && <p role="alert">{message}</p>}
            </div>
        </section>
    )
}

export default Register