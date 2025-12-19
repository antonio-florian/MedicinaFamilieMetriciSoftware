import React, { useState } from 'react';
import { createPacient } from '../api/pacienti';

export default function PatientForm({ onCreated }: { onCreated?: () => void }) {
    const [nume, setNume] = useState('');
    const [varstaText, setVarstaText] = useState('30'); // string so empty allowed
    const [domeniu, setDomeniu] = useState('');
    const [busy, setBusy] = useState(false);
    const [message, setMessage] = useState<string | null>(null);
    const [error, setError] = useState<string | null>(null);

    // sanitize leading zeros as user types
    function onVarstaChange(e: React.ChangeEvent<HTMLInputElement>) {
        let v = e.target.value;
        // allow empty
        if (v === '') {
            setVarstaText('');
            return;
        }
        // remove leading zeros but keep single '0' if that's the value
        v = v.replace(/^0+(?=\d)/, '');
        // allow only digits
        v = v.replace(/[^\d]/g, '');
        setVarstaText(v);
    }

    async function submit(e: React.FormEvent) {
        e.preventDefault();
        setBusy(true);
        setError(null);
        setMessage(null);
        if (!nume.trim()) {
            setError('Nume este obligatoriu.');
            setBusy(false);
            return;
        }
        const varsta = varstaText === '' ? 0 : parseInt(varstaText, 10);
        if (Number.isNaN(varsta) || varsta < 0) {
            setError('Vârsta trebuie să fie un număr pozitiv.');
            setBusy(false);
            return;
        }

        try {
            await createPacient({ nume: nume.trim(), varsta, domeniuActivitate: domeniu.trim() });
            setMessage('Pacient salvat cu succes.');
            setNume('');
            setVarstaText('');
            setDomeniu('');
            onCreated?.();
        } catch (err: any) {
            setError(err.message ?? 'A apărut o eroare.');
        } finally {
            setBusy(false);
            setTimeout(() => setMessage(null), 3000);
        }
    }

    return (
        <form className="card form-card" onSubmit={submit}>
            <h2>Adaugă pacient</h2>
            {error && <div style={{ color: 'var(--danger)', marginBottom: 8 }}>{error}</div>}
            {message && <div className="message">{message}</div>}

            <label className="field">
                <span>Nume</span>
                <input value={nume} onChange={e => setNume(e.target.value)} required />
            </label>

            <label className="field">
                <span>Vârstă</span>
                <input
                    inputMode="numeric"
                    value={varstaText}
                    onChange={onVarstaChange}
                    placeholder="ex. 34"
                />
            </label>

            <label className="field">
                <span>Domeniu</span>
                <input value={domeniu} onChange={e => setDomeniu(e.target.value)} />
            </label>

            <div className="actions">
                <button type="submit" className="btn" disabled={busy}>
                    {busy ? <span className="spinner small" /> : 'Save'}
                </button>
            </div>
        </form>
    );
}