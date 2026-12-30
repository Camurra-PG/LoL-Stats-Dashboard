import { Link, Route, Routes } from 'react-router'
import SearchPage from './pages/SearchPage'
import DashboardPage from './pages/DashboardPage'
function App() {
  
  return (
    <>
      <header className="site-header">
        <a href="/" className = "logo">
          <svg width="28" height="28" viewBox="0 0 24 24" fill="none" stroke= "#d4b56a" 
          strokeWidth="2" strokeLinecap="round" aria-hidden="true">
          <path d="M3 20h18"/>
            <path d="M6 16v-5"/>
            <path d="M11 16V6"/>
            <path d="M16 16v-8"/>
          </svg>
          <span className ="logo-text">LoL Stats</span>
        </a>
        <span className = "region">Region: EUW</span>
      </header>
        <Routes>
            <Route path="/" element={<SearchPage />} />
            <Route path="/dashboard" element={<DashboardPage />} />
        </Routes>
      <footer className = "site-footer">
        LoL Stats isn't endorsed by Riot Games and doesn't reflect the views or
        opinions of Riot Games.
      </footer>
    </>
  )
}

export default App
