import React from 'react';
import PatientForm from './components/PatientForm';
import PatientsList from './components/PatientsList';
import ControlsPanel from './components/ControlsPanel';

export default function App() {
    return (
        <div className="app-container">
            <header className="app-header">
                <h1>Medicina Familie</h1>
            </header>

            <main>
                <section className="form-section">
                    <PatientForm onCreated={() => window.dispatchEvent(new Event('pacienti:refresh'))} />
                    <ControlsPanel />
                </section>

                <section className="list-section">
                    <PatientsList />
                </section>
            </main>
        </div>
    );
}