import { StrictMode } from 'react'
import ReactDOM from 'react-dom/client'
import './index.css'
import { AppProvider } from './context/AppContext'
import App from './App.jsx'
import { ThemeProvider } from './components/theming/theme-provider'

ReactDOM.createRoot(document.getElementById("root")).render(
  <StrictMode>
    <AppProvider>
    <ThemeProvider>
    <App />
    </ThemeProvider>
  </AppProvider>
  </StrictMode>,
)
