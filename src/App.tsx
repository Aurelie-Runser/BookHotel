import { useState, useEffect } from 'react'
import axios from 'axios'
import './App.css'

interface WeatherForecast {
  date: string;
  temperatureC: number;
  temperatureF: number;
  summary: string;
}

function App() {
  const [weather, setWeather] = useState<WeatherForecast[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const fetchWeather = async () => {
      try {
        const response = await axios.get('/weatherforecast')
        setWeather(response.data)
        setLoading(false)
      } catch (err) {
        setError('Erreur de connexion au backend')
        setLoading(false)
      }
    }

    fetchWeather()
  }, [])

  return (
    <div className="App">
      <h1>BookHotel - Test de communication</h1>
      
      <div className="card">
        <h2>État de la connexion Backend</h2>
        {loading && <p>Chargement...</p>}
        {error && <p style={{ color: 'red' }}>{error}</p>}
        {!loading && !error && (
          <div>
            <p style={{ color: 'green' }}>✓ Backend connecté avec succès!</p>
            <h3>Prévisions météo (test API):</h3>
            <ul style={{ textAlign: 'left' }}>
              {weather.map((day, index) => (
                <li key={index}>
                  {day.date} - {day.temperatureC}°C - {day.summary}
                </li>
              ))}
            </ul>
          </div>
        )}
      </div>
    </div>
  )
}

export default App
