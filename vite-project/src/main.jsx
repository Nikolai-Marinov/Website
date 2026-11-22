import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import App from './App.jsx'
import './theme.css'
import { BrowserRouter } from "react-router-dom";

createRoot(document.getElementById('root')).render(
  <App></App>
)
