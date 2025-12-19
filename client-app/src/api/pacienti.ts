const BASE = import.meta.env.VITE_API_URL ?? '';

export type PacientCreate = {
    nume: string;
    varsta: number;
    domeniuActivitate: string;
};

export type RetetaRead = {
    id?: number;
    medicament: string;
    luna: number;
    tipMedicament: string;
};

export type PacientRead = {
    id: number;
    nume: string;
    varsta: number;
    domeniuActivitate: string;
    reteteCount: number;
    boli?: string[];
    retete?: RetetaRead[];
};

export type AddReteta = {
    medicament: string;
    luna: number;
    tipMedicament: string;
};

async function request<T>(path: string, init?: RequestInit): Promise<T> {
    const res = await fetch(`${BASE}${path}`, {
        headers: { 'Content-Type': 'application/json' },
        ...init
    });

    if (!res.ok) {
        const text = await res.text();
        try {
            const parsed = JSON.parse(text);
            if (parsed?.message) throw new Error(parsed.message);
            if (parsed?.errors) {
                const messages = Object.values(parsed.errors).flat().join('; ');
                throw new Error(messages || JSON.stringify(parsed));
            }
            throw new Error(parsed?.title ?? text ?? 'Request failed');
        } catch {
            throw new Error(text || 'Request failed');
        }
    }

    return (await res.json()) as T;
}

// Accept optional RequestInit so callers can pass AbortSignal, headers, etc.
export const getPacienti = (init?: RequestInit) => request<PacientRead[]>('/api/v1/pacienti', init);
export const createPacient = (payload: PacientCreate) =>
    request<PacientRead>('/api/v1/pacienti', { method: 'POST', body: JSON.stringify(payload) });

export const getPacientiByDomeniu = (domeniu: string) =>
    request<PacientRead[]>(`/api/v1/pacienti/by-domeniu?domeniu=${encodeURIComponent(domeniu)}`);

export const getPacientiByBoala = (boala: string) =>
    request<PacientRead[]>(`/api/v1/pacienti/by-boala?boala=${encodeURIComponent(boala)}`);

export const countPacientiByBoala = (boala: string) =>
    request<{ boala: string; count: number }>(`/api/v1/pacienti/count-by-disease?boala=${encodeURIComponent(boala)}`);

export async function exportPacienti(): Promise<Blob> {
    const res = await fetch(`${BASE}/api/v1/pacienti/export`);
    if (!res.ok) {
        const text = await res.text();
        throw new Error(text || 'Export failed');
    }
    return await res.blob();
}

export async function importPacienti(jsonBody: any): Promise<any> {
    return request('/api/v1/pacienti/import', { method: 'POST', body: JSON.stringify(jsonBody) });
}

// alias for older import names if any
export const countPatientsByBoala = countPacientiByBoala;

export const addReteta = async (pacientId: number, payload: AddReteta) =>
    request<RetetaRead>(`/api/v1/pacienti/${pacientId}/retete`, { method: 'POST', body: JSON.stringify(payload) });

export const addBoala = (pacientId: number, nume: string) =>
    request<unknown>(`/api/v1/pacienti/${pacientId}/boli`, { method: 'POST', body: JSON.stringify({ nume }) });

export async function deletePacient(id: number): Promise<void> {
    const res = await fetch(`${BASE}/api/v1/pacienti/${id}`, { method: 'DELETE' });
    if (!res.ok) {
        const text = await res.text();
        try {
            const parsed = JSON.parse(text);
            throw new Error(parsed?.message ?? text);
        } catch {
            throw new Error(text || 'Request failed');
        }
    }
}