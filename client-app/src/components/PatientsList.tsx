import React, { useEffect, useState, useCallback } from 'react';
import { getPacienti, addBoala, addReteta, deletePacient } from '../api/pacienti';
import type { PacientRead, RetetaRead } from '../api/pacienti';
import Modal from './Modal';

type PatientFormState = {
    boalaText: string;
    retetaMed: string;
    retetaTip: string;
    retetaLuna: number;
    loading: boolean;
    error: string | null;
};

type AppModal =
    | { open: false }
    | {
        open: true;
        title?: string;
        message: string;
        variant?: 'info' | 'error' | 'confirm' | 'success';
        showCancel?: boolean;
        onConfirm?: () => void;
    };

export default function PatientsList() {
    const [items, setItems] = useState<PacientRead[]>([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState<string | null>(null);
    const [openFor, setOpenFor] = useState<number | null>(null); // patient id with open form

    // per-patient form state to avoid shared inputs between rows
    const [forms, setForms] = useState<Record<number, PatientFormState>>({});

    const [modal, setModal] = useState<AppModal>({ open: false });

    async function load(signal?: AbortSignal) {
        setLoading(true);
        setError(null);
        try {
            const data = await getPacienti({ signal });
            setItems(data);
        } catch (e: any) {
            if (e?.name === 'AbortError') return;
            setError(e?.message ?? 'Request failed');
            setModal({ open: true, title: 'Failed to load', message: e?.message ?? 'Request failed', variant: 'error' });
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        const controller = new AbortController();
        load(controller.signal);
        const handler = () => load();
        window.addEventListener('pacienti:refresh', handler);
        return () => {
            controller.abort();
            window.removeEventListener('pacienti:refresh', handler);
        };
    }, []);

    const ensureForm = useCallback((id: number) => {
        setForms(prev => {
            if (prev[id]) return prev;
            return {
                ...prev,
                [id]: {
                    boalaText: '',
                    retetaMed: '',
                    retetaTip: '',
                    retetaLuna: new Date().getMonth() + 1,
                    loading: false,
                    error: null,
                },
            };
        });
    }, []);

    const setFormField = useCallback((id: number, patch: Partial<PatientFormState>) => {
        setForms(prev => ({ ...prev, [id]: { ...prev[id], ...patch } }));
    }, []);

    const submitBoala = useCallback(
        async (pacientId: number) => {
            const form = forms[pacientId];
            if (!form) return;
            const boala = form.boalaText.trim();
            if (!boala) {
                setFormField(pacientId, { error: 'Please enter a disease name.' });
                return;
            }

            setFormField(pacientId, { loading: true, error: null });
            try {
                await addBoala(pacientId, boala);

                // update local state to avoid full reload: append disease if list present
                setItems(prev =>
                    prev.map(p =>
                        p.id === pacientId
                            ? {
                                ...p,
                                boli: p.boli ? [...p.boli, boala] : [boala],
                            }
                            : p
                    )
                );

                // reset form and close
                setForms(prev => ({ ...prev, [pacientId]: { ...prev[pacientId], boalaText: '', loading: false, error: null } }));
                setOpenFor(null);
                setModal({ open: true, title: 'Added', message: 'Disease added successfully.', variant: 'success' });
            } catch (e: any) {
                setFormField(pacientId, { loading: false, error: e?.message ?? 'Failed to add boala' });
                setModal({ open: true, title: 'Failed to add disease', message: e?.message ?? 'Failed to add boala', variant: 'error' });
            }
        },
        [forms, setFormField]
    );

    const submitReteta = useCallback(
        async (pacientId: number) => {
            const form = forms[pacientId];
            if (!form) return;
            if (!form.retetaMed.trim()) {
                setFormField(pacientId, { error: 'Please enter medicament.' });
                return;
            }

            setFormField(pacientId, { loading: true, error: null });
            try {
                const payload = { medicament: form.retetaMed, luna: form.retetaLuna, tipMedicament: form.retetaTip };
                const created = await addReteta(pacientId, payload);
                setItems(prev =>
                    prev.map(p =>
                        p.id === pacientId
                            ? {
                                ...p,
                                retete: p.retete ? [...p.retete, created] : [created],
                                reteteCount: (p.reteteCount ?? 0) + 1,
                            }
                            : p
                    )
                );

                setForms(prev => ({
                    ...prev,
                    [pacientId]: { ...prev[pacientId], retetaMed: '', retetaTip: '', retetaLuna: new Date().getMonth() + 1, loading: false, error: null },
                }));
                setOpenFor(null);
                setModal({ open: true, title: 'Added', message: 'Prescription added successfully.', variant: 'success' });
            } catch (e: any) {
                setFormField(pacientId, { loading: false, error: e?.message ?? 'Failed to add reteta' });
                setModal({ open: true, title: 'Failed to add prescription', message: e?.message ?? 'Failed to add reteta', variant: 'error' });
            }
        },
        [forms, setFormField]
    );

    const handleDeleteConfirm = useCallback((p: PacientRead) => {
        setModal({
            open: true,
            title: 'Confirm deletion',
            message: `Are you sure you want to permanently delete pacient "${p.nume}"? This action cannot be undone.`,
            variant: 'confirm',
            showCancel: true,
            onConfirm: async () => {
                // close modal while performing action
                setModal({ open: false });
                try {
                    await deletePacient(p.id);
                    setItems(prev => prev.filter(x => x.id !== p.id));
                    setModal({ open: true, title: 'Deleted', message: `Pacient "${p.nume}" was deleted.`, variant: 'success' });
                } catch (e: any) {
                    setModal({ open: true, title: 'Delete failed', message: e?.message ?? 'Failed to delete pacient', variant: 'error' });
                }
            },
        });
    }, []);

    if (loading) return <div className="card"><div className="spinner" /></div>;
    if (error) return <div className="card"><div className="error">Error: {error}</div></div>;
    if (!items.length) return <div className="card">No patients yet.</div>;

    return (
        <div>
            <h2>Pacienti</h2>
            <div className="grid">
                {items.map(p => {
                    const form = forms[p.id] ?? {
                        boalaText: '',
                        retetaMed: '',
                        retetaTip: '',
                        retetaLuna: new Date().getMonth() + 1,
                        loading: false,
                        error: null,
                    };
                    return (
                        <article key={p.id} className="card patient-card">
                            <div className="patient-header">
                                <h3>{p.nume}</h3>
                                <span className="age">{p.varsta} ani</span>
                            </div>
                            <div className="patient-body">
                                <div><strong>Domeniu:</strong> {p.domeniuActivitate || '—'}</div>
                                <div>
                                    <strong>Retete:</strong> {p.reteteCount}
                                    {p.retete && p.retete.length > 0 && (
                                        <div style={{ marginTop: 6, fontSize: 13, color: '#333' }}>
                                            <em>Latest:</em>{' '}
                                            {p.retete.slice(-3).map((r, i) => (
                                                <span key={i}>
                                                    {r.medicament} ({r.tipMedicament || '—'}, luna {r.luna})
                                                    {i < Math.min(2, p.retete!.length - 1) ? '; ' : ''}
                                                </span>
                                            ))}
                                        </div>
                                    )}
                                </div>
                                <div><strong>Boli:</strong> {p.boli && p.boli.length ? p.boli.join(', ') : '—'}</div>
                            </div>

                            <div style={{ marginTop: 8, display: 'flex', gap: 8, alignItems: 'center' }}>
                                <button
                                    type="button"
                                    className="btn"
                                    onClick={() => {
                                        ensureForm(p.id);
                                        setOpenFor(openFor === p.id ? null : p.id);
                                    }}
                                >
                                    {openFor === p.id ? 'Close' : 'Add...'}
                                </button>

                                <button type="button" className="btn" style={{ background: '#d34b4b' }} onClick={() => handleDeleteConfirm(p)}>
                                    Delete
                                </button>
                            </div>

                            {openFor === p.id && (
                                <div style={{ marginTop: 8 }}>
                                    {form.error && <div className="error">{form.error}</div>}

                                    <div style={{ marginBottom: 8 }}>
                                        <strong>Add disease</strong>
                                        <input
                                            aria-label={`Boala pentru ${p.nume}`}
                                            value={form.boalaText}
                                            onChange={e => setFormField(p.id, { boalaText: e.target.value })}
                                            placeholder="Boala name"
                                        />
                                        <button className="btn" type="button" disabled={form.loading} onClick={() => submitBoala(p.id)}>
                                            Add
                                        </button>
                                    </div>

                                    <div>
                                        <strong>Add prescription</strong>
                                        <input
                                            aria-label={`Medicament pentru ${p.nume}`}
                                            value={form.retetaMed}
                                            onChange={e => setFormField(p.id, { retetaMed: e.target.value })}
                                            placeholder="Medicament"
                                        />
                                        <input
                                            aria-label={`Tip medicament pentru ${p.nume}`}
                                            value={form.retetaTip}
                                            onChange={e => setFormField(p.id, { retetaTip: e.target.value })}
                                            placeholder="Tip medicament"
                                        />
                                        <input
                                            type="number"
                                            aria-label={`Luna retetei pentru ${p.nume}`}
                                            value={form.retetaLuna}
                                            onChange={e => setFormField(p.id, { retetaLuna: Number(e.target.value) })}
                                            min={1}
                                            max={12}
                                        />
                                        <button className="btn" type="button" disabled={form.loading} onClick={() => submitReteta(p.id)}>
                                            Add
                                        </button>
                                    </div>
                                </div>
                            )}
                        </article>
                    );
                })}
            </div>

            <Modal
                open={modal.open}
                title={modal.open ? modal.title : undefined}
                message={modal.open ? modal.message : ''}
                variant={modal.open ? modal.variant : 'info'}
                showCancel={modal.open ? !!modal.showCancel : false}
                confirmLabel={modal.open && modal.variant === 'confirm' ? 'Delete' : 'OK'}
                cancelLabel="Cancel"
                onClose={() => setModal({ open: false })}
                onConfirm={() => {
                    if (modal.open && modal.onConfirm) modal.onConfirm();
                    else setModal({ open: false });
                }}
            />
        </div>
    );
}