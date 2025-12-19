import React, { useState } from 'react';
import { getPacientiByDomeniu, getPacientiByBoala, exportPacienti, importPacienti } from '../api/pacienti';
import type { PacientRead } from '../api/pacienti';
import Modal from './Modal';

export default function ControlsPanel() {
    const [domeniu, setDomeniu] = useState('');
    const [domeniuResults, setDomeniuResults] = useState<PacientRead[] | null>(null);

    const [boala, setBoala] = useState('');
    const [boalaResults, setBoalaResults] = useState<PacientRead[] | null>(null);

    const [modal, setModal] = useState<{ open: boolean; title?: string; message?: string }>({ open: false });

    async function findByDomeniu() {
        setDomeniuResults(null);

        if (!domeniu.trim()) {
            setModal({ open: true, title: 'Missing domain', message: 'Please enter a domain to search.' });
            return;
        }

        try {
            const r = await getPacientiByDomeniu(domeniu.trim());
            if (!r.length) setModal({ open: true, title: 'No results', message: `No patients found for domain "${domeniu.trim()}".` });
            setDomeniuResults(r);
        } catch (e: any) {
            setModal({ open: true, title: 'Search failed', message: e?.message ?? String(e) });
        }
    }

    async function findByBoala() {
        setBoalaResults(null);

        if (!boala.trim()) {
            setModal({ open: true, title: 'Missing disease', message: 'Please enter a disease to search.' });
            return;
        }

        try {
            const r = await getPacientiByBoala(boala.trim());
            if (!r.length) setModal({ open: true, title: 'No results', message: `No patients found with disease "${boala.trim()}".` });
            setBoalaResults(r);
        } catch (e: any) {
            setModal({ open: true, title: 'Search failed', message: e?.message ?? String(e) });
        }
    }

    // Export JSON file
    async function handleExport() {
        try {
            const blob = await exportPacienti();
            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = 'pacienti-export.json';
            document.body.appendChild(a);
            a.click();
            a.remove();
            URL.revokeObjectURL(url);
        } catch (e: any) {
            setModal({ open: true, title: 'Export failed', message: e?.message ?? String(e) });
        }
    }

    // Import JSON file (reads file and POSTs JSON to API)
    async function handleImportFile(file: File | null) {
        if (!file) return;
        try {
            const text = await file.text();
            const json = JSON.parse(text);
            await importPacienti(json);
            setModal({ open: true, title: 'Import successful', message: 'Data imported. Please refresh the list.' });
        } catch (e: any) {
            setModal({ open: true, title: 'Import failed', message: e?.message ?? String(e) });
        }
    }

    return (
        <div className="card">
            <h3>Queries</h3>

            <div className="field">
                <span>Patients by domain</span>
                <input value={domeniu} onChange={e => setDomeniu(e.target.value)} placeholder="ex. Învățământ" />
                <button className="btn" onClick={findByDomeniu}>Find</button>
                {domeniuResults && (
                    <div>
                        <h4>Results ({domeniuResults.length})</h4>
                        <ul>{domeniuResults.map(p => <li key={p.id}>{p.nume} — {p.varsta} ani</li>)}</ul>
                    </div>
                )}
            </div>

            <hr />

            <div className="field">
                <span>Patients by disease</span>
                <input value={boala} onChange={e => setBoala(e.target.value)} placeholder="ex. Diabet" />
                <button className="btn" onClick={findByBoala}>Find</button>
                {boalaResults && (
                    <div>
                        <h4>Results ({boalaResults.length})</h4>
                        <ul>{boalaResults.map(p => <li key={p.id}>{p.nume} — {p.varsta} ani</li>)}</ul>
                    </div>
                )}
            </div>

            <hr />

            <div className="field">
                <span>Backup / Restore</span>
                <div style={{ display: 'flex', gap: 8, alignItems: 'center' }}>
                    <button className="btn" onClick={handleExport}>Export JSON</button>
                    <input
                        type="file"
                        accept="application/json"
                        onChange={e => handleImportFile(e.target.files ? e.target.files[0] : null)}
                    />
                </div>
            </div>

            <Modal
                open={modal.open}
                title={modal.title}
                message={modal.message ?? ''}
                variant="info"
                onClose={() => setModal({ open: false })}
            />
        </div>
    );
}