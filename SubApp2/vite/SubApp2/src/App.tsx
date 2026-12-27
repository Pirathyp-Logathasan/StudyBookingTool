import { useEffect, useState } from 'react'
import Login from './Login'
import Browse from './Browse'
import Register from './Register'
import Profile from './Profile'
import Admin from './Admin'
import { validateToken, checkIsAdmin } from './api/userApi'
import { ApiRequestError, clearToken, getToken } from './api/client'
import Privacy from './Privacy'

type Page = "browse" | "login" | "register" | "profile" | "admin" | "privacy"

function App() {
  const [loggedIn, setLoggedIn] = useState(false)
  const [isAdmin, setIsAdmin] = useState(() => false)
  const [page, setPage] = useState<Page>("browse")
  const [checkingToken, setCheckingToken] = useState(() => localStorage.getItem("token") != null)

  // Checks token
  useEffect(() => {
    if (!getToken()) return
    let ignore = false

    validateToken()
      .then(() => { if (!ignore) setLoggedIn(true) }) // if the server recognizes the token, set loggedIn status
      .catch((err) => {
        // If server does NOT recognize token, clear it from the localStorage
        if (err instanceof ApiRequestError && err.status === 401) clearToken()
      })
      .finally(() => { if (!ignore) setCheckingToken(false) })

    return () => { ignore = true }
  }, [])

  // Check admin
  useEffect(() => {
    if (!loggedIn) return
    let ignore = false

    checkIsAdmin()
      .then((data) => { if (!ignore) setIsAdmin(data.isAdmin === true) })
      .catch(() => { if (!ignore) setIsAdmin(false) })

    return () => { ignore = true }
  }, [loggedIn])

  function handleLoggedIn() {
    setLoggedIn(true)
    setPage("browse")
  }

  function handleLoggedOut() {
    clearToken()
    setIsAdmin(false)
    setLoggedIn(false)
    setPage("login")
  }

  function renderPage() {
    switch (page) {
      case "browse":
        return <Browse loggedIn={loggedIn} />
      case "login":
        return <Login onCreateAccount={() => setPage("register")} onLoggedIn={handleLoggedIn} />
      case "register":
        return <Register onLogin={() => setPage("login")} onLoggedIn={handleLoggedIn} />
      case "profile":
        return <Profile />
      case "admin":
        return <Admin />
      case "privacy":
        return <Privacy />
    }
  }
  // Collapsing nav function
  const [navOpen, setNavOpen] = useState(false)

  function navigateTo(nextPage: Page) {
    setPage(nextPage)
    setNavOpen(false)
  }
  return (
    <>
      <header className='site-header'>
        <nav className="navbar navbar-expand-sm navbar-dark site-navbar">
          <button
            type="button"
            className="navbar-brand"
            onClick={() => navigateTo("browse")}
            aria-label="RoomSail home"
          >
            <img src="/images/RoomSail_logo.png" alt="RoomSail" className="nav-logo" />
          </button>

          <button
            type="button"
            className="navbar-toggler"
            onClick={() => setNavOpen((open) => !open)}
            aria-controls="mainNavbar"
            aria-expanded={navOpen}
            aria-label="Toggle navigation"
          >
            <span className="navbar-toggler-icon" />
          </button>

          <div
            id="mainNavbar"
            className={`collapse navbar-collapse ${navOpen ? "show" : ""}`}
          >
            <div className="navbar-nav nav-actions">
              <button
                type="button"
                className="btn btn-outline-dark nav-action"
                onClick={() => navigateTo("browse")}
              >
                Browse
              </button>
            </div>

            <div className="navbar-nav ml-sm-auto">
              {!loggedIn ? (
                <button
                  type="button"
                  className="btn btn-outline-dark nav-action"
                  onClick={() => navigateTo("login")}
                >
                  Log in
                </button>
              ) : (
                <>
                  <button
                    type="button"
                    className="btn btn-outline-dark nav-action"
                    onClick={() => navigateTo("profile")}
                  >
                    Profile
                  </button>

                  {isAdmin && (
                    <button
                      type="button"
                      className="btn btn-outline-dark nav-action"
                      onClick={() => navigateTo("admin")}
                    >
                      Admin
                    </button>
                  )}

                  <button
                    type="button"
                    className="btn btn-outline-danger nav-action"
                    onClick={() => {
                      handleLoggedOut()
                      setNavOpen(false)
                    }}
                  >
                    Log Out
                  </button>
                </>
              )}
            </div>
          </div>
        </nav>
      </header>
      <main className="site-main">
        {checkingToken ? <p>Loading...</p> : renderPage()}
      </main>

      <footer className="site-footer">
        <p>
          <span>&copy; 2026 - RoomSail - </span>
          <button
            type="button"
            className='btn btn-outline-dark nav-action ml-1'
            onClick={() => navigateTo("privacy")}
            aria-label="RoomSail privacy policy"
          >Privacy</button>
        </p>
      </footer>
    </>
  )
}

export default App