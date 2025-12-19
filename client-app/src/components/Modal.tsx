import React from 'react';

type ModalProps = {
    open: boolean;
    title?: string;
    message: string;
    variant?: 'info' | 'error' | 'confirm' | 'success';
    showCancel?: boolean;
    confirmLabel?: string;
    cancelLabel?: string;
    onClose: () => void;
    onConfirm?: () => void;
};

export default function Modal({
    open,
    title,
    message,
    variant = 'info',
    showCancel = false,
    confirmLabel = 'OK',
    cancelLabel = 'Cancel',
    onClose,
    onConfirm,
}: ModalProps) {
    if (!open) return null;

    const colors: Record<string, string> = {
        info: '#2b6cb0',
        success: '#2f855a',
        error: '#c53030',
        confirm: '#2d3748',
    };

    const headerColor = colors[variant] ?? colors.info;

    return (
        <div
            role="dialog"
            aria-modal="true"
            aria-label={title ?? 'Dialog'}
            style={{
                position: 'fixed',
                inset: 0,
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
                zIndex: 9999,
            }}
        >
            <div
                onClick={onClose}
                style={{
                    position: 'absolute',
                    inset: 0,
                    background: 'rgba(0,0,0,0.4)',
                }}
            />
            <div
                style={{
                    position: 'relative',
                    width: 'min(560px, 92%)',
                    background: '#fff',
                    borderRadius: 8,
                    boxShadow: '0 10px 30px rgba(0,0,0,0.25)',
                    overflow: 'hidden',
                }}
            >
                <div style={{ padding: '12px 16px', borderBottom: '1px solid #eee', display: 'flex', gap: 12, alignItems: 'center' }}>
                    <div style={{ width: 12, height: 12, borderRadius: 3, background: headerColor }} />
                    <div style={{ fontWeight: 600 }}>{title ?? (variant === 'error' ? 'Error' : 'Message')}</div>
                </div>

                <div style={{ padding: 16, color: '#333', lineHeight: 1.4, whiteSpace: 'pre-wrap' }}>{message}</div>

                <div style={{ padding: 12, display: 'flex', gap: 8, justifyContent: 'flex-end', borderTop: '1px solid #eee' }}>
                    {showCancel && (
                        <button
                            type="button"
                            onClick={onClose}
                            style={{
                                padding: '8px 12px',
                                background: '#fff',
                                border: '1px solid #ccc',
                                borderRadius: 6,
                                cursor: 'pointer',
                            }}
                        >
                            {cancelLabel}
                        </button>
                    )}

                    <button
                        type="button"
                        onClick={() => {
                            if (onConfirm) onConfirm();
                            else onClose();
                        }}
                        style={{
                            padding: '8px 12px',
                            background: headerColor,
                            color: '#fff',
                            border: 'none',
                            borderRadius: 6,
                            cursor: 'pointer',
                        }}
                    >
                        {confirmLabel}
                    </button>
                </div>
            </div>
        </div>
    );
}