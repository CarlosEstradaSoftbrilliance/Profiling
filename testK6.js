import http from 'k6/http';
import { sleep } from 'k6';

export const options = {
    stages: [
        { duration: '30s', target: 50 }, // Rampa: Sube a 50 usuarios en 30 segundos
        { duration: '1m', target: 200 },  // Estrés: Sube a 200 usuarios concurrentes bombardeando el endpoint
        { duration: '30s', target: 0 },  // Descenso fluido
    ],
};

export default function () {
    
    http.get('https://localhost:7040/api/v1/orders/paginado?page=5&size=50');
    sleep(0.1); // Pequeña pausa entre peticiones
}