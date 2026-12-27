import { useState } from 'react'
import './Login.css'
import { login, requestPasswordReset } from './api/userApi'
import { errorMessage, saveToken } from './api/client'

type LoginProps = {
    onCreateAccount: () => void,
    onLoggedIn: () => void
}

function Login({ onCreateAccount, onLoggedIn }: LoginProps) {
    const [message, setMessage] = useState<string | null>(null)

    async function tryLogin(formData: FormData) {
        const mail = formData.get("mail") as string
        const password = formData.get("password") as string
        try {
            const data = await login({ mail, password })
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
                <h1>Login</h1>
                <form action={tryLogin}>
                    <label htmlFor="login-mail">E-Mail</label>
                    <input className='login-input' type="email" name="mail" id="login-mail" required />
                    <label htmlFor="login-password">Password</label>
                    <input className='login-input' type="password" name="password" id="login-password" required />
                    <input className='btn btn-primary' type="submit" value="Log in" />
                    <a onClick={onCreateAccount} className='click-link'>Create account...</a>
                </form>
                {message && <p role="alert">{message}</p>}
            </div>
        </section>
    )
}

export default Login